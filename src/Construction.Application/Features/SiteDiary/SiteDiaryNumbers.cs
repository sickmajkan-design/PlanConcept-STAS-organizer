using Construction.Application.Common;
using Construction.Application.Common.Interfaces;
using Construction.Domain.Entities;
using Construction.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Construction.Application.Features.SiteDiary;

public sealed record DiaryPositionCount(string Position, int Count);

/// <summary>The part of a diary day nobody types. This is also what is frozen when the day is locked.</summary>
public sealed record DiaryNumbers(
    int Workers,
    IReadOnlyList<DiaryPositionCount> Positions,
    int Minutes,
    int RunningShifts,
    IReadOnlyList<string> Equipment);

public sealed record DiaryPerson(Guid Id, string Name, string Position);

/// <summary>Where the schedule and the shifts of a day disagree.</summary>
public sealed record DiaryMismatch(IReadOnlyList<DiaryPerson> ScheduledWithoutShift, IReadOnlyList<DiaryPerson> ShiftWithoutSchedule);

public sealed record DiaryDayNumbers(DiaryNumbers Numbers, DiaryMismatch Mismatch);

public static class SiteDiaryNumbers
{
    /// <summary>
    /// The numbers of one site for each day of the range, both ends included. Hours follow docs/PRAVILA_SATI.md:
    /// whole minutes per shift less its break, the whole shift on the day it started, approved and waiting shifts but
    /// never rejected ones, and a shift still running is counted apart, not added.
    /// </summary>
    public static async Task<Dictionary<DateOnly, DiaryDayNumbers>> LoadAsync(
        IApplicationDbContext context, Guid projectId, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var (start, end) = CompanyTime.Window(from, to);

        var shifts = await context.TimeEntries.AsNoTracking()
            .Where(t => t.ProjectId == projectId && t.StartedAt >= start && t.StartedAt < end
                && t.Status != TimeEntryStatus.Rejected)
            .Select(t => new
            {
                t.EmployeeId,
                t.StartedAt,
                t.EndedAt,
                t.BreakMinutes,
                Name = t.Employee.FirstName + " " + t.Employee.LastName,
                t.Employee.Position,
            })
            .ToListAsync(cancellationToken);

        var postings = await context.EmployeeProjects.AsNoTracking()
            .Where(a => a.ProjectId == projectId && a.StartDate <= to && (a.EndDate == null || a.EndDate >= from)
                && a.Employee.Status == EmployeeStatus.Active)
            .Select(a => new
            {
                a.EmployeeId,
                a.StartDate,
                a.EndDate,
                Name = a.Employee.FirstName + " " + a.Employee.LastName,
                a.Employee.Position,
            })
            .ToListAsync(cancellationToken);

        var postedIds = postings.Select(p => p.EmployeeId).Distinct().ToList();

        var absences = await context.Absences.AsNoTracking()
            .Where(a => postedIds.Contains(a.EmployeeId) && a.Status == AbsenceStatus.Approved
                && a.StartDate <= to && a.EndDate >= from)
            .Select(a => new { a.EmployeeId, a.StartDate, a.EndDate })
            .ToListAsync(cancellationToken);

        // Equipment: every stretch of every item that was on this site at all, so that the latest one of a day wins
        // even when it says the item has moved on.
        var onSite = context.EquipmentHolds
            .Where(h => h.ProjectId == projectId && h.From <= to && (h.To == null || h.To >= from))
            .Select(h => h.ItemId);

        var holds = await context.EquipmentHolds.AsNoTracking()
            .Where(h => h.From <= to && (h.To == null || h.To >= from) && onSite.Contains(h.ItemId))
            .ToListAsync(cancellationToken);

        var itemIds = holds.Select(h => h.ItemId).Distinct().ToList();

        var names = (await context.Vehicles.AsNoTracking().Where(v => itemIds.Contains(v.Id))
                .Select(v => new { v.Id, Name = v.Brand + " " + v.Model }).ToListAsync(cancellationToken))
            .Concat(await context.Tools.AsNoTracking().Where(t => itemIds.Contains(t.Id))
                .Select(t => new { t.Id, t.Name }).ToListAsync(cancellationToken))
            .ToDictionary(x => x.Id, x => x.Name);

        var shiftsByDay = shifts.ToLookup(s => CompanyTime.LocalDate(s.StartedAt));
        var result = new Dictionary<DateOnly, DiaryDayNumbers>();

        for (var day = from; day <= to; day = day.AddDays(1))
        {
            var today = shiftsByDay[day].ToList();
            var workers = today.DistinctBy(s => s.EmployeeId).ToList();
            var workerIds = workers.Select(w => w.EmployeeId).ToHashSet();

            var scheduled = postings
                .Where(p => p.StartDate <= day && (p.EndDate == null || p.EndDate >= day)
                    && !absences.Any(a => a.EmployeeId == p.EmployeeId && a.StartDate <= day && a.EndDate >= day))
                .DistinctBy(p => p.EmployeeId)
                .ToList();
            var scheduledIds = scheduled.Select(p => p.EmployeeId).ToHashSet();

            var equipment = holds
                .Where(h => h.From <= day && (h.To == null || h.To >= day))
                .GroupBy(h => (h.Kind, h.ItemId))
                .Select(g => g.OrderByDescending(h => h.From).ThenByDescending(h => h.CreatedAt).First())
                .Where(h => h.ProjectId == projectId && names.ContainsKey(h.ItemId))
                .Select(h => names[h.ItemId])
                .Order(StringComparer.CurrentCulture)
                .ToList();

            var numbers = new DiaryNumbers(
                workers.Count,
                workers.GroupBy(w => w.Position)
                    .Select(g => new DiaryPositionCount(g.Key, g.Count()))
                    .OrderByDescending(p => p.Count).ThenBy(p => p.Position)
                    .ToList(),
                today.Where(s => s.EndedAt != null)
                    .Sum(s => (int)Math.Floor((s.EndedAt!.Value - s.StartedAt).TotalMinutes) - s.BreakMinutes),
                today.Count(s => s.EndedAt == null),
                equipment);

            // shortcut: on a free weekend nobody is reported missing; public holidays are not left out yet.
            var working = workers.Count > 0 || day.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday);

            var mismatch = new DiaryMismatch(
                working
                    ? scheduled.Where(p => !workerIds.Contains(p.EmployeeId))
                        .Select(p => new DiaryPerson(p.EmployeeId, p.Name, p.Position)).OrderBy(p => p.Name).ToList()
                    : [],
                workers.Where(w => !scheduledIds.Contains(w.EmployeeId))
                    .Select(w => new DiaryPerson(w.EmployeeId, w.Name, w.Position)).OrderBy(p => p.Name).ToList());

            result[day] = new DiaryDayNumbers(numbers, mismatch);
        }

        return result;
    }
}
