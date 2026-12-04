using Construction.Application.Features.Activity;

namespace Construction.UnitTests;

public class DeniedBurstsTests
{
    private static readonly DateTime Start = new(2026, 12, 4, 9, 0, 0, DateTimeKind.Utc);

    private static IEnumerable<DateTime> Every(int seconds, int count) =>
        Enumerable.Range(0, count).Select(i => Start.AddSeconds(i * seconds));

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
}
