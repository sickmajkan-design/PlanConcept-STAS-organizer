using Construction.Application.Features.Activity;

namespace Construction.UnitTests;

public class DeniedBurstsTests
{
    private static readonly DateTime Start = new(2026, 12, 4, 9, 0, 0, DateTimeKind.Utc);

    private static List<Refusal> Every(
        int seconds, int count, string method = "DELETE", string route = "vehicles", string? reason = null) =>
        Enumerable.Range(0, count).Select(i => new Refusal(Start.AddSeconds(i * seconds), method, route, reason)).ToList();

    [Fact]
    public void Ten_refusals_within_ten_minutes_are_a_burst()
    {
        var burst = DeniedBursts.Latest(Every(60, 10));

        Assert.Equal((10, Start, Start.AddMinutes(9)), burst);
    }

    [Fact]
    public void Nine_are_not_and_neither_are_ten_spread_too_far_apart()
    {
        Assert.Null(DeniedBursts.Latest(Every(1, 9)));
        Assert.Null(DeniedBursts.Latest(Every(70, 10)));
        Assert.Null(DeniedBursts.Latest([]));
    }

    [Fact]
    public void A_screen_asking_again_and_again_for_the_same_lists_is_not_probing()
    {
        var screen = Every(1, 100, "GET", "tool-expenses").Concat(Every(1, 100, "GET", "tool-rentals-out/summary"));

        Assert.Null(DeniedBursts.Latest(screen));
    }

    [Fact]
    public void Reading_a_particular_or_hidden_record_or_many_parts_of_the_system_is_probing()
    {
        Assert.NotNull(DeniedBursts.Latest(Every(1, 10, "GET", "users/{id:guid}")));
        Assert.NotNull(DeniedBursts.Latest(Every(1, 10, "GET", "employees", DeniedBursts.HiddenReason)));
        Assert.NotNull(DeniedBursts.Latest(
            Enumerable.Range(0, 10).Select(i => new Refusal(Start.AddSeconds(i), "GET", $"area-{i}", null))));
    }

    [Theory]
    [InlineData("users")]
    [InlineData("ledgers")]
    [InlineData("book/entries")]
    [InlineData("system/status")]
    [InlineData("activity")]
    [InlineData("privacy")]
    public void Reading_a_sensitive_area_over_and_over_is_probing(string route) =>
        Assert.NotNull(DeniedBursts.Latest(Every(1, 10, "GET", route)));

    [Fact]
    public void A_telling_refusal_stops_counting_once_it_is_older_than_the_window()
    {
        var old = Every(1, 1);
        var later = Every(1, 20, "GET", "tool-expenses").Select(r => r with { At = r.At.AddMinutes(11) });

        Assert.Null(DeniedBursts.Latest(old.Concat(later)));
    }

    [Fact]
    public void A_harmless_run_afterwards_does_not_hide_a_suspicious_one()
    {
        var later = Every(1, 50, "GET", "tool-expenses").Select(r => r with { At = r.At.AddHours(1) });

        Assert.Equal((10, Start, Start.AddSeconds(9)), DeniedBursts.Latest(Every(1, 10).Concat(later)));
    }
}
