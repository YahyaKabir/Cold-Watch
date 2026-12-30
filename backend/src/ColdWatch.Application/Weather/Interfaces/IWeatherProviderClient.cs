using ColdWatch.Application.Weather.Dtos;

namespace ColdWatch.Application.Weather.Interfaces;

public interface IWeatherProviderClient
{
    Task<ProviderWeather> GetAsync(
        decimal latitude,
        decimal longitude,
        CancellationToken ct = default);
}