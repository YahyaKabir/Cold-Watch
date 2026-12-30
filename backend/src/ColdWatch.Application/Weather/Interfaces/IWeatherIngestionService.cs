using ColdWatch.Application.Weather.Dtos;

namespace ColdWatch.Application.Weather.Interfaces;

public interface IWeatherIngestionService
{
    Task<IngestionSummary> RunOnceAsync(
        CancellationToken ct = default);
}