using Construction.Application.Features.Branches;
using Construction.Application.Common.Exceptions;
using Construction.Application.Common.Interfaces;
using Construction.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Construction.Application.Features.Planning;

/// <summary>What the caller may do on the schedule, and over whom.</summary>
/// <param name="CanEdit">Whether they may move people between sites.</param>
/// <param name="IsScoped">True for a foreman: they see, and may move, only their own business unit.</param>
/// <param name="BranchId">The unit a scoped caller is limited to. <see cref="Guid.Empty"/> when they belong to none, which matches nobody.</param>
/// <param name="BranchName">The name of that unit, for the screen to say so.</param>
public sealed record PlanningAccess(bool CanEdit, bool IsScoped, Guid? BranchId, string? BranchName)
{
    /// <summary>The caller's own person, when their rights come from the sites they are posted to; else null.</summary>
    public Guid? SiteBoundSelf { get; init; }
}

/// <summary>
/// Who may read and who may change the schedule. A project manager and above see and move everyone. A
/// foreman sees their own business unit and nothing else, and moves people only when an administrator has
/// granted them that on their account, and then only people and sites of that same unit.
/// </summary>
public static class PlanningRules
{
    public static async Task<PlanningAccess> ResolveAsync(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        CancellationToken cancellationToken)
    {
        switch (currentUser.Role)
        {
            case UserRole.SuperAdmin or UserRole.Admin:
                return new PlanningAccess(true, false, null, null);

            case UserRole.ProjectManager:
                return new PlanningAccess(true, false, null, null) { SiteBoundSelf = currentUser.EmployeeId };

            case UserRole.Foreman:
                var granted = currentUser.UserId is { } userId
                    && await context.Users.AsNoTracking().AnyAsync(u => u.Id == userId && u.CanPlan, cancellationToken);

                var unit = currentUser.EmployeeId is { } employeeId
                    ? await context.EmployeeBranches.AsNoTracking()
                        .Where(p => p.EmployeeId == employeeId && p.EndDate == null)
                        .Select(p => new { p.BranchId, p.Branch.Name })
                        .FirstOrDefaultAsync(cancellationToken)
                    : null;

                return new PlanningAccess(granted, true, unit?.BranchId ?? Guid.Empty, unit?.Name) { SiteBoundSelf = currentUser.EmployeeId };

            default:
                throw new ForbiddenAccessException("You may not use the schedule.");
        }
    }

    /// <summary>Refuses a change the caller may not make: no right to plan, or somebody outside their unit.</summary>
    public static async Task EnsureCanMoveAsync(
        IApplicationDbContext context,
        PlanningAccess access,
        IReadOnlyCollection<Guid> employeeIds,
        Guid? projectId,
        DateOnly today,
        CancellationToken cancellationToken)
    {
        if (!access.CanEdit)
        {
            throw new ForbiddenAccessException("You may not change the schedule.");
        }

        if (projectId is { } joined && access.SiteBoundSelf is { } self && employeeIds.Contains(self))
        {
            await EnsureAlreadyOwnSitesAsync(context, self, [joined], today, cancellationToken);
        }

        if (!access.IsScoped)
        {
            return;
        }

        var branchId = access.BranchId!.Value;

        var inUnit = await context.EmployeeBranches.AsNoTracking()
            .Where(p => p.Branch.Path.Contains(BranchTree.Token(branchId)) && p.EndDate == null && employeeIds.Contains(p.EmployeeId))
            .Select(p => p.EmployeeId)
            .Distinct()
            .CountAsync(cancellationToken);

        if (inUnit != employeeIds.Distinct().Count())
        {
            throw new ForbiddenAccessException("You may only move people of your own business unit.");
        }

        if (projectId is { } site && !await context.Projects.AsNoTracking().AnyAsync(p => p.Id == site && p.Branch!.Path.Contains(BranchTree.Token(branchId)), cancellationToken))
        {
            throw new ForbiddenAccessException("You may only post people to sites of your own business unit.");
        }
    }

    /// <summary>
    /// A posting is what gives a project manager or foreman their rights on a site, so the office posts them,
    /// not they themselves (the same rule as direct assignment).
    /// </summary>
    public static async Task EnsureAlreadyOwnSitesAsync(
        IApplicationDbContext context, Guid self, IReadOnlyCollection<Guid> projectIds, DateOnly today, CancellationToken cancellationToken)
    {
        var own = await context.EmployeeProjects.AsNoTracking()
            .Where(p => p.EmployeeId == self && (p.EndDate == null || p.EndDate > today) && projectIds.Contains(p.ProjectId))
            .Select(p => p.ProjectId)
            .Distinct()
            .CountAsync(cancellationToken);

        if (own != projectIds.Distinct().Count())
        {
            throw new ForbiddenAccessException("You may not post yourself to a site that is not yours.");
        }
    }

    /// <summary>The needs of a project are set by a project manager and above, never by a foreman, granted or not.</summary>
    public static void EnsureNotScoped(PlanningAccess access)
    {
        if (access.IsScoped)
        {
            throw new ForbiddenAccessException("You may not change what a project needs.");
        }
    }
}
