using Construction.Application.Features.TimeQuality;

namespace Construction.UnitTests;

public class TimeQualityRulesTests
{
    private static readonly DateTime Start = new(2026, 12, 7, 6, 0, 0, DateTimeKind.Utc);

    private static ShiftFacts Shift(TimeSpan? length, bool auto = false, double? lat = null, double? lon = null,
        double? siteLat = null, double? siteLon = null, int brk = 0, TimeOnly? siteStart = null, DateTime? start = null) =>
        new(start ?? Start, length is { } l ? (start ?? Start) + l : null, brk, auto, false, lat, lon, siteLat, siteLon, siteStart);

    private static TimeQualityCounts Run(params ShiftFacts[] shifts)
    {
        var c = new TimeQualityCounts();
        foreach (var s in shifts) TimeQualityRules.Add(c, s);
        return c;
    }

    [Fact]
    public void Seconds_decide_short_and_long()
    {
        Assert.Equal(1, Run(Shift(TimeSpan.FromSeconds(299))).Short);
        Assert.Equal(0, Run(Shift(TimeSpan.FromMinutes(5))).Short);
        Assert.Equal(0, Run(Shift(TimeSpan.FromHours(12))).Long);
        Assert.Equal(1, Run(Shift(TimeSpan.FromHours(12) + TimeSpan.FromSeconds(1))).Long);
    }

    [Fact]
    public void Break_is_taken_off_before_comparing()
        => Assert.Equal(0, Run(Shift(TimeSpan.FromHours(12) + TimeSpan.FromMinutes(30), brk: 30)).Long);

    [Fact]
    public void Night_shift_is_one_shift_counted_once()
    {
        var c = Run(Shift(TimeSpan.FromHours(9), start: new DateTime(2026, 12, 7, 21, 0, 0, DateTimeKind.Utc)));
        Assert.Equal(1, c.Finished);
        Assert.Equal(0, c.Long);
    }

    [Fact]
    public void Running_shift_has_no_duration_and_is_not_finished()
    {
        var c = Run(Shift(null));
        Assert.Equal(1, c.Running);
        Assert.Equal(0, c.Finished);
        Assert.Equal(0, c.EndWithoutLocation);
    }

    [Fact]
    public void Auto_closed_is_counted_apart_and_not_as_missing_location()
    {
        var c = Run(Shift(TimeSpan.FromHours(8), auto: true));
        Assert.Equal(1, c.AutoClosed);
        Assert.Equal(0, c.EndWithoutLocation);
        Assert.Equal(0, c.Long);
    }

    [Fact]
    public void End_is_judged_against_the_site_only_when_both_have_a_position()
    {
        var inside = Run(Shift(TimeSpan.FromHours(8), lat: 44.0, lon: 20.0, siteLat: 44.0, siteLon: 20.0005));
        Assert.Equal(1, inside.EndInside);
        var outside = Run(Shift(TimeSpan.FromHours(8), lat: 44.0, lon: 20.0, siteLat: 44.0, siteLon: 20.01));
        Assert.Equal(1, outside.EndOutside);
        var noSite = Run(Shift(TimeSpan.FromHours(8), lat: 44.0, lon: 20.0));
        Assert.Equal(1, noSite.EndWithLocation);
        Assert.Equal(0, noSite.EndInside + noSite.EndOutside);
    }

    [Fact]
    public void Late_needs_a_site_start_time()
    {
        Assert.Equal(0, Run(Shift(TimeSpan.FromHours(8))).LateJudged);
        // The site start is set relative to the company's own clock, so the test does not assume the machine's zone.
        var local = Construction.Application.Common.CompanyTime.LocalTimeOfDay(Start);
        var c = Run(Shift(TimeSpan.FromHours(8), siteStart: local.AddMinutes(-30)));
        Assert.Equal(1, c.LateJudged);
        Assert.Equal(1, c.Late);
        Assert.Equal(0, Run(Shift(TimeSpan.FromHours(8), siteStart: local.AddMinutes(-10))).Late);
    }

    [Fact]
    public void Flags_follow_the_same_rules_as_the_counters()
    {
        Assert.Equal(["running"], TimeQualityRules.Flags(Shift(null)));
        Assert.Equal(["autoClosed"], TimeQualityRules.Flags(Shift(TimeSpan.FromHours(8), auto: true)));
        Assert.Equal(["short", "noLocation"], TimeQualityRules.Flags(Shift(TimeSpan.FromSeconds(299))));
        Assert.Equal(["long", "noLocation"], TimeQualityRules.Flags(Shift(TimeSpan.FromHours(13))));
        Assert.Equal(["outside"], TimeQualityRules.Flags(Shift(TimeSpan.FromHours(8), lat: 44.0, lon: 20.0, siteLat: 44.0, siteLon: 20.01)));
        Assert.Empty(TimeQualityRules.Flags(Shift(TimeSpan.FromHours(8), lat: 44.0, lon: 20.0, siteLat: 44.0, siteLon: 20.0005)));
    }
}
