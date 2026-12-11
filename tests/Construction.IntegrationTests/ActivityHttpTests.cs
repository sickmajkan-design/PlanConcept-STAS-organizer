using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Construction.API.Middleware;
using Construction.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Construction.IntegrationTests;

/// <summary>Refused requests are recorded, whoever refused them, and only a SuperAdmin reads the activity.</summary>
[Collection(ApiCollection.Name)]
public class ActivityHttpTests
{
    private readonly ApiFixture _api;

    public ActivityHttpTests(ApiFixture api) => _api = api;

    private static string Period() =>
        $"from={Uri.EscapeDataString(DateTime.UtcNow.AddHours(-1).ToString("O"))}&to={Uri.EscapeDataString(DateTime.UtcNow.AddHours(1).ToString("O"))}";

    private Task<int> RefusalsAsync(Guid userId, string route) =>
        _api.InScope(db => db.DeniedRequests.CountAsync(d => d.UserId == userId && d.Route == route));

    private Task<string?> LastReasonAsync(Guid userId, string route) =>
        _api.InScope(db => db.DeniedRequests.Where(d => d.UserId == userId && d.Route == route)
            .OrderByDescending(d => d.Id).Select(d => d.Reason).FirstAsync());

    [Fact]
    public async Task Only_a_super_admin_reads_it_and_everyone_elses_attempt_is_on_record()
    {
        var foreman = _api.UserIds[UserRole.Foreman];
        var before = await RefusalsAsync(foreman, "activity");

        foreach (var role in new[] { UserRole.Admin, UserRole.Foreman, UserRole.Worker })
        {
            Assert.Equal(HttpStatusCode.Forbidden, (await _api.ClientAs(role).GetAsync($"/api/v1/activity?{Period()}")).StatusCode);
        }

        Assert.Equal(before + 1, await RefusalsAsync(foreman, "activity"));

        var response = await _api.ClientAs(UserRole.SuperAdmin).GetAsync($"/api/v1/activity?{Period()}&userId={foreman}");
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        var refused = body.GetProperty("deniedRequests").EnumerateArray().Single(d => d.GetProperty("route").GetString() == "activity");
        Assert.Equal("GET", refused.GetProperty("method").GetString());
        Assert.Equal(DeniedRequestMiddleware.RoleReason, refused.GetProperty("reason").GetString());
        Assert.All(body.GetProperty("log").EnumerateArray(), e => Assert.Equal(foreman, e.GetProperty("userId").GetGuid()));
    }

    [Fact]
    public async Task A_refusal_made_inside_a_handler_is_recorded_too()
    {
        // The book is open to the Admin role by policy and closed to this account by its own grant.
        var admin = _api.UserIds[UserRole.Admin];
        var before = await RefusalsAsync(admin, "book/entries");

        Assert.Equal(HttpStatusCode.Forbidden, (await _api.ClientAs(UserRole.Admin).GetAsync("/api/v1/book/entries")).StatusCode);

        Assert.Equal(before + 1, await RefusalsAsync(admin, "book/entries"));
        Assert.Equal("You may not open the book of money.", await LastReasonAsync(admin, "book/entries"));
    }

    [Fact]
    public async Task A_record_hidden_behind_not_found_is_still_recorded()
    {
        var foreman = _api.UserIds[UserRole.Foreman];
        var before = await RefusalsAsync(foreman, "projects/{id:guid}");

        Assert.Equal(HttpStatusCode.NotFound, (await _api.ClientAs(UserRole.Foreman).GetAsync($"/api/v1/projects/{Guid.NewGuid()}")).StatusCode);

        Assert.Equal(before + 1, await RefusalsAsync(foreman, "projects/{id:guid}"));
        Assert.Equal(DeniedRequestMiddleware.HiddenReason, await LastReasonAsync(foreman, "projects/{id:guid}"));
    }

    [Fact]
    public async Task Taking_a_spreadsheet_out_is_recorded()
    {
        var owner = _api.UserIds[UserRole.SuperAdmin];
        Task<int> ExportsAsync() => _api.InScope(db => db.AuditEntries.CountAsync(a => a.UserId == owner && a.Action == AuditAction.Exported));
        var before = await ExportsAsync();

        var response = await _api.ClientAs(UserRole.SuperAdmin).GetAsync("/api/v1/exports/employees");
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());

        Assert.Equal(before + 1, await ExportsAsync());
    }

    [Fact]
    public async Task A_request_that_is_allowed_or_not_signed_in_is_not_recorded()
    {
        var total = await _api.InScope(db => db.DeniedRequests.CountAsync());

        Assert.Equal(HttpStatusCode.Unauthorized, (await _api.AnonymousClient().GetAsync($"/api/v1/activity?{Period()}")).StatusCode);
        Assert.True((await _api.ClientAs(UserRole.SuperAdmin).GetAsync($"/api/v1/activity?{Period()}")).IsSuccessStatusCode);

        Assert.Equal(total, await _api.InScope(db => db.DeniedRequests.CountAsync()));
    }
}
