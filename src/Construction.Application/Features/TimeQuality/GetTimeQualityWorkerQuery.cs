using Construction.Application.Common;
using Construction.Application.Common.Exceptions;
using Construction.Application.Common.Interfaces;
using Construction.Domain.Entities;
using Construction.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Construction.Application.Features.TimeQuality;

/// <summary>One worker's clocking in the period: the same counters as the overview, their shifts, and the messages the office sent.</summary>
/// <remarks>
/// A foreman or project manager sees only the shifts on their own sites, and a worker who has none there is not found.
/// Read-only, like the overview.
/// </remarks>
public record GetTimeQualityWorkerQuery : IRequest<TimeQualityWorkerDetailDto>
{
    public Guid EmployeeId { get; init; }

    public DateOnly? From { get; init; }

    public DateOnly? To { get; init; }
}

public class TimeQualityWorkerDetailDto
{
    public Guid EmployeeId { get; init; }

    public string Name { get; init; } = null!;

    /// <summary>Whether the worker has an account that can receive a message.</summary>
    public bool CanBeNotified { get; init; }

    public DateOnly From { get; init; }

    public DateOnly To { get; init; }

    public TimeQualityCounts Counts { get; init; } = new();

    public IReadOnlyList<TimeQualityShiftDto> Shifts { get; init; } = [];

    public IReadOnlyList<TimeQualityMessageDto> Messages { get; init; } = [];
}

public class TimeQualityShiftDto
{
    public Guid Id { get; init; }

    public DateTime StartedAt { get; init; }

    public DateTime? EndedAt { get; init; }

    public int BreakMinutes { get; init; }

    public string? Site { get; init; }

    public bool ViaWeb { get; init; }

    public IReadOnlyList<string> Flags { get; init; } = [];
}

public class TimeQualityMessageDto
{
    public DateTime SentAt { get; init; }

    public string Title { get; init; } = null!;

    public string Body { get; init; } = null!;

    public bool Read { get; init; }
}

public class GetTimeQualityWorkerQueryHandler : IRequestHandler<GetTimeQualityWorkerQuery, TimeQualityWorkerDetailDto>
{
    private const int MaxDays = 92;
    private const int MaxShifts = 60;

    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _clock;

    public GetTimeQualityWorkerQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser, IDateTimeProvider clock)
    {
        _context = context;
        _currentUser = currentUser;
        _clock = clock;
    }

    public async Task<TimeQualityWorkerDetailDto> Handle(GetTimeQualityWorkerQuery request, CancellationToken cancellationToken)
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

        var employee = await _context.Employees.AsNoTracking()
            .Where(e => e.Id == request.EmployeeId)
            .Select(e => new { e.Id, Name = e.FirstName + " " + e.LastName })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException(nameof(Employee), request.EmployeeId);

        var (start, endExclusive) = CompanyTime.Window(from, to);
        var query = _context.TimeEntries.AsNoTracking()
            .Where(t => t.EmployeeId == request.EmployeeId && t.Status != TimeEntryStatus.Rejected
                && t.StartedAt >= start && t.StartedAt < endExclusive);

        var scoped = false;
        if (await SiteScope.OwnProjectIdsAsync(_context, _currentUser, _clock.Today, cancellationToken) is { } own)
        {
            scoped = true;
            query = query.Where(t => t.ProjectId != null && own.Contains(t.ProjectId.Value));
        }

        var rows = await query
            .OrderByDescending(t => t.StartedAt)
            .Select(t => new
            {
                t.Id, t.StartedAt, t.EndedAt, t.BreakMinutes, t.AutoClosed, t.ViaWeb, t.EndLatitude, t.EndLongitude,
                Site = t.Project != null ? t.Project.Name : null,
                SiteLat = t.Project != null ? t.Project.Latitude : null,
                SiteLon = t.Project != null ? t.Project.Longitude : null,
                SiteStart = t.Project != null ? t.Project.ShiftStartTime : null,
            })
            .ToListAsync(cancellationToken);

        if (scoped && rows.Count == 0)
        {
            throw new NotFoundException(nameof(Employee), request.EmployeeId);
        }

        var counts = new TimeQualityCounts();
        var shifts = new List<TimeQualityShiftDto>();
        foreach (var r in rows)
        {
            var facts = new ShiftFacts(r.StartedAt, r.EndedAt, r.BreakMinutes, r.AutoClosed, r.ViaWeb,
                r.EndLatitude, r.EndLongitude, r.SiteLat, r.SiteLon, r.SiteStart);
            TimeQualityRules.Add(counts, facts);

            if (shifts.Count < MaxShifts)
            {
                shifts.Add(new TimeQualityShiftDto
                {
                    Id = r.Id, StartedAt = r.StartedAt, EndedAt = r.EndedAt, BreakMinutes = r.BreakMinutes,
                    Site = r.Site, ViaWeb = r.ViaWeb, Flags = TimeQualityRules.Flags(facts),
                });
            }
        }

        var userId = await _context.Users.AsNoTracking()
            .Where(u => u.EmployeeId == request.EmployeeId && u.IsActive)
            .Select(u => (Guid?)u.Id)
            .FirstOrDefaultAsync(cancellationToken);

        var messages = new List<TimeQualityMessageDto>();
        if (userId is { } uid)
        {
            var since = _clock.UtcNow.AddDays(-180);
            messages = await _context.Notifications.AsNoTracking()
                .Where(n => n.UserId == uid && n.Type == NotificationType.DirectMessage && n.CreatedAt >= since)
                .OrderByDescending(n => n.CreatedAt)
                .Take(20)
                .Select(n => new TimeQualityMessageDto { SentAt = n.CreatedAt, Title = n.Title, Body = n.Body, Read = n.IsRead })
                .ToListAsync(cancellationToken);
        }

        return new TimeQualityWorkerDetailDto
        {
            EmployeeId = employee.Id, Name = employee.Name, CanBeNotified = userId is not null,
            From = from, To = to, Counts = counts, Shifts = shifts, Messages = messages,
        };
    }
}
