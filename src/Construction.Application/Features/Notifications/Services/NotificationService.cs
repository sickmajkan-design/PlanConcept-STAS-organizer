using System.Text.Json;
using Construction.Application.Common.Interfaces;
using Construction.Application.Features.Outbox;
using Construction.Domain.Entities;
using Construction.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Construction.Application.Features.Notifications.Services;

public class NotificationService : INotificationService
{
    private readonly IApplicationDbContext _context;
    private readonly IOutbox _outbox;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(
        IApplicationDbContext context,
        IOutbox outbox,
        ILogger<NotificationService> logger)
    {
        _context = context;
        _outbox = outbox;
        _logger = logger;
    }

    public Task NotifyUserAsync(
        Guid userId,
        NotificationType type,
        string title,
        string body,
        IReadOnlyDictionary<string, string>? data = null,
        bool requiresAcknowledgment = false,
        CancellationToken cancellationToken = default)
        => NotifyUsersAsync(
            [userId], type, title, body, data, requiresAcknowledgment, cancellationToken);

    public async Task<int> NotifyUsersAsync(
        IReadOnlyCollection<Guid> userIds,
        NotificationType type,
        string title,
        string body,
        IReadOnlyDictionary<string, string>? data = null,
        bool requiresAcknowledgment = false,
        CancellationToken cancellationToken = default,
        Guid? broadcastId = null,
        bool isReminder = false)
    {
        if (userIds.Count == 0)
        {
            return 0;
        }

        // The columns are 256 and 4000 long. A reminder puts a prefix in front of a title that may already be at its
        // limit, and a row that does not fit is refused by the database, so nobody would be reminded at all.
        title = Shorten(title, 256);
        body = Shorten(body, 4000);

        var added = new List<object>();

        try
        {
            var payload = data ?? new Dictionary<string, string>();
            var dataJson = payload.Count > 0 ? JsonSerializer.Serialize(payload) : null;

            var recipients = userIds.Distinct().ToList();

            foreach (var userId in recipients)
            {
                var notification = new Notification
                {
                    UserId = userId,
                    Type = type,
                    Title = title,
                    Body = body,
                    DataJson = dataJson,
                    RequiresAcknowledgment = requiresAcknowledgment,
                    BroadcastId = broadcastId,
                    IsReminder = isReminder
                };

                _context.Notifications.Add(notification);
                added.Add(notification);
            }

            // The inbox row is written here and the push is queued; both
            // commit together below. Pushing inline used to put an FCM round
            // trip inside whatever operation raised the notification —
            // assigning an employee to a site waited on Google — and a
            // transient failure lost the push with no retry. The inbox row
            // stays inline because it is the record: both clients read it, and
            // a notification that exists only as a queued push has not
            // happened yet as far as anyone looking at their inbox is
            // concerned.
            var queuedBefore = _context.OutboxMessages.Local.ToHashSet();

            _outbox.Enqueue(new PushPayload(recipients, type, title, body, payload));

            added.AddRange(_context.OutboxMessages.Local.Where(message => !queuedBefore.Contains(message)));

            await _context.SaveChangesAsync(cancellationToken);

            return recipients.Count;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            // Notifications are best-effort. What this method added is let go: left tracked, the rows that just failed
            // would fail again in the caller's next save and take its own changes with them, which the caller
            // (told 0 notified, nothing else) could not see coming. The caller's own pending changes stay as they were.
            foreach (var entity in added)
            {
                _context.Detach(entity);
            }

            _logger.LogError(ex,
                "Failed to deliver {Type} notification '{Title}' to {Count} user(s)",
                type, title, userIds.Count);
            return 0;
        }
    }

    private static string Shorten(string text, int max) =>
        text.Length <= max ? text : text[..(max - 1)] + "…";
}
