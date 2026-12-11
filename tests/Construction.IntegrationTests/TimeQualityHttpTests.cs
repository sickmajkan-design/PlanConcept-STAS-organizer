using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Construction.Domain.Entities;
using Construction.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Construction.IntegrationTests;

/// <summary>The clocking-quality statistics: closed to workers, open to the office and to foremen (narrowed to their sites).</summary>
[Collection(ApiCollection.Name)]
public class TimeQualityHttpTests
{
    private readonly ApiFixture _api;

    public TimeQualityHttpTests(ApiFixture api) => _api = api;

    [Fact]
    public async Task Workers_are_refused_and_the_office_and_foremen_get_the_figures()
    {
        Assert.Equal(HttpStatusCode.Forbidden, (await _api.ClientAs(UserRole.Worker).GetAsync("/api/v1/timeentries/quality")).StatusCode);

        foreach (var role in new[] { UserRole.Admin, UserRole.Foreman })
        {
            var response = await _api.ClientAs(role).GetAsync("/api/v1/timeentries/quality");
            Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
            var body = await response.Content.ReadFromJsonAsync<JsonElement>();
            Assert.True(body.GetProperty("totals").GetProperty("finished").GetInt32() >= 0);
            Assert.Equal(JsonValueKind.Array, body.GetProperty("workers").ValueKind);
        }
    }

    [Fact]
    public async Task One_workers_detail_lists_their_shifts_with_flags_and_hides_them_from_a_foreman_on_other_sites()
    {
        var employeeId = await _api.InScope(async db =>
        {
            var id = await db.Users.Where(u => u.Id == _api.UserIds[UserRole.Worker]).Select(u => u.EmployeeId!.Value).SingleAsync();
            var start = DateTime.UtcNow.AddHours(-30);
            db.TimeEntries.Add(new TimeEntry
            {
                EmployeeId = id, StartedAt = start, EndedAt = start.AddHours(8), AutoClosed = true,
                Status = TimeEntryStatus.Submitted, WorkType = WorkType.Regular,
            });
            await db.SaveChangesAsync();
            return id;
        });

        var response = await _api.ClientAs(UserRole.Admin).GetAsync($"/api/v1/timeentries/quality/{employeeId}");
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(1, body.GetProperty("counts").GetProperty("autoClosed").GetInt32());
        Assert.Contains(body.GetProperty("shifts").EnumerateArray().Single().GetProperty("flags").EnumerateArray(), f => f.GetString() == "autoClosed");

        // The shift has no site, so a foreman does not see this worker at all.
        Assert.Equal(HttpStatusCode.NotFound, (await _api.ClientAs(UserRole.Foreman).GetAsync($"/api/v1/timeentries/quality/{employeeId}")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await _api.ClientAs(UserRole.Worker).GetAsync($"/api/v1/timeentries/quality/{employeeId}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _api.ClientAs(UserRole.Admin).GetAsync($"/api/v1/timeentries/quality/{Guid.NewGuid()}")).StatusCode);
    }
}
