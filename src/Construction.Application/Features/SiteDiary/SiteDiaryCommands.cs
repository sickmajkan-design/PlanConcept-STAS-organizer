using System.Text.Json;
using Construction.Application.Common;
using Construction.Application.Common.Behaviours;
using Construction.Application.Common.Exceptions;
using Construction.Application.Common.Interfaces;
using Construction.Application.Features.Attachments;
using Construction.Application.Features.Attachments.Commands.UploadAttachment;
using Construction.Domain.Entities;
using Construction.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Construction.Application.Features.SiteDiary;

public sealed record DiaryStallInput(DiaryStallReason Reason, int Minutes, string? Note = null);

/// <summary>The limits and the who-may-when rules every change to a diary day goes through.</summary>
public static class SiteDiaryRules
{
    /// <summary>How far back a foreman may still write; a project manager and above are not held to it.</summary>
    public const int ForemanBackdateDays = 14;

    /// <summary>How long the person who locked a day may take it back without giving a reason.</summary>
    public static readonly TimeSpan UndoWindow = TimeSpan.FromMinutes(10);

    public const int MaxPhotosPerDay = 30;

    /// <summary>shortcut: a fixed cap counted over the last 24 hours, beside the attachment quota and not part of it.</summary>
    public const int MaxPhotosPerAccountPerDay = 300;

    public static readonly string[] PhotoExtensions = [".jpg", ".jpeg", ".png", ".webp", ".heic"];

    public static void EnsureDateOpen(DateOnly date, DateOnly today, UserRole? role)
    {
        if (date > today)
        {
            throw new ConflictException("A day that has not come yet has no diary.");
        }

        if (role == UserRole.Foreman && date < today.AddDays(-ForemanBackdateDays))
        {
            throw new ForbiddenAccessException(
                $"Days older than {ForemanBackdateDays} days are written by the project manager or the office.");
        }
    }

    public static async Task<Project> ProjectAsync(IApplicationDbContext context, Guid projectId, CancellationToken cancellationToken) =>
        await context.Projects.AsNoTracking().FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken)
        ?? throw new NotFoundException(nameof(Project), projectId);

    /// <summary>A draft day that may still be changed by the caller.</summary>
    public static async Task<SiteDiaryDay> DraftAsync(
        IApplicationDbContext context, Guid projectId, DateOnly date, DateOnly today, UserRole? role,
        CancellationToken cancellationToken)
    {
        var day = await context.SiteDiaryDays
            .FirstOrDefaultAsync(d => d.ProjectId == projectId && d.Date == date, cancellationToken)
            ?? throw new NotFoundException("The diary of that day has not been started.");

        if (day.Status == DiaryStatus.Locked)
        {
            throw new ConflictException("The day is locked. Unlock it first.");
        }

        EnsureDateOpen(date, today, role);

        return day;
    }

    public static async Task SaveAsync(IApplicationDbContext context, CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (Exception exception) when (exception is DbUpdateConcurrencyException
            || exception is DbUpdateException { InnerException: System.Data.Common.DbException { SqlState: "23505" } })
        {
            // The row version or the one-day-per-site index: somebody else got there first. Any other database
            // failure (a too-long text, a deleted project) is not that and goes on as the error it is.
            throw new ConflictException("The day was changed by someone else in the meantime. Open it again.");
        }
    }
}

public record SaveDiaryDayCommand : IRequest, ISiteScoped
{
    public Guid ProjectId { get; init; }

    public DateOnly Date { get; init; }

    public string? WorkText { get; init; }

    public IReadOnlyList<DiaryWorkType> WorkTypes { get; init; } = [];

    public DiaryWeather? Weather { get; init; }

    public string? MaterialNote { get; init; }

    public string? VisitorsNote { get; init; }

    public string? IncidentNote { get; init; }

    public IReadOnlyList<DiaryStallInput> Stalls { get; init; } = [];

    /// <summary>The version the caller read. Empty for a day the caller believes does not exist yet.</summary>
    public uint? Version { get; init; }

    public Task<IReadOnlyList<SiteTarget>> SiteTargetsAsync(IApplicationDbContext context, CancellationToken cancellationToken) =>
        SiteTargets.ResolveAsync(context, cancellationToken, SiteTargets.Project(ProjectId));
}

public class SaveDiaryDayCommandValidator : AbstractValidator<SaveDiaryDayCommand>
{
    public SaveDiaryDayCommandValidator()
    {
        RuleFor(x => x.ProjectId).NotEmpty();
        RuleFor(x => x.WorkText).MaximumLength(4000);
        RuleFor(x => x.MaterialNote).MaximumLength(2000);
        RuleFor(x => x.VisitorsNote).MaximumLength(2000);
        RuleFor(x => x.IncidentNote).MaximumLength(2000);
        RuleFor(x => x.Weather).IsInEnum();
        RuleForEach(x => x.WorkTypes).IsInEnum();
        RuleFor(x => x.Stalls).Must(s => s.Count <= 10).WithMessage("At most 10 stoppages in one day.");
        RuleForEach(x => x.Stalls).ChildRules(stall =>
        {
            stall.RuleFor(s => s.Reason).IsInEnum();
            stall.RuleFor(s => s.Minutes).InclusiveBetween(1, 1440);
            stall.RuleFor(s => s.Note).MaximumLength(500);
        });
    }
}

public class SaveDiaryDayCommandHandler : IRequestHandler<SaveDiaryDayCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _clock;

    public SaveDiaryDayCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser, IDateTimeProvider clock)
    {
        _context = context;
        _currentUser = currentUser;
        _clock = clock;
    }

    public async Task Handle(SaveDiaryDayCommand request, CancellationToken cancellationToken)
    {
        await SiteDiaryRules.ProjectAsync(_context, request.ProjectId, cancellationToken);
        SiteDiaryRules.EnsureDateOpen(request.Date, _clock.Today, _currentUser.Role);

        var day = await _context.SiteDiaryDays
            .Include(d => d.Stalls)
            .FirstOrDefaultAsync(d => d.ProjectId == request.ProjectId && d.Date == request.Date, cancellationToken);

        if (day is null)
        {
            day = new SiteDiaryDay { Id = Guid.NewGuid(), ProjectId = request.ProjectId, Date = request.Date };
            _context.SiteDiaryDays.Add(day);
        }
        else
        {
            if (day.Status == DiaryStatus.Locked)
            {
                throw new ConflictException("The day is locked. Unlock it first.");
            }

            var current = await _context.SiteDiaryDays.Where(d => d.Id == day.Id)
                .Select(d => EF.Property<uint>(d, "Version"))
                .SingleAsync(cancellationToken);

            if (request.Version != current)
            {
                throw new ConflictException("The day was changed by someone else in the meantime. Open it again.");
            }

            _context.SiteDiaryStalls.RemoveRange(day.Stalls);
        }

        day.WorkText = Clean(request.WorkText);
        day.WorkTypes = request.WorkTypes.Distinct().Order().ToList();
        day.Weather = request.Weather;
        day.MaterialNote = Clean(request.MaterialNote);
        day.VisitorsNote = Clean(request.VisitorsNote);
        day.IncidentNote = Clean(request.IncidentNote);
        // Also when only the stoppages changed, so that the row version moves.
        day.UpdatedAt = _clock.UtcNow;

        foreach (var stall in request.Stalls)
        {
            _context.SiteDiaryStalls.Add(new SiteDiaryStall
            {
                DayId = day.Id,
                Reason = stall.Reason,
                Minutes = stall.Minutes,
                Note = Clean(stall.Note),
            });
        }

        await SiteDiaryRules.SaveAsync(_context, cancellationToken);
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

public record LockDiaryDayCommand(Guid ProjectId, DateOnly Date) : IRequest, ISiteScoped
{
    public Task<IReadOnlyList<SiteTarget>> SiteTargetsAsync(IApplicationDbContext context, CancellationToken cancellationToken) =>
        SiteTargets.ResolveAsync(context, cancellationToken, SiteTargets.Project(ProjectId));
}

public class LockDiaryDayCommandHandler : IRequestHandler<LockDiaryDayCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _clock;

    public LockDiaryDayCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser, IDateTimeProvider clock)
    {
        _context = context;
        _currentUser = currentUser;
        _clock = clock;
    }

    public async Task Handle(LockDiaryDayCommand request, CancellationToken cancellationToken)
    {
        var day = await _context.SiteDiaryDays
            .FirstOrDefaultAsync(d => d.ProjectId == request.ProjectId && d.Date == request.Date, cancellationToken)
            ?? throw new NotFoundException("The diary of that day has not been started.");

        // Sent twice from a phone with a bad line: the second one changes nothing.
        if (day.Status == DiaryStatus.Locked)
        {
            return;
        }

        SiteDiaryRules.EnsureDateOpen(request.Date, _clock.Today, _currentUser.Role);

        if (day.WorkText is null && day.WorkTypes.Count == 0)
        {
            throw new ConflictException("Write what was done before locking the day.");
        }

        var numbers = await SiteDiaryNumbers.LoadAsync(
            _context, request.ProjectId, request.Date, request.Date, cancellationToken);

        day.Snapshot = JsonSerializer.Serialize(numbers[request.Date].Numbers);
        day.Status = DiaryStatus.Locked;
        day.LockedAt = _clock.UtcNow;
        day.LockedByUserId = _currentUser.UserId;
        day.UnlockReason = null;

        await SiteDiaryRules.SaveAsync(_context, cancellationToken);
    }
}

public record UnlockDiaryDayCommand(Guid ProjectId, DateOnly Date, string? Reason) : IRequest, ISiteScoped
{
    public Task<IReadOnlyList<SiteTarget>> SiteTargetsAsync(IApplicationDbContext context, CancellationToken cancellationToken) =>
        SiteTargets.ResolveAsync(context, cancellationToken, SiteTargets.Project(ProjectId));
}

public class UnlockDiaryDayCommandValidator : AbstractValidator<UnlockDiaryDayCommand>
{
    public UnlockDiaryDayCommandValidator()
    {
        RuleFor(x => x.Reason).MaximumLength(500);
    }
}

public class UnlockDiaryDayCommandHandler : IRequestHandler<UnlockDiaryDayCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _clock;

    public UnlockDiaryDayCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser, IDateTimeProvider clock)
    {
        _context = context;
        _currentUser = currentUser;
        _clock = clock;
    }

    public async Task Handle(UnlockDiaryDayCommand request, CancellationToken cancellationToken)
    {
        var day = await _context.SiteDiaryDays
            .FirstOrDefaultAsync(d => d.ProjectId == request.ProjectId && d.Date == request.Date, cancellationToken)
            ?? throw new NotFoundException("The diary of that day has not been started.");

        if (day.Status != DiaryStatus.Locked)
        {
            return;
        }

        var undo = day.LockedByUserId == _currentUser.UserId
            && _clock.UtcNow - day.LockedAt <= SiteDiaryRules.UndoWindow;

        if (!undo)
        {
            if (_currentUser.Role == UserRole.Foreman)
            {
                throw new ForbiddenAccessException("A locked day is unlocked by the project manager or the office.");
            }

            if (string.IsNullOrWhiteSpace(request.Reason))
            {
                throw new ConflictException("Say why the day is being unlocked.");
            }
        }

        day.Status = DiaryStatus.Draft;
        day.Snapshot = null;
        day.LockedAt = null;
        day.LockedByUserId = null;
        day.UnlockReason = string.IsNullOrWhiteSpace(request.Reason) ? null : request.Reason.Trim();

        await SiteDiaryRules.SaveAsync(_context, cancellationToken);
    }
}

public record DeleteDiaryDayCommand(Guid ProjectId, DateOnly Date) : IRequest, ISiteScoped
{
    public Task<IReadOnlyList<SiteTarget>> SiteTargetsAsync(IApplicationDbContext context, CancellationToken cancellationToken) =>
        SiteTargets.ResolveAsync(context, cancellationToken, SiteTargets.Project(ProjectId));
}

public class DeleteDiaryDayCommandHandler : IRequestHandler<DeleteDiaryDayCommand>
{
    private readonly IApplicationDbContext _context;

    public DeleteDiaryDayCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task Handle(DeleteDiaryDayCommand request, CancellationToken cancellationToken)
    {
        var day = await _context.SiteDiaryDays
            .FirstOrDefaultAsync(d => d.ProjectId == request.ProjectId && d.Date == request.Date, cancellationToken)
            ?? throw new NotFoundException("The diary of that day has not been started.");

        if (day.Status == DiaryStatus.Locked)
        {
            throw new ConflictException("A locked day is not deleted. Unlock it first.");
        }

        _context.SiteDiaryDays.Remove(day);
        await SiteDiaryRules.SaveAsync(_context, cancellationToken);
    }
}

public record AddDiaryPhotoCommand : IRequest<Guid>, ISiteScoped
{
    public Guid ProjectId { get; init; }

    public DateOnly Date { get; init; }

    public Guid ClientId { get; init; }

    public string FileName { get; init; } = "";

    public long SizeBytes { get; init; }

    public Stream Content { get; init; } = Stream.Null;

    public DateTime? TakenAt { get; init; }

    public double? Latitude { get; init; }

    public double? Longitude { get; init; }

    public string? Caption { get; init; }

    public Task<IReadOnlyList<SiteTarget>> SiteTargetsAsync(IApplicationDbContext context, CancellationToken cancellationToken) =>
        SiteTargets.ResolveAsync(context, cancellationToken, SiteTargets.Project(ProjectId));
}

public class AddDiaryPhotoCommandValidator : AbstractValidator<AddDiaryPhotoCommand>
{
    public AddDiaryPhotoCommandValidator()
    {
        RuleFor(x => x.ClientId).NotEmpty();
        RuleFor(x => x.FileName)
            .Must(name => SiteDiaryRules.PhotoExtensions.Contains(Path.GetExtension(name ?? "").ToLowerInvariant()))
            .WithMessage("Only pictures are accepted: " + string.Join(", ", SiteDiaryRules.PhotoExtensions));
        RuleFor(x => x.SizeBytes)
            .GreaterThan(0).WithMessage("The file is empty.")
            .LessThanOrEqualTo(AttachmentRules.MaxSizeBytes)
            .WithMessage($"The file is larger than the {AttachmentRules.MaxSizeBytes / (1024 * 1024)} MB limit.");
        RuleFor(x => x.Caption).MaximumLength(200);
        RuleFor(x => x.Latitude).InclusiveBetween(-90, 90);
        RuleFor(x => x.Longitude).InclusiveBetween(-180, 180);
    }
}

public class AddDiaryPhotoCommandHandler : IRequestHandler<AddDiaryPhotoCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _clock;
    private readonly IFileStorage _storage;
    private readonly IVirusScanner _virusScanner;

    public AddDiaryPhotoCommandHandler(
        IApplicationDbContext context, ICurrentUserService currentUser, IDateTimeProvider clock,
        IFileStorage storage, IVirusScanner virusScanner)
    {
        _context = context;
        _currentUser = currentUser;
        _clock = clock;
        _storage = storage;
        _virusScanner = virusScanner;
    }

    public async Task<Guid> Handle(AddDiaryPhotoCommand request, CancellationToken cancellationToken)
    {
        var existing = await _context.SiteDiaryPhotos
            .Where(p => p.Day.ProjectId == request.ProjectId && p.Day.Date == request.Date && p.ClientId == request.ClientId)
            .Select(p => (Guid?)p.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (existing is { } sent)
        {
            return sent;
        }

        var day = await SiteDiaryRules.DraftAsync(
            _context, request.ProjectId, request.Date, _clock.Today, _currentUser.Role, cancellationToken);

        var orders = await _context.SiteDiaryPhotos.Where(p => p.DayId == day.Id)
            .Select(p => p.SortOrder).ToListAsync(cancellationToken);

        if (orders.Count >= SiteDiaryRules.MaxPhotosPerDay)
        {
            throw new ConflictException($"One day holds at most {SiteDiaryRules.MaxPhotosPerDay} pictures.");
        }

        var since = _clock.UtcNow.AddHours(-24);

        if (await _context.SiteDiaryPhotos.CountAsync(
                p => p.UploadedByUserId == _currentUser.UserId && p.CreatedAt >= since, cancellationToken)
            >= SiteDiaryRules.MaxPhotosPerAccountPerDay)
        {
            throw new ConflictException("The daily limit for uploads has been reached. Try again tomorrow.");
        }

        var fileName = AttachmentRules.SanitiseFileName(request.FileName);
        var contentType = AttachmentRules.ResolveContentType(fileName)
            ?? throw new ConflictException("That file type is not accepted.");

        var content = await UploadAttachmentCommandHandler.VerifySignatureAsync(request.Content, fileName, cancellationToken);
        await _virusScanner.EnsureCleanAsync(content, cancellationToken);

        var photo = new SiteDiaryPhoto
        {
            Id = Guid.NewGuid(),
            DayId = day.Id,
            ClientId = request.ClientId,
            SortOrder = orders.Count == 0 ? 0 : orders.Max() + 1,
            FileName = fileName,
            ContentType = contentType,
            SizeBytes = request.SizeBytes,
            StorageKey = $"site-diary/{request.ProjectId:N}/{Guid.NewGuid():N}{Path.GetExtension(fileName).ToLowerInvariant()}",
            TakenAt = request.TakenAt?.ToUniversalTime(),
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            Caption = string.IsNullOrWhiteSpace(request.Caption) ? null : request.Caption.Trim(),
            UploadedByUserId = _currentUser.UserId,
        };

        // Bytes first, row second: a row promising a file that is not there is worse than a file nobody points at.
        await _storage.SaveAsync(photo.StorageKey, content, contentType, cancellationToken);

        try
        {
            _context.SiteDiaryPhotos.Add(photo);
            await SiteDiaryRules.SaveAsync(_context, cancellationToken);
        }
        catch
        {
            await _storage.DeleteAsync(photo.StorageKey, CancellationToken.None);
            throw;
        }

        return photo.Id;
    }
}

public record DeleteDiaryPhotoCommand(Guid ProjectId, DateOnly Date, Guid PhotoId) : IRequest, ISiteScoped
{
    public Task<IReadOnlyList<SiteTarget>> SiteTargetsAsync(IApplicationDbContext context, CancellationToken cancellationToken) =>
        SiteTargets.ResolveAsync(context, cancellationToken, SiteTargets.Project(ProjectId));
}

public class DeleteDiaryPhotoCommandHandler : IRequestHandler<DeleteDiaryPhotoCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _clock;
    private readonly IFileStorage _storage;

    public DeleteDiaryPhotoCommandHandler(
        IApplicationDbContext context, ICurrentUserService currentUser, IDateTimeProvider clock, IFileStorage storage)
    {
        _context = context;
        _currentUser = currentUser;
        _clock = clock;
        _storage = storage;
    }

    public async Task Handle(DeleteDiaryPhotoCommand request, CancellationToken cancellationToken)
    {
        var day = await SiteDiaryRules.DraftAsync(
            _context, request.ProjectId, request.Date, _clock.Today, _currentUser.Role, cancellationToken);

        var photo = await _context.SiteDiaryPhotos
            .FirstOrDefaultAsync(p => p.Id == request.PhotoId && p.DayId == day.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(SiteDiaryPhoto), request.PhotoId);

        _context.SiteDiaryPhotos.Remove(photo);
        await SiteDiaryRules.SaveAsync(_context, cancellationToken);
        await _storage.DeleteAsync(photo.StorageKey, CancellationToken.None);
    }
}
