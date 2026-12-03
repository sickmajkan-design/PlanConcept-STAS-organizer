using Construction.Application.Common;
using Construction.Application.Common.Interfaces;
using Construction.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Construction.Application.Features.TimeEntries.Commands.AutoCloseStaleShifts;

/// <summary>
/// Closes shifts nobody clocked out of: started before today and open for
/// longer than a shift can be.
/// </summary>
/// <remarks>
/// Before this existed, a forgotten clock-out left an employee stuck: the
/// open shift blocked a new clock-in, and past
/// <see cref="TimeEntries.TimeEntryRules.MaxShiftDuration"/> the same shift
/// refused to be clocked out of either — only a supervisor editing the row by
/// hand could unblock them. This sweep closes it first, so that situation no
/// longer happens; the employee still has to acknowledge it happened before
/// they can clock in again, via the notification this raises.
/// </remarks>
public record AutoCloseStaleShiftsCommand : IRequest<int>;

public class AutoCloseStaleShiftsCommandHandler
    : IRequestHandler<AutoCloseStaleShiftsCommand, int>
{
    private readonly IApplicationDbContext _context;
    private readonly INotificationService _notifications;
    private readonly IDateTimeProvider _dateTimeProvider;

    public AutoCloseStaleShiftsCommandHandler(
        IApplicationDbContext context,
        INotificationService notifications,
        IDateTimeProvider dateTimeProvider)
    {
        _context = context;
        _notifications = notifications;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<int> Handle(
        AutoCloseStaleShiftsCommand request,
        CancellationToken cancellationToken)
    {
        var today = _dateTimeProvider.Today;

        // The instant the company's day began at (its own midnight, as UTC): a shift that began before it is a
        // day old. UTC kind, since PostgreSQL's timestamptz columns refuse a DateTime of Unspecified kind.
        var startOfToday = CompanyTime.StartOfDayUtc(today);

        // Tracked, not AsNoTracking: each row needs its own computed EndedAt,
        // and the count of these on any given day is small — someone who
        // forgot to clock out, not a bulk export.
        // A night shift crosses midnight while it is being worked, so the date alone is not enough.
        var tooLongAgo = _dateTimeProvider.UtcNow - TimeEntryRules.MaxShiftDuration;

        var stale = await _context.TimeEntries
            .Where(t => t.EndedAt == null)
            .Where(t => t.StartedAt < startOfToday && t.StartedAt < tooLongAgo)
            .ToListAsync(cancellationToken);

        if (stale.Count == 0)
        {
            return 0;
        }

        foreach (var entry in stale)
        {
            // A standard day from when it began, past midnight too: the hours belong to the start day either way.
            entry.EndedAt = entry.StartedAt.Add(TimeEntryRules.StandardShiftDuration);
            entry.Status = TimeEntryStatus.Submitted;
            entry.AutoClosed = true;
        }

        await _context.SaveChangesAsync(cancellationToken);

        foreach (var entry in stale)
        {
            // No account linked is ordinary, not an error — the same
            // reasoning as WorkItemNotifier.NotifyAssignedAsync.
            var userId = await _context.Users
                .Where(u => u.EmployeeId == entry.EmployeeId && u.IsActive)
                .Select(u => (Guid?)u.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (userId is null)
            {
                continue;
            }

            await _notifications.NotifyUserAsync(
                userId.Value,
                NotificationType.ShiftAutoClosed,
                "Shift closed automatically",
                $"You did not clock out on {CompanyTime.LocalDate(entry.StartedAt):dd.MM.yyyy}, so the shift was " +
                "closed automatically and is waiting for review.",
                new Dictionary<string, string>
                {
                    ["timeEntryId"] = entry.Id.ToString(),
                    ["shiftDate"] = CompanyTime.LocalDate(entry.StartedAt).ToString("yyyy-MM-dd")
                },
                requiresAcknowledgment: true,
                cancellationToken: cancellationToken);
        }

        return stale.Count;
    }
}
