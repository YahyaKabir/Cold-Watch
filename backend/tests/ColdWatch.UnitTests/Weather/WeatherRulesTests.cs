using ColdWatch.Application.Weather.Dtos;
using ColdWatch.Application.Weather.Services;

namespace ColdWatch.UnitTests.Weather;

public class WeatherRulesTests
{
    private static readonly DateTime Now =
        new(2026, 12, 30, 12, 0, 0, DateTimeKind.Utc);

    [Theory]
    [InlineData(25, 50, true)]
    [InlineData(60, 100, true)]
    [InlineData(61, 50, false)]
    [InlineData(-61, 50, false)]
    [InlineData(25, 101, false)]
    [InlineData(25, -1, false)]
    public void IsBelievable_checks_limits(
        int temperature,
        int humidity,
        bool expected)
    {
        var point = new WeatherPoint(Now, temperature, humidity);

        Assert.Equal(expected, WeatherRules.IsBelievable(point));
    }

    [Theory]
    [InlineData(1, 2, false)]
    [InlineData(2, 2, false)]
    [InlineData(3, 2, true)]
    [InlineData(5, 6, false)]
    [InlineData(7, 6, true)]
    public void IsStale_uses_the_age_limit(
        int ageHours,
        int limitHours,
        bool expected)
    {
        Assert.Equal(
            expected,
            WeatherRules.IsStale(
                Now.AddHours(-ageHours),
                Now,
                limitHours));
    }

    [Fact]
    public void Never_fetched_is_stale()
    {
        Assert.True(WeatherRules.IsStale(null, Now, 2));
    }
}