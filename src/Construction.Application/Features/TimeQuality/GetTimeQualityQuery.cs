using Construction.Application.Common;
using Construction.Application.Common.Interfaces;
using Construction.Application.Features.TimeEntries.Models;
using Construction.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Construction.Application.Features.TimeQuality;

/// <summary>
/// How well people clock their shifts, for the office: who is closed by the system, who clocks out without a
/// location, who has very long or very short shifts. Read-only; changes nothing about hours.
/// </summary>
/// <remarks>
/// Follows docs/PRAVILA_SATI.md: rejected shifts are not counted, a shift belongs to the company day it started on,
/// a running shift has no duration and is counted apart, and durations are exact (no rounding before comparing).
/// A foreman or project manager sees only the shifts on the sites they are posted to.
/// </remarks>
public record GetTimeQualityQuery : IRequest<TimeQualityDto>
{
    public DateOnly? From { get; init; }

    public DateOnly? To { get; init; }
}

public class TimeQualityDto
{
    public DateOnly From { get; init; }

    public DateOnly To { get; init; }

    public TimeQualityCounts Totals { get; init; } = new();

    public IReadOnlyList<TimeQualityWorkerDto> Workers { get; init; } = [];

    public IReadOnlyList<TimeQualitySiteDto> Sites { get; init; } = [];

    /// <summary>Sites with shifts in the period, and how many of them have coordinates / a shift start time.</summary>
    public int SitesInPeriod { get; init; }

    public int SitesWithCoordinates { get; init; }

    public int SitesWithStartTime { get; init; }
}

public class TimeQualityCounts
{
    /// <summary>Shifts that have ended.</summary>
    public int Finished { get; set; }

    /// <summary>Shifts still running.</summary>
    public int Running { get; set; }

    public int AutoClosed { get; set; }

    /// <summary>Finished by the worker (not auto-closed), from the phone or the panel, with no position.</summary>
    public int EndWithoutLocation { get; set; }

    public int EndWithLocation { get; set; }

    /// <summary>Of those with a position and a site with coordinates: within the tolerance / outside it.</summary>
    public int EndInside { get; set; }

    public int EndOutside { get; set; }

    public int Long { get; set; }

    public int Short { get; set; }

    public int ViaWeb { get; set; }

    /// <summary>Clock-ins after the site's start time plus the allowed delay, and the shifts where that could be judged.</summary>
    public int Late { get; set; }

    public int LateJudged { get; set; }
}

public class TimeQualityWorkerDto
{
    public Guid EmployeeId { get; init; }

    public string Name { get; init; } = null!;

    public TimeQualityCounts Counts { get; init; } = new();
}

public class TimeQualitySiteDto
{
    public Guid? ProjectId { get; init; }

    public string Name { get; init; } = null!;

    public bool HasCoordinates { get; init; }

    public TimeOnly? StartTime { get; init; }

    public TimeQualityCounts Counts { get; init; } = new();
}

/// <summary>One shift as the rules see it, so the classification can be tested without a database.</summary>
public record ShiftFacts(
    DateTime StartedAt,
    DateTime? EndedAt,
    int BreakMinutes,
    bool AutoClosed,
    bool ViaWeb,
    double? EndLatitude,
    double? EndLongitude,
    double? SiteLatitude,
    double? SiteLongitude,
    TimeOnly? SiteStartTime);

public static class TimeQualityRules
{
    public static readonly TimeSpan LongShift = TimeSpan.FromHours(12);

    public static readonly TimeSpan ShortShift = TimeSpan.FromMinutes(5);

    public static readonly TimeSpan LateAfter = TimeSpan.FromMinutes(15);

    /// <summary>The tags one shift earns, using the same rules as <see cref="Add"/>.</summary>
    public static IReadOnlyList<string> Flags(ShiftFacts s)
    {
        var flags = new List<string>();
        if (s.SiteStartTime is { } start
            && CompanyTime.LocalTimeOfDay(s.StartedAt).ToTimeSpan() - start.ToTimeSpan() > LateAfter)
        {
            flags.Add("late");
        }

        if (s.EndedAt is not { } end)
        {
            flags.Add("running");
            return flags;
        }

        if (s.AutoClosed)
        {
            flags.Add("autoClosed");
            return flags;
        }

        var worked = end - s.StartedAt - TimeSpan.FromMinutes(s.BreakMinutes);
        if (worked > LongShift) flags.Add("long");
        if (worked < ShortShift) flags.Add("short");

        if (s.EndLatitude is not { } lat || s.EndLongitude is not { } lon)
        {
            flags.Add("noLocation");
        }
        else if (s.SiteLatitude is { } siteLat && s.SiteLongitude is { } siteLon
            && GeoDistance.Meters(lat, lon, siteLat, siteLon) > GeoDistance.LocationToleranceMeters)
        {
            flags.Add("outside");
        }

        return flags;
    }

    /// <summary>Adds one shift to the counters.</summary>
    public static void Add(TimeQualityCounts c, ShiftFacts s)
    {
        if (s.ViaWeb)
        {
            c.ViaWeb++;
        }

        if (s.SiteStartTime is { } start)
        {
            c.LateJudged++;
            var local = CompanyTime.LocalTimeOfDay(s.StartedAt);
            if (local.ToTimeSpan() - start.ToTimeSpan() > LateAfter)
            {
                c.Late++;
            }
        }

        if (s.EndedAt is not { } end)
        {
            c.Running++;
            return;
        }

        c.Finished++;

        if (s.AutoClosed)
        {
            c.AutoClosed++;
            return;
        }

        var worked = end - s.StartedAt - TimeSpan.FromMinutes(s.BreakMinutes);
        if (worked > LongShift)
        {
            c.Long++;
        }

        if (worked < ShortShift)
        {
            c.Short++;
        }

        if (s.EndLatitude is not { } lat || s.EndLongitude is not { } lon)
        {
            c.EndWithoutLocation++;
            return;
        }

        c.EndWithLocation++;
        if (s.SiteLatitude is { } siteLat && s.SiteLongitude is { } siteLon)
        {
            if (GeoDistance.Meters(lat, lon, siteLat, siteLon) <= GeoDistance.LocationToleranceMeters)
            {
                c.EndInside++;
            }
            else
            {
                c.EndOutside++;
            }
        }
    }
}

public class GetTimeQualityQueryHandler : IRequestHandler<GetTimeQualityQuery, TimeQualityDto>
{
    private const int MaxDays = 92;

    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _clock;

    public GetTimeQualityQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser, IDateTimeProvider clock)
    {
        _context = context;
        _currentUser = currentUser;
        _clock = clock;
    }

    public async Task<TimeQualityDto> Handle(GetTimeQualityQuery request, CancellationToken cancellationToken)
    {
        var to = request.To ?? _clock.Today;
        var from = request.From ?? to.AddDays(-29);
        if (from > to)
        {
            (from, to) = (to, from);
        }

        if (to.DayNumber - from.DayNumber >= MaxDays)
        {
            from = to.AddDays(-(MaxDays - 1));
        }

        var (start, endExclusive) = CompanyTime.Window(from, to);

        var query = _context.TimeEntries.AsNoTracking()
            .Where(t => t.Status != TimeEntryStatus.Rejected && t.StartedAt >= start && t.StartedAt < endExclusive);

        if (await SiteScope.OwnProjectIdsAsync(_context, _currentUser, _clock.Today, cancellationToken) is { } own)
        {
            query = query.Where(t => t.ProjectId != null && own.Contains(t.ProjectId.Value));
        }

        var rows = await query
            .Select(t => new
            {
                t.EmployeeId,
                Name = t.Employee.FirstName + " " + t.Employee.LastName,
                t.ProjectId,
                ProjectName = t.Project != null ? t.Project.Name : null,
                SiteLat = t.Project != null ? t.Project.Latitude : null,
                SiteLon = t.Project != null ? t.Project.Longitude : null,
                SiteStart = t.Project != null ? t.Project.ShiftStartTime : null,
                t.StartedAt, t.EndedAt, t.BreakMinutes, t.AutoClosed, t.ViaWeb, t.EndLatitude, t.EndLongitude,
            })
            .ToListAsync(cancellationToken);

        var totals = new TimeQualityCounts();
        var workers = new Dictionary<Guid, (string Name, TimeQualityCounts Counts)>();
        var sites = new Dictionary<Guid, (string Name, bool Coords, TimeOnly? Start, TimeQualityCounts Counts)>();
        var noSite = new TimeQualityCounts();

        foreach (var r in rows)
        {
            var facts = new ShiftFacts(r.StartedAt, r.EndedAt, r.BreakMinutes, r.AutoClosed, r.ViaWeb,
                r.EndLatitude, r.EndLongitude, r.SiteLat, r.SiteLon, r.SiteStart);

            TimeQualityRules.Add(totals, facts);

            if (!workers.TryGetValue(r.EmployeeId, out var w))
            {
                workers[r.EmployeeId] = w = (r.Name, new TimeQualityCounts());
            }

            TimeQualityRules.Add(w.Counts, facts);

            if (r.ProjectId is { } pid)
            {
                if (!sites.TryGetValue(pid, out var s))
                {
                    sites[pid] = s = (r.ProjectName ?? string.Empty, r.SiteLat != null && r.SiteLon != null, r.SiteStart, new TimeQualityCounts());
                }

                TimeQualityRules.Add(s.Counts, facts);
            }
            else
            {
                TimeQualityRules.Add(noSite, facts);
            }
        }

        var siteList = sites
            .Select(s => new TimeQualitySiteDto
            {
                ProjectId = s.Key, Name = s.Value.Name, HasCoordinates = s.Value.Coords, StartTime = s.Value.Start, Counts = s.Value.Counts,
            })
            .OrderByDescending(s => s.Counts.Finished + s.Counts.Running)
            .ToList();

        return new TimeQualityDto
        {
            From = from,
            To = to,
            Totals = totals,
            Workers = workers
                .Select(w => new TimeQualityWorkerDto { EmployeeId = w.Key, Name = w.Value.Name, Counts = w.Value.Counts })
                .OrderByDescending(w => w.Counts.AutoClosed + w.Counts.EndWithoutLocation + w.Counts.Long + w.Counts.Short)
                .ThenByDescending(w => w.Counts.Finished)
                .ToList(),
            Sites = siteList,
            SitesInPeriod = siteList.Count,
            SitesWithCoordinates = siteList.Count(s => s.HasCoordinates),
            SitesWithStartTime = siteList.Count(s => s.StartTime != null),
        };
    }
}
