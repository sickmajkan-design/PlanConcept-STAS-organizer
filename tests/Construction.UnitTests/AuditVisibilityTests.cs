using Construction.Application.Features.Audit;
using Construction.Domain.Common;

namespace Construction.UnitTests;

public class AuditVisibilityTests
{
    // Decimals that are counts and sizes, not money.
    private static readonly string[] NotMoney =
        ["Quantity", "MinimumQuantity", "AreaSquareMeters", "Litres", "Hours", "HoursSecondMonth", "HoursWorked", "Latitude", "Longitude", "Days"];

    [Fact]
    public void Every_decimal_in_the_change_history_is_either_hidden_as_money_or_known_not_to_be()
    {
        var unplaced = typeof(IAuditable).Assembly.GetTypes()
            .Where(t => !t.IsAbstract && typeof(IAuditable).IsAssignableFrom(t))
            .SelectMany(t => t.GetProperties()
                .Where(p => p.CanWrite && (p.PropertyType == typeof(decimal) || p.PropertyType == typeof(decimal?)))
                .Select(p => (Entity: t.Name, p.Name)))
            .Where(p => !AuditVisibility.IsMoneyField(p.Name) && !NotMoney.Contains(p.Name))
            .Select(p => $"{p.Entity}.{p.Name}")
            .ToList();

        Assert.Empty(unplaced);
    }
}
