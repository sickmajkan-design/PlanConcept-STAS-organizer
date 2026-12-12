using Construction.Application.Common.Interfaces;
using Construction.Application.Features.Attachments.Models;
using Construction.Application.Features.Branches;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Construction.Application.Features.Attachments.Queries.GetExpiringDocuments;

/// <summary>
/// Documents that have lapsed or are about to — or, with
/// <see cref="IncludeUndated"/> set, every document filed anywhere in the
/// company, dated or not.
/// </summary>
/// <remarks>
/// The narrow case is the whole reason expiry dates are stored. A certificate
/// that quietly ran out three months ago is a person who should not have
/// been on site, and nobody finds that by opening employee records one at a
/// time. The broad case answers a different, simpler question — "what have
/// we ever uploaded" — that happens to reuse the exact same shape once the
/// expiry filter is optional.
/// </remarks>
public record GetExpiringDocumentsQuery : IRequest<IReadOnlyList<AttachmentDto>>
{
    public const int MaxWithinDays = 365;

    /// <summary>
    /// How far ahead to look. Null — including simply omitting the parameter —
    /// means every document with an expiry date, however far out.
    /// Already-expired documents are always included either way. There is
    /// deliberately no server-side default: the caller states what it wants
    /// rather than a day count changing meaning depending on whether it was
    /// typed or assumed.
    /// </summary>
    public int? WithinDays { get; init; }

    /// <summary>
    /// Also include documents with no expiry date at all — a plain photo, a
    /// site document nobody dated. Off by default so the existing "what's
    /// lapsing" view stays exactly what it was; the whole-company "every
    /// document we've ever filed" view turns this on and ignores
    /// <see cref="WithinDays"/>, since a window has no meaning for a document
    /// that never expires.
    /// </summary>
    public bool IncludeUndated { get; init; }

    /// <summary>
    /// Narrows the documents to one business unit (poslovna jedinica): those of its people, sites, vehicles and tools.
    /// A document that belongs to none of these (an invoice, a refund, an entry of the book) is in no unit's list.
    /// </summary>
    public Guid? BranchId { get; init; }
}

public class GetExpiringDocumentsQueryValidator : AbstractValidator<GetExpiringDocumentsQuery>
{
    public GetExpiringDocumentsQueryValidator()
    {
        RuleFor(x => x.WithinDays)
            .InclusiveBetween(0, GetExpiringDocumentsQuery.MaxWithinDays)
            .WithMessage(
                $"The window must be between 0 and {GetExpiringDocumentsQuery.MaxWithinDays} days.")
            .When(x => x.WithinDays is not null);
    }
}

public class GetExpiringDocumentsQueryHandler
    : IRequestHandler<GetExpiringDocumentsQuery, IReadOnlyList<AttachmentDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly ICurrentUserService _currentUserService;

    public GetExpiringDocumentsQueryHandler(
        IApplicationDbContext context,
        IDateTimeProvider dateTimeProvider,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _dateTimeProvider = dateTimeProvider;
        _currentUserService = currentUserService;
    }

    public async Task<IReadOnlyList<AttachmentDto>> Handle(
        GetExpiringDocumentsQuery request,
        CancellationToken cancellationToken)
    {
        var query = await _context.Attachments.AsNoTracking()
            .WithoutHiddenAsync(_context, _currentUserService, _dateTimeProvider, cancellationToken);

        // The documents of the book of money are listed only for those who may open the book.
        if (!await Book.BookRules.HasAccessAsync(_context, _currentUserService, cancellationToken))
        {
            query = query.Where(a => a.BookEntryId == null);
        }

        if (request.BranchId is { } branchId)
        {
            var employeeIds = _context.Employees.AsNoTracking().InBranch(branchId).Select(x => x.Id);
            var projectIds = _context.Projects.AsNoTracking().InBranch(branchId).Select(x => x.Id);
            var vehicleIds = _context.Vehicles.AsNoTracking().InBranch(branchId).Select(x => x.Id);
            var toolIds = _context.Tools.AsNoTracking().InBranch(branchId).Select(x => x.Id);

            query = query.Where(a =>
                (a.EmployeeId != null && employeeIds.Contains(a.EmployeeId.Value))
                || (a.ProjectId != null && projectIds.Contains(a.ProjectId.Value))
                || (a.VehicleId != null && vehicleIds.Contains(a.VehicleId.Value))
                || (a.ToolId != null && toolIds.Contains(a.ToolId.Value)));
        }

        if (request.IncludeUndated)
        {
            // A window still narrows the dated documents shown; undated ones
            // have nothing to compare against a cutoff, so they always pass.
            if (request.WithinDays is { } withinDays)
            {
                var cutoff = _dateTimeProvider.Today.AddDays(withinDays);
                query = query.Where(a => a.ExpiresAt == null || a.ExpiresAt <= cutoff);
            }
        }
        else
        {
            query = query.Where(a => a.ExpiresAt != null);

            if (request.WithinDays is { } withinDays)
            {
                var cutoff = _dateTimeProvider.Today.AddDays(withinDays);
                query = query.Where(a => a.ExpiresAt <= cutoff);
            }
        }

        return await query
            // Soonest — which means most-overdue — first; undated documents
            // (null sorts last in Postgres ascending order) trail behind
            // everything that actually has a date to act on.
            .OrderBy(a => a.ExpiresAt)
            .Select(AttachmentMapping.Projection)
            .ToListAsync(cancellationToken);
    }
}
