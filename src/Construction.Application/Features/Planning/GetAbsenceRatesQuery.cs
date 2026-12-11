using Construction.Application.Common.Interfaces;
using Construction.Application.Features.Branches;
using Construction.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Construction.Application.Features.Planning;

/// <summary>
/// How much of the time people of each position were off sick over the last twelve weeks, for the capacity forecast.
/// Counts only, no names, so it is open to everybody who sees the schedule.
/// </summary>
/// <remarks>
/// Sick leave because it is the part of absence that no plan contains: leave is planned, illness is not. The rate is
/// approved sick working days over working days of the people who hold the position today, so a person hired
/// halfway through the period pulls the rate down slightly (shortcut: fine for a forecast, revisit if rates look low).
/// </remarks>
public record GetAbsenceRatesQuery : IRequest<IReadOnlyList<AbsenceRateDto>>
{
    public Guid? BranchId { get; init; }
}

public class AbsenceRateDto
{
    /// <summary>The position as people hold it, trimmed.</summary>
    public string Position { get; init; } = null!;

    public int People { get; init; }

    /// <summary>Share of working days lost to sick leave, 0 to 1.</summary>
    public decimal SickRate { get; init; }
}

public class GetAbsenceRatesQueryHandler : IRequestHandler<GetAbsenceRatesQuery, IReadOnlyList<AbsenceRateDto>>
{
    /// <summary>Twelve weeks: long enough to smooth a bad week, short enough to follow the season.</summary>
    public const int Days = 84;

    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _clock;

    public GetAbsenceRatesQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser, IDateTimeProvider clock)
    {
        _context = context;
        _currentUser = currentUser;
        _clock = clock;
    }

    public async Task<IReadOnlyList<AbsenceRateDto>> Handle(GetAbsenceRatesQuery request, CancellationToken cancellationToken)
    {
        var access = await PlanningRules.ResolveAsync(_context, _currentUser, cancellationToken);
        var branchId = access.IsScoped ? access.BranchId : request.BranchId;
        var token = branchId is { } scoped ? BranchTree.Token(scoped) : string.Empty;

        var to = _clock.Today;
        var from = to.AddDays(-(Days - 1));

        var people = await _context.Employees.AsNoTracking()
            .Where(e => e.Status == EmployeeStatus.Active)
            .Where(e => branchId == null || e.BranchPeriods.Any(b => b.Branch.Path.Contains(token) && b.EndDate == null))
            .Select(e => new { e.Id, e.Position })
            .ToListAsync(cancellationToken);

        var ids = people.Select(p => p.Id).ToList();

        var sick = await _context.Absences.AsNoTracking()
            .Where(a => ids.Contains(a.EmployeeId) && a.Status == AbsenceStatus.Approved && a.Type == AbsenceType.SickLeave
                && a.StartDate <= to && a.EndDate >= from)
            .Select(a => new { a.EmployeeId, a.StartDate, a.EndDate })
            .ToListAsync(cancellationToken);

        var workdays = Enumerable.Range(0, Days).Select(i => from.AddDays(i)).Count(IsWeekday);
        var sickDaysByPerson = sick
            .GroupBy(a => a.EmployeeId)
            .ToDictionary(g => g.Key, g => g.Sum(a => WeekdaysBetween(a.StartDate < from ? from : a.StartDate, a.EndDate > to ? to : a.EndDate)));

        return people
            .GroupBy(p => p.Position.Trim().ToLowerInvariant())
            .Select(g => new AbsenceRateDto
            {
                Position = g.First().Position.Trim(),
                People = g.Count(),
                SickRate = Math.Min(1m, Math.Round(g.Sum(p => sickDaysByPerson.GetValueOrDefault(p.Id)) / (decimal)(g.Count() * workdays), 4)),
            })
            .OrderBy(r => r.Position)
            .ToList();
    }

    private static bool IsWeekday(DateOnly day) => day.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday);

    private static int WeekdaysBetween(DateOnly from, DateOnly to)
    {
        var n = 0;
        for (var day = from; day <= to; day = day.AddDays(1))
        {
            if (IsWeekday(day)) n++;
        }

        return n;
    }
}
