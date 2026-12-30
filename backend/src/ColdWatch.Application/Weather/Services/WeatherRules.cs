using ColdWatch.Application.Weather.Dtos;

namespace ColdWatch.Application.Weather.Services;

public static class WeatherRules
{
    public const decimal MinTemperatureC = -60m;
    public const decimal MaxTemperatureC = 60m;

    public static bool IsBelievable(WeatherPoint p) =>
        p.TemperatureC >= MinTemperatureC &&
        p.TemperatureC <= MaxTemperatureC &&
        p.Humidity >= 0m &&
        p.Humidity <= 100m;

    public static bool IsStale(
        DateTime? lastSuccessUtc,
        DateTime nowUtc,
        int staleAfterHours) =>
        lastSuccessUtc is null ||
        nowUtc - lastSuccessUtc.Value > TimeSpan.FromHours(staleAfterHours);
}