using Construction.Application.Common.Interfaces;
using Construction.Application.Features.Planning;
using Construction.UnitTests.Fakes;
using Xunit;

namespace Construction.UnitTests;

public class PublishHorizonTests
{
    [Theory]
    [InlineData(0, true)]
    [InlineData(90, true)]
    [InlineData(91, false)]
    [InlineData(-1, false)]
    public void A_day_can_be_published_from_today_to_90_days_ahead(int ahead, bool allowed)
    {
        IDateTimeProvider clock = new FixedDateTimeProvider(new DateTime(2026, 12, 11, 12, 0, 0, DateTimeKind.Utc));
        var command = new PublishScheduleDayCommand { Date = clock.Today.AddDays(ahead) };

        Assert.Equal(allowed, new PublishScheduleDayCommandValidator(clock).Validate(command).IsValid);
    }
}
