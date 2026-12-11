using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Construction.Domain.Enums;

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
}
