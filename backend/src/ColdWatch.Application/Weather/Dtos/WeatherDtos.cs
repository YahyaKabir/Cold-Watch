using ColdWatch.Domain.Entities;

namespace ColdWatch.Application.Weather.Dtos;

public sealed class CityToPoll
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
}

public sealed record WeatherPoint(
    DateTime AppliesAt,
    decimal TemperatureC,
    decimal Humidity);

public sealed record ProviderWeather(
    WeatherPoint Current,
    IReadOnlyList<WeatherPoint> Forecast);

public sealed record IngestionSummary(
    int Cities,
    int Succeeded,
    int Failed);

public sealed record LocationWeatherResponse(
    int LocationId,
    DateTime? LastSuccessfulFetchAt,
    bool IsStale,
    bool IsForecastStale,
    string? Notice,
    WeatherReading? Current,
    IReadOnlyList<WeatherReading> Forecast);