using System.Text.Json;
using Construction.Application.Common.Interfaces;
using Construction.Domain.Entities;
using Construction.Domain.Enums;

namespace Construction.Application.Features.Audit;

/// <summary>
/// A line written into the audit trail by hand, for what the interceptor cannot see: something taken out of the system,
/// or rows removed by a statement that bypasses the change tracker.
/// </summary>
public static class AuditNote
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    /// <summary>Adds the entry to the context; the caller saves. On a deletion the values are what was lost.</summary>
    public static void Add(
        IApplicationDbContext context, ICurrentUserService currentUser, IDateTimeProvider clock,
        AuditAction action, string entityName, Guid entityId, params (string Name, string? Value)[] values)
    {
        var changes = values
            .Where(v => v.Value is not null)
            .ToDictionary(
                v => v.Name,
                v => action == AuditAction.Deleted ? new { From = v.Value, To = (string?)null } : new { From = (string?)null, To = v.Value });

        context.AuditEntries.Add(new AuditEntry
        {
            OccurredAt = clock.UtcNow,
            Action = action,
            EntityName = entityName,
            EntityId = entityId,
            UserId = currentUser.UserId,
            UserEmail = currentUser.Email,
            UserRole = currentUser.Role,
            IpAddress = currentUser.IpAddress,
            ChangesJson = JsonSerializer.Serialize(changes, Json),
        });
    }
}
