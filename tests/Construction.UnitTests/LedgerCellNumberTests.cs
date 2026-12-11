using System.Globalization;
using Construction.Application.Features.Ledgers.Models;

namespace Construction.UnitTests;

public class LedgerCellNumberTests
{
    [Theory]
    [InlineData("1.250,50", "1250.50")]
    [InlineData("1,250.50", "1250.50")]
    [InlineData("10.000", "10000")]
    [InlineData("1.250.000", "1250000")]
    [InlineData("12,5", "12.5")]
    [InlineData("12.5", "12.5")]
    [InlineData("0.125", "0.125")]
    [InlineData("-3", "-3")]
    [InlineData("bolovanje", "0")]
    [InlineData("", "0")]
    public void A_typed_cell_counts_as_what_it_says(string typed, string expected) =>
        Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), LedgerCellMath.ParseNumeric(typed));
}
