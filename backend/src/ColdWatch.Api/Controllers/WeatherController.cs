using ColdWatch.Application.Common.Interfaces;
using ColdWatch.Application.Weather.Dtos;
using ColdWatch.Application.Weather.Interfaces;
using ColdWatch.Application.Weather.Services;
using ColdWatch.Domain.Enums;
using ColdWatch.Domain.Exceptions;
using ColdWatch.Infrastructure.Weather;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ColdWatch.Api.Controllers;

[ApiController]
[Route("api/v1")]
[Authorize]
public sealed class WeatherController : ControllerBase
{
    private readonly IWeatherRepository _repository;
    private readonly IWeatherIngestionService _ingestion;
    private readonly IClock _clock;
    private readonly WeatherWorkerOptions _options;

    public WeatherController(
        IWeatherRepository repository,
        IWeatherIngestionService ingestion,
        IClock clock,
        IOptions<WeatherWorkerOptions> options)
    {
        _repository = repository;
        _ingestion = ingestion;
        _clock = clock;
        _options = options.Value;
    }

    [HttpGet("locations/{id:int}/weather")]
    public async Task<ActionResult<LocationWeatherResponse>> Get(
        int id,
        CancellationToken ct)
    {
        // TODO (Piece 7): Check ICurrentUserService.HasAccessToLocation(id).

        if (!await _repository.LocationExistsAsync(id, ct))
            throw new NotFoundException(
                $"Location {id} was not found.");

        var last = await _repository.GetLastSuccessAsync(id, ct);
        var readings = await _repository.GetLatestBatchAsync(id, ct);
        var now = _clock.UtcNow.UtcDateTime;

        var stale = WeatherRules.IsStale(
            last, now, _options.ObservationStaleHours);

        var forecastStale = WeatherRules.IsStale(
            last, now, _options.ForecastStaleHours);

        var notice = stale
            ? "Weather data unavailable or out of date. This does not mean there is no risk."
            : null;

        return Ok(new LocationWeatherResponse(
            id,
            last,
            stale,
            forecastStale,
            notice,
            readings.FirstOrDefault(
                r => r.Kind == WeatherReadingKind.Observation),
            readings.Where(
                r => r.Kind == WeatherReadingKind.Forecast &&
                     r.AppliesAt >= now.AddHours(-1))
                .ToList()));
    }

    [HttpPost("weather/poll-now")]
    [Authorize(Roles = nameof(RoleType.Admin))]
    public async Task<ActionResult<IngestionSummary>> PollNow(
        CancellationToken ct) =>
        Ok(await _ingestion.RunOnceAsync(ct));
}