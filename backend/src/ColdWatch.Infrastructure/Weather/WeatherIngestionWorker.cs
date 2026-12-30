using ColdWatch.Application.Weather.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ColdWatch.Infrastructure.Weather;

public sealed class WeatherIngestionWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopes;
    private readonly WeatherWorkerOptions _options;
    private readonly ILogger<WeatherIngestionWorker> _logger;

    public WeatherIngestionWorker(
        IServiceScopeFactory scopes,
        IOptions<WeatherWorkerOptions> options,
        ILogger<WeatherIngestionWorker> logger)
    {
        _scopes = scopes;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        if (!_options.Enabled)
        {
            _logger.LogInformation("Weather ingestion worker is disabled.");
            return;
        }

        await RunIngestionAsync(stoppingToken);

        using var timer = new PeriodicTimer(
            TimeSpan.FromMinutes(_options.IntervalMinutes));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await RunIngestionAsync(stoppingToken);
        }
    }

    private async Task RunIngestionAsync(CancellationToken ct)
    {
        try
        {
            using var scope = _scopes.CreateScope();

            var ingestion = scope.ServiceProvider
                .GetRequiredService<IWeatherIngestionService>();

            await ingestion.RunOnceAsync(ct);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            // Application is shutting down.
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Weather ingestion worker encountered an error.");
        }
    }
}