using System.Text.Json;
using Construction.Application.Common;
using Construction.Application.Common.Exceptions;
using Construction.Application.Common.Interfaces;
using Construction.Application.Features.Branches;
using Construction.Domain.Entities;
using Construction.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Construction.Application.Features.SiteDiary;

public sealed record DiaryStallDto(DiaryStallReason Reason, int Minutes, string? Note);

public sealed record DiaryPhotoDto(
    Guid Id, Guid ClientId, string FileName, long SizeBytes, DateTime? TakenAt, double? Latitude, double? Longitude, string? Caption);

public sealed class DiaryDayDto
{
    public Guid ProjectId { get; init; }

    public string ProjectName { get; init; } = "";

    public DateOnly Date { get; init; }

    public bool Exists { get; init; }

    public DiaryStatus Status { get; init; }

    public string? WorkText { get; init; }

    public IReadOnlyList<DiaryWorkType> WorkTypes { get; init; } = [];

    public DiaryWeather? Weather { get; init; }

    public string? MaterialNote { get; init; }

    public string? VisitorsNote { get; init; }

    public string? IncidentNote { get; init; }

    public IReadOnlyList<DiaryStallDto> Stalls { get; init; } = [];

    public IReadOnlyList<DiaryPhotoDto> Photos { get; init; } = [];

    /// <summary>Send it back with the next change; empty for a day not yet written.</summary>
    public uint? Version { get; init; }

    public DateTime? LockedAt { get; init; }

    public string? LockedByName { get; init; }

    public string? UnlockReason { get; init; }

    /// <summary>The numbers as they are now.</summary>
    public DiaryNumbers Live { get; init; } = null!;

    /// <summary>The numbers as they were when the day was locked. Null for a draft.</summary>
    public DiaryNumbers? Snapshot { get; init; }

    public DiaryMismatch Mismatch { get; init; } = null!;
}

public sealed class DiaryMonthDayDto
{
    public DateOnly Date { get; init; }

    public bool Exists { get; init; }

    public DiaryStatus Status { get; init; }

    public int Workers { get; init; }

    public int Minutes { get; init; }

    public int RunningShifts { get; init; }

    public int StallMinutes { get; init; }

    public int Photos { get; init; }
}

internal static class SiteDiaryReadAccess
{
    /// <summary>A foreman or project manager reads only the sites they are posted to; others are "not found".</summary>
    public static async Task EnsureAsync(
        IApplicationDbContext context, ICurrentUserService currentUser, DateOnly today, Guid projectId,
        CancellationToken cancellationToken)
    {
        if (await SiteScope.OwnProjectIdsAsync(context, currentUser, today, cancellationToken) is { } own
            && !own.Contains(projectId))
        {
            throw new HiddenRecordException(nameof(Project), projectId);
        }
    }
}

public record GetDiaryDayQuery(Guid ProjectId, DateOnly Date) : IRequest<DiaryDayDto>;

public class GetDiaryDayQueryHandler : IRequestHandler<GetDiaryDayQuery, DiaryDayDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _clock;

    public GetDiaryDayQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser, IDateTimeProvider clock)
    {
        _context = context;
        _currentUser = currentUser;
        _clock = clock;
    }

    public async Task<DiaryDayDto> Handle(GetDiaryDayQuery request, CancellationToken cancellationToken)
    {
        await SiteDiaryReadAccess.EnsureAsync(_context, _currentUser, _clock.Today, request.ProjectId, cancellationToken);
        var project = await SiteDiaryRules.ProjectAsync(_context, request.ProjectId, cancellationToken);

        var day = await _context.SiteDiaryDays.AsNoTracking()
            .Include(d => d.Stalls)
            .Include(d => d.Photos)
            .FirstOrDefaultAsync(d => d.ProjectId == request.ProjectId && d.Date == request.Date, cancellationToken);

        uint? version = null;
        string? lockedBy = null;

        if (day is not null)
        {
            version = await _context.SiteDiaryDays.Where(d => d.Id == day.Id)
                .Select(d => EF.Property<uint>(d, "Version"))
                .SingleAsync(cancellationToken);

            if (day.LockedByUserId is { } userId)
            {
                lockedBy = await _context.Users.AsNoTracking()
                    .Where(u => u.Id == userId)
                    .Select(u => u.Employee != null ? u.Employee.FirstName + " " + u.Employee.LastName : u.Email)
                    .FirstOrDefaultAsync(cancellationToken);
            }
        }

        var numbers = (await SiteDiaryNumbers.LoadAsync(
            _context, request.ProjectId, request.Date, request.Date, cancellationToken))[request.Date];

        return new DiaryDayDto
        {
            ProjectId = project.Id,
            ProjectName = project.Name,
            Date = request.Date,
            Exists = day is not null,
            Status = day?.Status ?? DiaryStatus.Draft,
            WorkText = day?.WorkText,
            WorkTypes = day?.WorkTypes ?? [],
            Weather = day?.Weather,
            MaterialNote = day?.MaterialNote,
            VisitorsNote = day?.VisitorsNote,
            IncidentNote = day?.IncidentNote,
            Stalls = day?.Stalls.OrderBy(s => s.Reason).ThenBy(s => s.Id)
                .Select(s => new DiaryStallDto(s.Reason, s.Minutes, s.Note)).ToList() ?? [],
            Photos = day?.Photos.OrderBy(p => p.SortOrder)
                .Select(p => new DiaryPhotoDto(
                    p.Id, p.ClientId, p.FileName, p.SizeBytes, p.TakenAt, p.Latitude, p.Longitude, p.Caption))
                .ToList() ?? [],
            Version = version,
            LockedAt = day?.LockedAt,
            LockedByName = lockedBy,
            UnlockReason = day?.UnlockReason,
            Live = numbers.Numbers,
            Snapshot = day?.Snapshot is { } json ? JsonSerializer.Deserialize<DiaryNumbers>(json) : null,
            Mismatch = numbers.Mismatch,
        };
    }
}

/// <summary>Every day of a month up to today, written or not. A locked day shows the numbers it was locked with.</summary>
public record GetDiaryMonthQuery(Guid ProjectId, int Year, int Month) : IRequest<IReadOnlyList<DiaryMonthDayDto>>;

public class GetDiaryMonthQueryValidator : AbstractValidator<GetDiaryMonthQuery>
{
    public GetDiaryMonthQueryValidator()
    {
        RuleFor(x => x.Year).InclusiveBetween(2020, 2100);
        RuleFor(x => x.Month).InclusiveBetween(1, 12);
    }
}

public class GetDiaryMonthQueryHandler : IRequestHandler<GetDiaryMonthQuery, IReadOnlyList<DiaryMonthDayDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _clock;

    public GetDiaryMonthQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser, IDateTimeProvider clock)
    {
        _context = context;
        _currentUser = currentUser;
        _clock = clock;
    }

    public async Task<IReadOnlyList<DiaryMonthDayDto>> Handle(GetDiaryMonthQuery request, CancellationToken cancellationToken)
    {
        await SiteDiaryReadAccess.EnsureAsync(_context, _currentUser, _clock.Today, request.ProjectId, cancellationToken);
        await SiteDiaryRules.ProjectAsync(_context, request.ProjectId, cancellationToken);

        var from = new DateOnly(request.Year, request.Month, 1);
        var to = from.AddMonths(1).AddDays(-1);

        if (to > _clock.Today)
        {
            to = _clock.Today;
        }

        if (to < from)
        {
            return [];
        }

        var written = await _context.SiteDiaryDays.AsNoTracking()
            .Where(d => d.ProjectId == request.ProjectId && d.Date >= from && d.Date <= to)
            .Select(d => new
            {
                d.Date,
                d.Status,
                d.Snapshot,
                StallMinutes = d.Stalls.Sum(s => s.Minutes),
                Photos = d.Photos.Count,
            })
            .ToDictionaryAsync(d => d.Date, cancellationToken);

        var numbers = await SiteDiaryNumbers.LoadAsync(_context, request.ProjectId, from, to, cancellationToken);

        return numbers.OrderByDescending(n => n.Key).Select(n =>
        {
            var day = written.GetValueOrDefault(n.Key);
            var shown = day?.Snapshot is { } json
                ? JsonSerializer.Deserialize<DiaryNumbers>(json)!
                : n.Value.Numbers;

            return new DiaryMonthDayDto
            {
                Date = n.Key,
                Exists = day is not null,
                Status = day?.Status ?? DiaryStatus.Draft,
                Workers = shown.Workers,
                Minutes = shown.Minutes,
                RunningShifts = shown.RunningShifts,
                StallMinutes = day?.StallMinutes ?? 0,
                Photos = day?.Photos ?? 0,
            };
        }).ToList();
    }
}

public enum DiaryCellState
{
    NoWork = 0,
    Missing = 1,
    Draft = 2,
    Locked = 3,
}

public sealed record DiaryOverviewSiteDto(Guid ProjectId, string ProjectName, IReadOnlyList<DiaryCellState> Days);

public sealed record DiaryOverviewDto(IReadOnlyList<DateOnly> Days, IReadOnlyList<DiaryOverviewSiteDto> Sites);

/// <summary>
/// Which sites wrote their day: the last <see cref="DayCount"/> days up to today, for every site the caller may see
/// that worked or wrote something in them. A day with shifts and no entry is missing.
/// </summary>
public record GetDiaryOverviewQuery : IRequest<DiaryOverviewDto>
{
    public const int DayCount = 7;

    public DateOnly? To { get; init; }

    public Guid? BranchId { get; init; }
}

public class GetDiaryOverviewQueryHandler : IRequestHandler<GetDiaryOverviewQuery, DiaryOverviewDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _clock;

    public GetDiaryOverviewQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser, IDateTimeProvider clock)
    {
        _context = context;
        _currentUser = currentUser;
        _clock = clock;
    }

    public async Task<DiaryOverviewDto> Handle(GetDiaryOverviewQuery request, CancellationToken cancellationToken)
    {
        var to = request.To is { } asked && asked < _clock.Today ? asked : _clock.Today;
        var from = to.AddDays(1 - GetDiaryOverviewQuery.DayCount);
        var (start, end) = CompanyTime.Window(from, to);
        var own = await SiteScope.OwnProjectIdsAsync(_context, _currentUser, _clock.Today, cancellationToken);

        var projects = _context.Projects.AsNoTracking().InBranch(request.BranchId);

        if (own is not null)
        {
            projects = projects.Where(p => own.Contains(p.Id));
        }

        var ids = projects.Select(p => p.Id);

        var shifts = (await _context.TimeEntries.AsNoTracking()
                .Where(t => t.ProjectId != null && ids.Contains(t.ProjectId.Value)
                    && t.StartedAt >= start && t.StartedAt < end && t.Status != TimeEntryStatus.Rejected)
                .Select(t => new { ProjectId = t.ProjectId!.Value, t.StartedAt })
                .ToListAsync(cancellationToken))
            .Select(t => (t.ProjectId, CompanyTime.LocalDate(t.StartedAt)))
            .ToHashSet();

        var written = await _context.SiteDiaryDays.AsNoTracking()
            .Where(d => ids.Contains(d.ProjectId) && d.Date >= from && d.Date <= to)
            .Select(d => new { d.ProjectId, d.Date, d.Status })
            .ToDictionaryAsync(d => (d.ProjectId, d.Date), d => d.Status, cancellationToken);

        var active = shifts.Select(s => s.ProjectId).Concat(written.Keys.Select(k => k.ProjectId)).ToHashSet();
        var names = await projects.Where(p => active.Contains(p.Id))
            .OrderBy(p => p.Name)
            .Select(p => new { p.Id, p.Name })
            .ToListAsync(cancellationToken);

        var days = Enumerable.Range(0, GetDiaryOverviewQuery.DayCount).Select(from.AddDays).ToList();

        return new DiaryOverviewDto(days, names.Select(p => new DiaryOverviewSiteDto(
            p.Id,
            p.Name,
            days.Select(day => written.TryGetValue((p.Id, day), out var status)
                    ? status == DiaryStatus.Locked ? DiaryCellState.Locked : DiaryCellState.Draft
                    : shifts.Contains((p.Id, day)) ? DiaryCellState.Missing : DiaryCellState.NoWork)
                .ToList())).ToList());
    }
}

public record DiaryPhotoContent(Stream Content, string ContentType, string FileName);

public record GetDiaryPhotoQuery(Guid ProjectId, DateOnly Date, Guid PhotoId) : IRequest<DiaryPhotoContent>;

public class GetDiaryPhotoQueryHandler : IRequestHandler<GetDiaryPhotoQuery, DiaryPhotoContent>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _clock;
    private readonly IFileStorage _storage;

    public GetDiaryPhotoQueryHandler(
        IApplicationDbContext context, ICurrentUserService currentUser, IDateTimeProvider clock, IFileStorage storage)
    {
        _context = context;
        _currentUser = currentUser;
        _clock = clock;
        _storage = storage;
    }

    public async Task<DiaryPhotoContent> Handle(GetDiaryPhotoQuery request, CancellationToken cancellationToken)
    {
        await SiteDiaryReadAccess.EnsureAsync(_context, _currentUser, _clock.Today, request.ProjectId, cancellationToken);

        var photo = await _context.SiteDiaryPhotos.AsNoTracking()
            .FirstOrDefaultAsync(
                p => p.Id == request.PhotoId && p.Day.ProjectId == request.ProjectId && p.Day.Date == request.Date,
                cancellationToken)
            ?? throw new NotFoundException(nameof(SiteDiaryPhoto), request.PhotoId);

        var content = await _storage.OpenReadAsync(photo.StorageKey, cancellationToken)
            ?? throw new NotFoundException("The picture is recorded but its file is missing from storage.");

        return new DiaryPhotoContent(content, photo.ContentType, photo.FileName);
    }
}
