using Construction.Application.Common;
using Construction.Application.Common.Exceptions;
using Construction.Application.Common.Interfaces;
using Construction.Application.Features.Absences.Models;
using Construction.Domain.Entities;
using Construction.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Construction.Application.Features.Absences.Commands.RequestAbsence;

/// <summary>Books time off, or records it after the fact.</summary>
public record RequestAbsenceCommand : IRequest<AbsenceDto>
{
    /// <summary>Omitted means the caller's own employee record.</summary>
    public Guid? EmployeeId { get; init; }

    public AbsenceType Type { get; init; } = AbsenceType.AnnualLeave;

    public DateOnly StartDate { get; init; }

    public DateOnly EndDate { get; init; }

    public string? Reason { get; init; }

    /// <summary>
    /// Records it as already granted rather than as a request. Only a
    /// supervisor may, and it is refused for anyone else — the office typing
    /// in a phoned-in sick day should not have to approve it afterwards.
    /// </summary>
    public bool Approve { get; init; }

    /// <summary>
    /// With <see cref="Approve"/>: take the person off their accommodation for the leave. Left out, annual leave
    /// does it and every other kind does not.
    /// </summary>
    public bool? ReleaseAccommodation { get; init; }

    /// <summary>With <see cref="Approve"/>: book them back into the same place the day after. Left out, it does not.</summary>
    public bool? ReturnToAccommodation { get; init; }
}

public class RequestAbsenceCommandValidator : AbstractValidator<RequestAbsenceCommand>
{
    public RequestAbsenceCommandValidator(IDateTimeProvider dateTimeProvider)
    {
        var today = dateTimeProvider.Today;

        RuleFor(x => x.Type).IsInEnum();

        RuleFor(x => x.StartDate)
            .NotEqual(default(DateOnly)).WithMessage("A start date is required.")
            .GreaterThanOrEqualTo(today.AddDays(-AbsenceRules.MaxBackdatingDays))
            .WithMessage(
                $"An absence cannot be recorded more than {AbsenceRules.MaxBackdatingDays} days back.")
            .LessThanOrEqualTo(today.AddDays(AbsenceRules.MaxLeadDays))
            .WithMessage("That start date is further ahead than leave can be booked.");

        RuleFor(x => x.EndDate)
            .NotEqual(default(DateOnly)).WithMessage("An end date is required.")
            .GreaterThanOrEqualTo(x => x.StartDate)
            .WithMessage("The absence cannot end before it starts.");

        RuleFor(x => x)
            .Must(x => x.EndDate.DayNumber - x.StartDate.DayNumber + 1 <= AbsenceRules.MaxDays)
            .WithMessage(
                $"An absence longer than {AbsenceRules.MaxDays} days is a change of employment, not leave.")
            .OverridePropertyName(nameof(RequestAbsenceCommand.EndDate))
            .When(x => x.EndDate >= x.StartDate);

        RuleFor(x => x.Reason).MaximumLength(1000);
    }
}

public class RequestAbsenceCommandHandler : IRequestHandler<RequestAbsenceCommand, AbsenceDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly INotificationService _notifications;

    public RequestAbsenceCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService,
        IDateTimeProvider dateTimeProvider,
        INotificationService notifications)
    {
        _context = context;
        _currentUserService = currentUserService;
        _dateTimeProvider = dateTimeProvider;
        _notifications = notifications;
    }

    public async Task<AbsenceDto> Handle(
        RequestAbsenceCommand request,
        CancellationToken cancellationToken)
    {
        var employeeId = request.EmployeeId ?? _currentUserService.EmployeeId
            ?? throw new ForbiddenAccessException(
                "This account is not linked to an employee, so it can only book leave for someone else.");

        var forSomebodyElse = employeeId != _currentUserService.EmployeeId;

        if (forSomebodyElse
            && !AbsenceRules.CanRequestForOthers(_currentUserService.Role))
        {
            throw new ForbiddenAccessException("You may only book your own leave.");
        }

        if (request.Approve && !AbsenceRules.CanReview(_currentUserService.Role))
        {
            throw new ForbiddenAccessException("You may not grant leave.");
        }

        // A foreman or project manager records leave for the people on their own sites; anybody else is "not found".
        var today = _dateTimeProvider.Today;
        var own = await SiteScope.OwnProjectIdsAsync(_context, _currentUserService, today, cancellationToken);

        var employeeExists = await _context.Employees
            .AnyAsync(e => e.Id == employeeId
                && (own == null || !forSomebodyElse
                    || e.ProjectAssignments.Any(pa => own.Contains(pa.ProjectId) && (pa.EndDate == null || pa.EndDate > today))),
                cancellationToken);

        if (!employeeExists)
        {
            if (await _context.Employees.AnyAsync(e => e.Id == employeeId, cancellationToken))
            {
                throw new HiddenRecordException(nameof(Employee), employeeId);
            }

            throw new NotFoundException(nameof(Employee), employeeId);
        }

        var status = request.Approve ? AbsenceStatus.Approved : AbsenceStatus.Requested;

        // Annual leave, sick leave and the rest exclude each other: a day is one thing. Granted leave blocks a new
        // entry at once (to change a booking, edit it). Two unanswered requests may overlap, since a request is a
        // question and somebody may have asked twice; the second one then cannot be granted.
        await EnsureNoOverlapAsync(
            _context, employeeId, request.StartDate, request.EndDate, null, includeWaiting: false, cancellationToken);

        var now = _dateTimeProvider.UtcNow;

        var absence = new Absence
        {
            EmployeeId = employeeId,
            Type = request.Type,
            Status = status,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Reason = request.Reason?.Trim(),
            RequestedByUserId = _currentUserService.UserId,
            ReviewedByUserId = status == AbsenceStatus.Approved
                ? _currentUserService.UserId
                : null,
            ReviewedAt = status == AbsenceStatus.Approved ? now : null
        };

        _context.Absences.Add(absence);

        if (status == AbsenceStatus.Approved
            && (request.ReleaseAccommodation ?? AbsenceHousing.ReleasesByDefault(request.Type)))
        {
            await AbsenceHousing.ReleaseAsync(
                _context,
                employeeId,
                request.StartDate,
                request.EndDate,
                request.ReturnToAccommodation ?? false,
                cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);

        // Recorded as already-granted (a phoned-in sick day, say) needs no
        // review, so nobody needs telling — only an actual request waits on
        // someone.
        if (status == AbsenceStatus.Requested)
        {
            await NotifyReviewersAsync(employeeId, absence, cancellationToken);
        }

        return await _context.Absences
            .AsNoTracking()
            .Where(a => a.Id == absence.Id)
            .Select(AbsenceMapping.Projection)
            .FirstAsync(cancellationToken);
    }

    /// <summary>
    /// Refuses granted leave that collides with granted leave.
    /// </summary>
    /// <remarks>
    /// The database refuses this too, with a partial exclusion constraint.
    /// This exists so the answer is a sentence; that exists so two approvals
    /// racing each other cannot both land.
    /// </remarks>
    internal static Task EnsureNoApprovedOverlapAsync(
        IApplicationDbContext context,
        Guid employeeId,
        DateOnly startDate,
        DateOnly endDate,
        Guid? excludeId,
        CancellationToken cancellationToken) =>
        EnsureNoOverlapAsync(context, employeeId, startDate, endDate, excludeId, includeWaiting: false, cancellationToken);

    internal static async Task EnsureNoOverlapAsync(
        IApplicationDbContext context,
        Guid employeeId,
        DateOnly startDate,
        DateOnly endDate,
        Guid? excludeId,
        bool includeWaiting,
        CancellationToken cancellationToken)
    {
        var clashes = await context.Absences
            .AsNoTracking()
            .Where(a => a.EmployeeId == employeeId
                && (a.Status == AbsenceStatus.Approved || (includeWaiting && a.Status == AbsenceStatus.Requested))
                && (excludeId == null || a.Id != excludeId)
                && a.StartDate <= endDate
                && a.EndDate >= startDate)
            .AnyAsync(cancellationToken);

        if (clashes)
        {
            throw new ConflictException(
                "This employee already has approved time off over those dates. Change that one instead of adding another.");
        }
    }

    /// <summary>
    /// Tells everyone who could review this — same audience as
    /// <c>ProposeAbsenceEditCommand</c>'s employee-proposed case, since
    /// leave has no site to scope "the right supervisor" against any more
    /// tightly than that.
    /// </summary>
    private async Task NotifyReviewersAsync(
        Guid employeeId,
        Absence absence,
        CancellationToken cancellationToken)
    {
        var employeeName = await _context.Employees
            .Where(e => e.Id == employeeId)
            .Select(e => e.FirstName + " " + e.LastName)
            .FirstOrDefaultAsync(cancellationToken);

        if (employeeName is null)
        {
            return;
        }

        var recipientIds = await _context.Users
            .Where(u => u.IsActive &&
                        u.Id != _currentUserService.UserId &&
                        (u.Role == UserRole.SuperAdmin || u.Role == UserRole.Admin))
            .Select(u => u.Id)
            .ToListAsync(cancellationToken);

        await _notifications.NotifyUsersAsync(
            recipientIds,
            NotificationType.AbsenceRequested,
            "Time off requested",
            $"{employeeName} asked for time off.",
            new Dictionary<string, string>
            {
                ["employeeId"] = employeeId.ToString(),
                ["absenceId"] = absence.Id.ToString(),
                ["employeeName"] = employeeName,
                ["startDate"] = absence.StartDate.ToString("yyyy-MM-dd"),
                ["endDate"] = absence.EndDate.ToString("yyyy-MM-dd")
            },
            cancellationToken: cancellationToken);
    }
}
