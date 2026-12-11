using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;
using Serilog;

namespace Construction.UnitTests.Logging;

public class DeploymentLogFormatTests
{
    [Fact]
    public void A_line_break_sent_by_a_client_cannot_start_a_new_log_line()
    {
        var compose = File.ReadAllText(Path.Combine(RepositoryRoot(), "deploy", "docker-compose.prod.yml"));
        var formatters = Regex.Matches(compose, "Serilog__WriteTo__([0-9])__Args__formatter: \"([^\"]+)\"");
        Assert.Equal(2, formatters.Count);

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Serilog:Using:0"] = "Serilog.Sinks.Console",
                ["Serilog:WriteTo:0:Name"] = "Console",
                ["Serilog:WriteTo:0:Args:formatter"] = formatters[0].Groups[2].Value,
            })
            .Build();

        var original = Console.Out;
        var captured = new StringWriter();
        Console.SetOut(captured);
        try
        {
            using var logger = new LoggerConfiguration().ReadFrom.Configuration(configuration).CreateLogger();
            logger.Error("Client error: {Message}", "boom\r\n[10:00:00 INF] forged entry");
        }
        finally
        {
            Console.SetOut(original);
        }

        var line = Assert.Single(captured.ToString().Split('\n', StringSplitOptions.RemoveEmptyEntries));
        Assert.StartsWith("{", line);
    }

    private static string RepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !Directory.Exists(Path.Combine(directory.FullName, "deploy")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("Repository root not found.");
    }
}
