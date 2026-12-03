using Construction.Application.Common;
using Construction.Application.Common.Interfaces;
using Construction.Application.Features.Branches;
using Construction.Application.Features.TimeEntries.Models;
using Construction.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Construction.Application.Features.TimeEntries.Queries.GetTimeEntrySummary;

/// <summary>
/// Hours per employee for a period — the timesheet the office actually acts
/// on, and the number a payroll run is built from.
/// </summary>
/// <remarks>
/// Aggregated in the database rather than by paging through entries, because
/// a month of a fifty-person crew is thousands of rows to answer a question
/// whose result is fifty.
/// </remarks>
public record GetTimeEntrySummaryQuery : IRequest<TimeEntrySummaryDto>
{
    public DateTime From { get; init; }

    public DateTime To { get; init; }

    public Guid? EmployeeId { get; init; }

    public Guid? ProjectId { get; init; }

    /// <summary>Narrows the summary to one business unit (poslovna jedinica).</summary>
    public Guid? BranchId { get; init; }

    /// <summary>
    /// With a business unit chosen: whose hours and pay count for it — those worked on its sites
    /// (<see cref="BranchBasis.Site"/>, the default) or those of the people it employs on the day
    /// (<see cref="BranchBasis.Employer"/>).
    /// </summary>
    public BranchBasis Basis { get; init; }

    /// <summary>
    /// When true, counts only signed-off hours. That is the honest basis for
    /// paying anyone; the default includes pending ones so a supervisor can
    /// see what is still waiting on them.
    /// </summary>
    public bool ApprovedOnly { get; init; }
}

public class GetTimeEntrySummaryQueryValidator : AbstractValidator<GetTimeEntrySummaryQuery>
{
    /// <summary>
    /// A year at a time. Wide enough for any real timesheet question, narrow
    /// enough that one request cannot scan the whole table.
    /// </summary>
    public static readonly TimeSpan MaxRange = TimeSpan.FromDays(366);

    public GetTimeEntrySummaryQueryValidator()
    {
        RuleFor(x => x.From).NotEmpty().WithMessage("A start date is required.");

        RuleFor(x => x.To)
            .NotEmpty().WithMessage("An end date is required.")
            .GreaterThan(x => x.From).WithMessage("The end of the range must be after its start.")
            .Must((query, to) => TimeEntryRules.AsUtc(to) - TimeEntryRules.AsUtc(query.From) <= MaxRange)
            .WithMessage($"The range must not exceed {MaxRange.TotalDays:0} days.")
            .When(x => x.From != default);
    }
}

public class GetTimeEntrySummaryQueryHandler
    : IRequestHandler<GetTimeEntrySummaryQuery, TimeEntrySummaryDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTimeProvider _clock;

    public GetTimeEntrySummaryQueryHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService,
        IDateTimeProvider clock)
    {
        _clock = clock;
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<TimeEntrySummaryDto> Handle(
        GetTimeEntrySummaryQuery request,
        CancellationToken cancellationToken)
    {
        var from = TimeEntryRules.AsUtc(request.From);
        var to = TimeEntryRules.AsUtc(request.To);

        var query = _context.TimeEntries
            .AsNoTracking()
            // A running shift has no duration to add up yet.
            .Where(t => t.EndedAt != null)
            // Sent back is not worked until it is corrected and submitted again.
            .Where(t => t.Status != TimeEntryStatus.Rejected)
            // A shift belongs, whole, to the period it started in. Counting every shift that merely touches
            // the period would add a night shift to both days, and to both months.
            .Where(t => t.StartedAt >= from && t.StartedAt < to);

        if (TimeEntryAccess.IsRestrictedToOwnEntries(_currentUserService.Role))
        {
            var ownEmployeeId = _currentUserService.EmployeeId;

            if (ownEmployeeId is null)
            {
                return new TimeEntrySummaryDto
                {
                    From = from,
                    To = to,
                    Rows = Array.Empty<TimeEntrySummaryRowDto>()
                };
            }

            query = query.Where(t => t.EmployeeId == ownEmployeeId);
        }
        else if (request.EmployeeId is { } employeeId)
        {
            query = query.Where(t => t.EmployeeId == employeeId);
        }

        if (request.ProjectId is { } projectId)
        {
            query = query.Where(t => t.ProjectId == projectId);
        }

        // The same rule as the list of shifts: a foreman or project manager adds up their own sites and themselves.
        if (await SiteScope.OwnProjectIdsAsync(_context, _currentUserService, _clock.Today, cancellationToken) is { } own)
        {
            var self = _currentUserService.EmployeeId;
            query = query.Where(t => own.ToList().Contains(t.ProjectId!.Value) || (self != null && t.EmployeeId == self));
        }

        query = query.InBranch(request.BranchId, request.Basis);

        if (request.ApprovedOnly)
        {
            query = query.Where(t => t.Status == TimeEntryStatus.Approved);
        }

        // Spelled out here instead of reused from TimeEntryDto because this
        // has to become SQL. Each shift is floored to whole minutes before it
        // is added, as WorkedMinutes does: a bare cast to int rounds in
        // PostgreSQL, and the total would drift from the rows under it.
        // Grouped by employee AND project, so a crew member split across two
        // sites in the period shows up as two rows — one per site — rather
        // than one row that hides which site the hours were actually worked on.
        var rows = await query
            .GroupBy(t => new
            {
                t.EmployeeId,
                t.Employee.FirstName,
                t.Employee.LastName,
                t.ProjectId,
                ProjectName = t.Project != null ? t.Project.Name : null
            })
            .Select(g => new TimeEntrySummaryRowDto
            {
                EmployeeId = g.Key.EmployeeId,
                EmployeeName = g.Key.FirstName + " " + g.Key.LastName,
                ProjectId = g.Key.ProjectId,
                ProjectName = g.Key.ProjectName,
                EntryCount = g.Count(),
                TotalMinutes = g.Sum(t =>
                    (int)Math.Floor((t.EndedAt!.Value - t.StartedAt).TotalMinutes) - t.BreakMinutes),
                ApprovedMinutes = g
                    .Where(t => t.Status == TimeEntryStatus.Approved)
                    .Sum(t => (int)Math.Floor((t.EndedAt!.Value - t.StartedAt).TotalMinutes) - t.BreakMinutes),
                PendingCount = g.Count(t => t.Status == TimeEntryStatus.Submitted)
            })
            .OrderBy(r => r.EmployeeName)
            .ThenBy(r => r.ProjectName)
            .ToListAsync(cancellationToken);

        return new TimeEntrySummaryDto
        {
            From = from,
            To = to,
            Rows = rows
        };
    }
}
