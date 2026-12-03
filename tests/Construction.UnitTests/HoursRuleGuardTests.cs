using System.Text.RegularExpressions;

namespace Construction.UnitTests;

/// <summary>docs/PRAVILA_SATI.md, rule 1: minutes are floored per shift, never rounded by a cast that reaches SQL.</summary>
public class HoursRuleGuardTests
{
    // "(int)((end - start).TotalMinutes - break)" becomes a PostgreSQL cast, which rounds.
    private static readonly Regex RoundingCast = new(
        @"\(int\)\s*(g\.Sum\(|\(\([^;{}]{0,120}?EndedAt[^;{}]{0,120}?\.TotalMinutes\s*-\s*t\.BreakMinutes)",
        RegexOptions.Compiled);

    [Fact]
    public void No_query_turns_worked_minutes_into_an_int_by_rounding()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root is not null && !Directory.Exists(Path.Combine(root.FullName, "src", "Construction.Application")))
        {
            root = root.Parent;
        }

        Assert.NotNull(root);

        var offenders = Directory
            .EnumerateFiles(Path.Combine(root.FullName, "src", "Construction.Application"), "*.cs", SearchOption.AllDirectories)
            .Where(file => File.ReadAllText(file) is var text && text.Contains("BreakMinutes") && RoundingCast.IsMatch(text))
            .Select(Path.GetFileName)
            .ToList();

        Assert.True(offenders.Count == 0, "Use (int)Math.Floor(...) - BreakMinutes: " + string.Join(", ", offenders));
    }

    [Fact]
    public void The_guard_recognises_the_mistake_it_exists_for()
    {
        Assert.Matches(RoundingCast, "Minutes = (int)((t.EndedAt!.Value - t.StartedAt).TotalMinutes - t.BreakMinutes),");
        Assert.DoesNotMatch(RoundingCast, "Minutes = (int)Math.Floor((t.EndedAt!.Value - t.StartedAt).TotalMinutes) - t.BreakMinutes,");
    }
}
