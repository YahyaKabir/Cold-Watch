using ColdWatch.Application.Weather.Dtos;
using ColdWatch.Domain.Entities;

namespace ColdWatch.Application.Weather.Interfaces;

public interface IWeatherRepository
{
    Task<IReadOnlyList<CityToPoll>> GetCitiesWithRoomsAsync(
        CancellationToken ct = default);

    Task<bool> LocationExistsAsync(
        int locationId,
        CancellationToken ct = default);

    Task SaveSuccessAsync(
        int locationId,
        DateTime fetchedAt,
        ProviderWeather weather,
        CancellationToken ct = default);

    Task SaveFailureAsync(
        int locationId,
        DateTime fetchedAt,
        string error,
        CancellationToken ct = default);

    Task<DateTime?> GetLastSuccessAsync(
        int locationId,
        CancellationToken ct = default);

    Task<IReadOnlyList<WeatherReading>> GetLatestBatchAsync(
        int locationId,
        CancellationToken ct = default);
}