using Construction.Application.Common;
using Construction.Application.Common.Interfaces;
using Construction.Application.Features.Accommodations;
using Construction.Application.Features.Finance;
using Construction.Domain.Entities;
using Construction.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Construction.Application.Features.Attachments;

/// <summary>
/// A Foreman or Project Manager reads the documents of the sites they are posted to, not of every site
/// (the same rule as <see cref="SiteScope"/>, which already narrows the records themselves).
/// </summary>
public static class AttachmentSiteScope
{
    /// <summary>
    /// Leaves out what a role alone does not open. Pay paperwork needs the finance right, whoever asks. A foreman or
    /// project manager also sees the documents of the housing where their own people live only, and there, as on
    /// rental prices, nothing that states amounts (leases included) without that right.
    /// </summary>
    public static async Task<IQueryable<Attachment>> WithoutHiddenAsync(
        this IQueryable<Attachment> query, IApplicationDbContext context, ICurrentUserService user, IDateTimeProvider clock, CancellationToken ct)
    {
        var full = await FinanceRules.HasFullAsync(context, user, ct);

        if (!full)
        {
            query = query.Where(a => a.EmployeeRateId == null && a.FinanceEntryId == null);
        }

        if (await OwnProjectsAsync(context, user, clock, ct) is not { } own)
        {
            return query;
        }

        var housing = context.Accommodations.Narrow(own).Select(a => a.Id);
        query = query.Where(a => a.AccommodationId == null || housing.Contains(a.AccommodationId.Value));

        return full
            ? query
            : query.Where(a => a.AccommodationRateId == null
                && a.VehicleRentalRateId == null
                && a.ToolRentalRateId == null
                && (a.AccommodationId == null || a.Category != AttachmentCategory.Contract));
    }

    /// <summary>The caller's own projects, or null when the caller's role is not site-scoped.</summary>
    public static Task<IReadOnlyList<Guid>?> OwnProjectsAsync(
        IApplicationDbContext context, ICurrentUserService user, IDateTimeProvider clock, CancellationToken ct) =>
        SiteScope.OwnProjectIdsAsync(context, user, clock.Today, ct);

    /// <summary>
    /// Whether a document on this project, or on this work item, is within the caller's sites. Documents on anything else are
    /// not decided here. A work item with no project is nobody's site.
    /// </summary>
    public static bool Allows(
        IReadOnlyList<Guid>? own, Guid? callerEmployeeId, Guid? projectId, Guid? workItemId, Guid? workItemProjectId, Guid? workItemAssignee)
    {
        if (own is null)
        {
            return true;
        }

        if (projectId is { } project)
        {
            return own.Contains(project);
        }

        if (workItemId is not null && workItemProjectId is { } itemProject)
        {
            return own.Contains(itemProject) || (callerEmployeeId is not null && workItemAssignee == callerEmployeeId);
        }

        return true;
    }

    /// <summary>The same decision for a project or work item named by id, as the list and count queries have it.</summary>
    public static async Task<bool> AllowsOwnerAsync(
        IApplicationDbContext context, IReadOnlyList<Guid>? own, Guid? callerEmployeeId,
        AttachmentOwnerType ownerType, Guid ownerId, CancellationToken ct)
    {
        if (own is null)
        {
            return true;
        }

        if (ownerType == AttachmentOwnerType.Project)
        {
            return own.Contains(ownerId);
        }

        if (ownerType == AttachmentOwnerType.WorkItem)
        {
            var item = await context.WorkItems.AsNoTracking()
                .Where(w => w.Id == ownerId)
                .Select(w => new { w.ProjectId, w.AssignedEmployeeId })
                .FirstOrDefaultAsync(ct);

            return item is null || Allows(own, callerEmployeeId, null, ownerId, item.ProjectId, item.AssignedEmployeeId);
        }

        return true;
    }
}
