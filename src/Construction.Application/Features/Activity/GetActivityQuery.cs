using System.Text.Json;
using Construction.Application.Common;
using Construction.Application.Common.Interfaces;
using Construction.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Construction.Application.Features.Activity;

/// <summary>Everything the "Activity" screen shows for a period, optionally narrowed to a role or one account.</summary>
public record GetActivityQuery : IRequest<ActivityDto>
{
    public DateTime From { get; init; }

    public DateTime To { get; init; }

    public UserRole? Role { get; init; }

    public Guid? UserId { get; init; }
}

public class GetActivityQueryValidator : AbstractValidator<GetActivityQuery>
{
    public GetActivityQueryValidator()
    {
        RuleFor(x => x.To).GreaterThan(x => x.From).WithMessage("The end must be after the start.");
        RuleFor(x => x).Must(x => x.To - x.From <= TimeSpan.FromDays(93))
            .WithMessage("The period can cover at most 93 days.")
            .OverridePropertyName(nameof(GetActivityQuery.To));
    }
}

public record ActivityPersonDto(
    Guid UserId, string Name, string Email, UserRole Role, DateTime? LastLoginAt, int Changes, int Denied);

/// <summary><see cref="Kind"/> is Login, Change, Viewed, Export or Denied.</summary>
public record ActivityEventDto(
    DateTime OccurredAt, Guid UserId, string Name, string Kind,
    string? Action = null, string? Entity = null, string? Subject = null, IReadOnlyList<string>? Fields = null,
    string? Method = null, string? Route = null, string? Client = null, string? Reason = null);

public record ActivityDeniedDto(
    Guid UserId, string Name, UserRole Role, string Method, string Route, int Count, DateTime LastAt, string? Reason);

public record ActivityAlertDto(Guid UserId, string Name, UserRole Role, int Count, DateTime From, DateTime To);

public record ActivityDto(
    int ActivePeople, int Changes, int Logins, int FailedLogins, int Denied,
    IReadOnlyList<ActivityPersonDto> People,
    IReadOnlyList<ActivityEventDto> Log,
    bool LogTruncated,
    IReadOnlyList<ActivityDeniedDto> DeniedRequests,
    IReadOnlyList<ActivityAlertDto> Alerts);

/// <summary>One refusal, as far as judging it goes.</summary>
public readonly record struct Refusal(DateTime At, string Method, string Route, string? Reason);

/// <summary>
/// When the refusals of one account are worth a warning: many, close together, and looking like somebody trying things
/// rather than a screen asking over and over for what the account may not read.
/// </summary>
public static class DeniedBursts
{
    public const int Threshold = 10;

    /// <summary>Above what one or two screens ask for at once.</summary>
    public const int ManyRoutes = 8;

    /// <summary>The reason recorded when a record was hidden behind "not found".</summary>
    public const string HiddenReason = "The record is outside what this account may see.";

    public static readonly TimeSpan Window = TimeSpan.FromMinutes(10);

    /// <summary>
    /// Areas no screen asks for without the right to them, so a single kind of read there is already probing.
    /// </summary>
    private static readonly HashSet<string> SensitiveAreas = ["activity", "book", "ledgers", "privacy", "system", "users"];

    /// <summary>
    /// The latest run of at least <see cref="Threshold"/> refusals within <see cref="Window"/> that looks like
    /// probing, or null. A later harmless run does not hide an earlier suspicious one.
    /// </summary>
    public static (int Count, DateTime From, DateTime To)? Latest(IEnumerable<Refusal> refusals)
    {
        var sorted = refusals.OrderBy(r => r.At).ToList();
        (int, DateTime, DateTime)? latest = null;

        // One pass with a sliding window: a flood of harmless refusals must not make the check slow.
        var routes = new Dictionary<string, int>();
        var telling = 0;
        var start = 0;

        for (var end = 0; end < sorted.Count; end++)
        {
            routes[sorted[end].Route] = routes.GetValueOrDefault(sorted[end].Route) + 1;
            if (IsTelling(sorted[end])) telling++;

            for (; sorted[end].At - sorted[start].At > Window; start++)
            {
                var old = sorted[start];
                if (IsTelling(old)) telling--;
                if (--routes[old.Route] == 0) routes.Remove(old.Route);
            }

            var count = end - start + 1;
            if (count >= Threshold && (telling > 0 || routes.Count >= ManyRoutes))
            {
                latest = (count, sorted[start].At, sorted[end].At);
            }
        }

        return latest;
    }

    /// <summary>A refusal that says by itself that this is more than a screen loading.</summary>
    // shortcut: other ids tried in the query string of one list address are not told apart from a screen, because only
    // the route pattern is kept; record the query string if that is ever seen.
    private static bool IsTelling(Refusal r) =>
        r.Method != "GET" || r.Reason == HiddenReason || r.Route.Contains('{') || SensitiveAreas.Contains(r.Route.Split('/')[0]);
}

public class GetActivityQueryHandler : IRequestHandler<GetActivityQuery, ActivityDto>
{
    public const int LogLimit = 200;

    private const int DeniedForAlerts = 5000;

    /// <summary>Rearranging the home screen is not work anyone needs to follow.</summary>
    private const string Noise = nameof(Domain.Entities.DashboardLayout);

    private readonly IApplicationDbContext _context;

    public GetActivityQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<ActivityDto> Handle(GetActivityQuery request, CancellationToken cancellationToken)
    {
        var from = AsUtc(request.From);
        var to = AsUtc(request.To);

        // Deleted accounts included: what they did is still what happened.
        var accounts = await _context.Users.IgnoreQueryFilters().AsNoTracking()
            .Where(u => request.Role == null || u.Role == request.Role)
            .Select(u => new
            {
                u.Id,
                u.Email,
                u.Role,
                u.LastLoginAt,
                FirstName = u.Employee != null ? u.Employee.FirstName : null,
                LastName = u.Employee != null ? u.Employee.LastName : null,
            })
            .ToDictionaryAsync(u => u.Id, cancellationToken);

        string NameOf(Guid id)
        {
            var user = accounts[id];
            var name = $"{user.FirstName} {user.LastName}".Trim();
            return name.Length > 0 ? name : user.Email;
        }

        // The people list follows the role only; choosing a person narrows everything else.
        var inRole = accounts.Keys.ToList();
        var chosen = request.UserId is { } one ? inRole.Where(id => id == one).ToList() : inRole;

        var audit = _context.AuditEntries.AsNoTracking()
            .Where(a => a.OccurredAt >= from && a.OccurredAt <= to && a.UserId != null && a.EntityName != Noise);
        var sessions = _context.UserSessions.AsNoTracking().Where(s => s.StartedAt >= from && s.StartedAt <= to);
        var denied = _context.DeniedRequests.AsNoTracking().Where(d => d.OccurredAt >= from && d.OccurredAt <= to);

        var changeCounts = await audit
            .Where(a => a.Action != AuditAction.Viewed && a.Action != AuditAction.Exported && inRole.Contains(a.UserId!.Value))
            .GroupBy(a => a.UserId!.Value)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count, cancellationToken);
        var loginCounts = await sessions
            .Where(s => inRole.Contains(s.UserId))
            .GroupBy(s => s.UserId)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count, cancellationToken);
        var deniedCounts = await denied
            .Where(d => inRole.Contains(d.UserId))
            .GroupBy(d => d.UserId)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count, cancellationToken);
        var viewers = await audit
            .Where(a => (a.Action == AuditAction.Viewed || a.Action == AuditAction.Exported) && inRole.Contains(a.UserId!.Value))
            .Select(a => a.UserId!.Value)
            .Distinct()
            .ToListAsync(cancellationToken);

        var people = changeCounts.Keys.Union(loginCounts.Keys).Union(deniedCounts.Keys).Union(viewers)
            .Select(id => new ActivityPersonDto(
                id, NameOf(id), accounts[id].Email, accounts[id].Role, accounts[id].LastLoginAt,
                changeCounts.GetValueOrDefault(id), deniedCounts.GetValueOrDefault(id)))
            .OrderByDescending(p => p.Denied)
            .ThenByDescending(p => p.Changes)
            .ThenBy(p => p.Name)
            .ToList();

        var failed = _context.FailedLogins.AsNoTracking().Where(f => f.OccurredAt >= from && f.OccurredAt <= to);
        if (request.Role != null || request.UserId != null)
        {
            failed = failed.Where(f => f.UserId != null && chosen.Contains(f.UserId.Value));
        }

        var entries = await audit
            .Where(a => chosen.Contains(a.UserId!.Value))
            .OrderByDescending(a => a.OccurredAt).ThenByDescending(a => a.Id)
            .Take(LogLimit + 1)
            .Select(a => new { a.OccurredAt, UserId = a.UserId!.Value, a.Action, a.EntityName, a.EntityId, a.ChangesJson })
            .ToListAsync(cancellationToken);
        var signIns = await sessions
            .Where(s => chosen.Contains(s.UserId))
            .OrderByDescending(s => s.StartedAt)
            .Take(LogLimit + 1)
            .Select(s => new { s.StartedAt, s.UserId, s.UserAgent })
            .ToListAsync(cancellationToken);
        var refusals = await denied
            .Where(d => chosen.Contains(d.UserId))
            .OrderByDescending(d => d.OccurredAt)
            .Take(LogLimit + 1)
            .ToListAsync(cancellationToken);

        var subjects = await SubjectsAsync(entries.Select(e => (e.EntityName, e.EntityId)).ToList(), cancellationToken);

        var log = entries
            .Select(e => new ActivityEventDto(
                e.OccurredAt, e.UserId, NameOf(e.UserId),
                e.Action switch { AuditAction.Viewed => "Viewed", AuditAction.Exported => "Export", _ => "Change" },
                e.Action.ToString(), e.EntityName,
                e.Action == AuditAction.Exported ? FileOf(e.ChangesJson) : subjects.GetValueOrDefault(e.EntityId),
                e.Action == AuditAction.Updated ? FieldsOf(e.ChangesJson) : null))
            .Concat(signIns.Select(s => new ActivityEventDto(
                s.StartedAt, s.UserId, NameOf(s.UserId), "Login",
                Client: Presence.PresenceClient.FromUserAgent(s.UserAgent))))
            .Concat(refusals.Select(d => new ActivityEventDto(
                d.OccurredAt, d.UserId, NameOf(d.UserId), "Denied", Method: d.Method, Route: d.Route, Reason: d.Reason)))
            .OrderByDescending(e => e.OccurredAt)
            .ToList();

        var grouped = await denied
            .Where(d => chosen.Contains(d.UserId))
            .GroupBy(d => new { d.UserId, d.Method, d.Route, d.Reason })
            .Select(g => new { g.Key.UserId, g.Key.Method, g.Key.Route, g.Key.Reason, Count = g.Count(), LastAt = g.Max(d => d.OccurredAt) })
            .OrderByDescending(g => g.LastAt)
            .Take(LogLimit)
            .ToListAsync(cancellationToken);

        var recent = await denied
            .Where(d => chosen.Contains(d.UserId))
            .OrderByDescending(d => d.OccurredAt)
            .Take(DeniedForAlerts)
            .Select(d => new { d.UserId, d.OccurredAt, d.Method, d.Route, d.Reason })
            .ToListAsync(cancellationToken);

        var alerts = recent
            .GroupBy(d => d.UserId)
            .Select(g => (g.Key, Burst: DeniedBursts.Latest(g.Select(d => new Refusal(d.OccurredAt, d.Method, d.Route, d.Reason)))))
            .Where(x => x.Burst != null)
            .Select(x => new ActivityAlertDto(
                x.Key, NameOf(x.Key), accounts[x.Key].Role, x.Burst!.Value.Count, x.Burst.Value.From, x.Burst.Value.To))
            .OrderByDescending(a => a.To)
            .ToList();

        return new ActivityDto(
            request.UserId is null ? people.Count : people.Count(p => p.UserId == request.UserId),
            chosen.Sum(id => changeCounts.GetValueOrDefault(id)),
            chosen.Sum(id => loginCounts.GetValueOrDefault(id)),
            await failed.CountAsync(cancellationToken),
            chosen.Sum(id => deniedCounts.GetValueOrDefault(id)),
            people,
            log.Take(LogLimit).ToList(),
            log.Count > LogLimit,
            grouped.Select(g => new ActivityDeniedDto(
                g.UserId, NameOf(g.UserId), accounts[g.UserId].Role, g.Method, g.Route, g.Count, g.LastAt, g.Reason)).ToList(),
            alerts);
    }

    /// <summary>A readable name for the records the journal points at, so nobody has to read an id.</summary>
    private async Task<Dictionary<Guid, string>> SubjectsAsync(
        List<(string Entity, Guid Id)> records, CancellationToken cancellationToken)
    {
        var names = new Dictionary<Guid, string>();
        List<Guid> Ids(string entity) => records.Where(r => r.Entity == entity).Select(r => r.Id).Distinct().ToList();
        void Add(IEnumerable<(Guid Id, string Name)> found)
        {
            foreach (var (id, name) in found) names[id] = name;
        }

        var ids = Ids("Employee");
        Add((await _context.Employees.IgnoreQueryFilters().Where(e => ids.Contains(e.Id))
            .Select(e => new { e.Id, Name = e.FirstName + " " + e.LastName }).ToListAsync(cancellationToken)).Select(x => (x.Id, x.Name)));
        var projectIds = Ids("Project");
        Add((await _context.Projects.IgnoreQueryFilters().Where(p => projectIds.Contains(p.Id))
            .Select(p => new { p.Id, p.Name }).ToListAsync(cancellationToken)).Select(x => (x.Id, x.Name)));
        var customerIds = Ids("Customer");
        Add((await _context.Customers.IgnoreQueryFilters().Where(c => customerIds.Contains(c.Id))
            .Select(c => new { c.Id, c.Name }).ToListAsync(cancellationToken)).Select(x => (x.Id, x.Name)));
        var userIds = Ids("User");
        Add((await _context.Users.IgnoreQueryFilters().Where(u => userIds.Contains(u.Id))
            .Select(u => new { u.Id, u.Email }).ToListAsync(cancellationToken)).Select(x => (x.Id, x.Email)));
        var fileIds = Ids("Attachment");
        Add((await _context.Attachments.IgnoreQueryFilters().Where(a => fileIds.Contains(a.Id))
            .Select(a => new { a.Id, a.FileName }).ToListAsync(cancellationToken)).Select(x => (x.Id, x.FileName)));

        var shiftIds = Ids("TimeEntry");
        Add((await _context.TimeEntries.IgnoreQueryFilters().Where(t => shiftIds.Contains(t.Id))
            .Select(t => new { t.Id, Name = t.Employee.FirstName + " " + t.Employee.LastName, t.StartedAt }).ToListAsync(cancellationToken))
            .Select(x => (x.Id, $"{x.Name}, {CompanyTime.InZone(x.StartedAt, CompanyTime.ZoneId):dd.MM.yyyy}")));
        var absenceIds = Ids("Absence");
        Add((await _context.Absences.IgnoreQueryFilters().Where(a => absenceIds.Contains(a.Id))
            .Select(a => new { a.Id, Name = a.Employee.FirstName + " " + a.Employee.LastName }).ToListAsync(cancellationToken))
            .Select(x => (x.Id, x.Name)));
        var postingIds = Ids("EmployeeProject");
        Add((await _context.EmployeeProjects.IgnoreQueryFilters().Where(p => postingIds.Contains(p.Id))
            .Select(p => new { p.Id, Name = p.Employee.FirstName + " " + p.Employee.LastName, Project = p.Project.Name }).ToListAsync(cancellationToken))
            .Select(x => (x.Id, $"{x.Name} → {x.Project}")));

        return names;
    }

    private static string? FileOf(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.TryGetProperty("File", out var file) ? file.GetProperty("to").GetString() : null;
    }

    /// <summary>The names of the changed fields; the values stay in the audit trail.</summary>
    private static List<string> FieldsOf(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.EnumerateObject().Select(p => p.Name).Take(8).ToList();
    }

    private static DateTime AsUtc(DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
    };
}
