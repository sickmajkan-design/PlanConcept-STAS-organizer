using System.Text.Json;
using Construction.Application.Common;
using Construction.Application.Common.Interfaces;
using Construction.Application.Features.Activity;
using Construction.Domain.Entities;
using Construction.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Construction.Application.Features.SystemStatus;

/// <summary>
/// Tells the Super Admins about what somebody should not be doing, or what they would want to know was done: a run of
/// refused attempts, rights changed on an account, and a password set for somebody else. Meant to run every few minutes.
/// </summary>
public record SendSecurityAlertsCommand : IRequest<int>;

public class SendSecurityAlertsCommandHandler : IRequestHandler<SendSecurityAlertsCommand, int>
{
    private const int LinesLimit = 10;

    private static readonly (string Field, string Label)[] Rights =
    [
        (nameof(User.Role), "uloga"), (nameof(User.FinanceAccess), "pristup finansijama"), (nameof(User.BookAccess), "pristup Evidenciji"),
        (nameof(User.CanPlan), "pravo planiranja"), (nameof(User.CanViewCustomerTaxDetails), "poreski podaci kupaca"),
        (nameof(User.IsActive), "nalog aktivan"),
    ];

    private readonly IApplicationDbContext _context;
    private readonly ServerAlertSender _sender;
    private readonly IDateTimeProvider _clock;

    public SendSecurityAlertsCommandHandler(IApplicationDbContext context, ServerAlertSender sender, IDateTimeProvider clock)
    {
        _context = context;
        _sender = sender;
        _clock = clock;
    }

    public async Task<int> Handle(SendSecurityAlertsCommand request, CancellationToken cancellationToken) =>
        await RefusalsAsync(cancellationToken) + await RightsAsync(cancellationToken);

    private async Task<int> RefusalsAsync(CancellationToken cancellationToken)
    {
        // Longer than the burst window plus the time between two runs, so a burst is never split between them.
        var since = _clock.UtcNow.AddMinutes(-30);
        var fresh = await _context.DeniedRequests
            .Where(d => !d.Alerted && d.OccurredAt >= since)
            .ToListAsync(cancellationToken);

        var sent = 0;

        foreach (var person in fresh.GroupBy(d => d.UserId))
        {
            if (DeniedBursts.Latest(person.Select(d => new Refusal(d.OccurredAt, d.Method, d.Route, d.Reason))) is not { } burst)
            {
                continue;
            }

            // Told once; the same attempts are not counted towards the next notice.
            foreach (var attempt in person)
            {
                attempt.Alerted = true;
            }

            var who = await NameAsync(person.Key, cancellationToken);

            sent += await _sender.SendAsync(
                ServerAlertKeys.SecurityDenied,
                "Više odbijenih pokušaja",
                $"{who}: {burst.Count} odbijenih pokušaja od {Local(burst.From):dd.MM. HH:mm} do {Local(burst.To):HH:mm}. "
                    + "Ništa nije automatski isključeno. Pogledajte Super admin → Aktivnost.",
                cancellationToken,
                bypassCooldown: true);
        }

        return sent;
    }

    private async Task<int> RightsAsync(CancellationToken cancellationToken)
    {
        var now = _clock.UtcNow;
        var setting = await _sender.GetOrCreateAsync(ServerAlertKeys.SecurityRights, cancellationToken);
        var since = setting.LastSentAt ?? now.AddHours(-1);

        if (since < now.AddDays(-1))
        {
            since = now.AddDays(-1);
        }

        var entries = await _context.AuditEntries.AsNoTracking()
            .Where(a => a.EntityName == nameof(User) && a.OccurredAt > since && a.OccurredAt <= now)
            // Newest first, so a long list is cut at the old end. Not capped here: every sign-in updates the account too.
            .OrderByDescending(a => a.OccurredAt)
            .ToListAsync(cancellationToken);

        var lines = new List<string>();

        foreach (var entry in entries)
        {
            var what = Describe(entry);

            if (what.Count == 0)
            {
                continue;
            }

            lines.Add($"{Local(entry.OccurredAt):HH:mm} {entry.UserEmail ?? "neprijavljen"} → "
                + $"{await NameAsync(entry.EntityId, cancellationToken)}: {string.Join(", ", what)}");
        }

        if (lines.Count == 0)
        {
            await _context.SaveChangesAsync(cancellationToken);
            return 0;
        }

        var body = string.Join("; ", lines.Take(LinesLimit))
            + (lines.Count > LinesLimit ? $"; i još {lines.Count - LinesLimit}" : string.Empty)
            + ". Ako ovo niste očekivali, provjerite Trag izmjena.";

        return await _sender.SendAsync(
            ServerAlertKeys.SecurityRights, "Promjena prava ili lozinke na nalogu", body, cancellationToken, bypassCooldown: true);
    }

    /// <summary>What in this entry is worth a notice; empty for the everyday changes to an account.</summary>
    private static List<string> Describe(AuditEntry entry)
    {
        using var json = JsonDocument.Parse(entry.ChangesJson);
        var changes = json.RootElement;
        var found = new List<string>();

        string? Value(string field, string side) =>
            changes.TryGetProperty(field, out var change) && change.TryGetProperty(side, out var value) ? value.GetString() : null;

        if (entry.Action == AuditAction.Created)
        {
            if (Value(nameof(User.Role), "to") is nameof(UserRole.Admin) or nameof(UserRole.SuperAdmin))
            {
                found.Add($"nov nalog s ulogom {Value(nameof(User.Role), "to")}");
            }

            return found;
        }

        if (entry.Action == AuditAction.Deleted)
        {
            found.Add("nalog obrisan");
            return found;
        }

        if (entry.Action != AuditAction.Updated)
        {
            return found;
        }

        foreach (var (field, label) in Rights)
        {
            if (changes.TryGetProperty(field, out _))
            {
                found.Add($"{label}: {Value(field, "from")} → {Value(field, "to")}");
            }
        }

        // Their own password is their business; somebody else's is not.
        if (changes.TryGetProperty(nameof(User.PassChangedAt), out _) && entry.UserId is { } actor && actor != entry.EntityId)
        {
            found.Add("postavljena lozinka");
        }

        if (changes.TryGetProperty(nameof(User.MfaEnabledAt), out _) && Value(nameof(User.MfaEnabledAt), "to") is null)
        {
            found.Add("isključena potvrda u dva koraka");
        }

        return found;
    }

    private async Task<string> NameAsync(Guid userId, CancellationToken cancellationToken) =>
        await _context.Users.IgnoreQueryFilters().Where(u => u.Id == userId).Select(u => u.Email).FirstOrDefaultAsync(cancellationToken)
        ?? userId.ToString();

    private static DateTime Local(DateTime utc) => CompanyTime.InZone(utc, CompanyTime.ZoneId);
}
