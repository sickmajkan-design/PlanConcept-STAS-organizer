using Construction.Infrastructure.Monitoring;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace Construction.UnitTests;

public class BackupCatalogTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory().FullName;

    public void Dispose() => Directory.Delete(_dir, true);

    private Construction.Application.Features.SystemStatus.BackupItemDto Only()
    {
        var settings = new Dictionary<string, string?> { ["Backup:Directory"] = _dir };
        var config = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();

        return Assert.Single(new BackupCatalog(config).Read().Items);
    }

    [Fact]
    public void A_copy_pulled_to_a_laptop_counts_as_off_the_server_and_says_when()
    {
        var dump = Path.Combine(_dir, "construction-20261211T043646Z.dump");
        File.WriteAllText(dump, "x");
        Assert.False(Only().Offsite);

        var receipt = dump + ".laptop";
        File.WriteAllText(receipt, "where=laptop");
        File.SetLastWriteTimeUtc(receipt, new DateTime(2026, 12, 11, 16, 22, 0, DateTimeKind.Utc));

        var item = Only();

        Assert.True(item.Offsite);
        Assert.Equal("laptop", item.OffsiteKind);
        Assert.Equal(new DateTime(2026, 12, 11, 16, 22, 0, DateTimeKind.Utc), item.OffsiteAtUtc);
    }

    [Fact]
    public void The_storage_receipt_wins_over_a_laptop_one()
    {
        var dump = Path.Combine(_dir, "construction-20261211T043646Z.dump");
        File.WriteAllText(dump, "x");
        File.WriteAllText(dump + ".laptop", "");
        File.WriteAllText(dump + ".offsite", "");

        Assert.Equal("remote", Only().OffsiteKind);
    }
}
