using ColdWatch.Application.Auth.Interfaces;
using ColdWatch.Application.Weather.Interfaces;
using ColdWatch.Infrastructure.Auth;
using ColdWatch.Infrastructure.Repositories.Weather;
using ColdWatch.Infrastructure.Weather;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Polly;
using Polly.CircuitBreaker;
using Polly.Retry;

namespace ColdWatch.Infrastructure.DependencyInjection;

public static class WeatherAndSecurityServiceExtensions
{
    public static IServiceCollection AddWeatherAndSecurity(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Existing JWT registration
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        // Weather configuration
        services.Configure<WeatherWorkerOptions>(
            configuration.GetSection("WeatherWorker"));

        // Weather repository
        services.AddScoped<IWeatherRepository, WeatherRepository>();

        // Open-Meteo HTTP client with resilience
        services.AddHttpClient<IWeatherProviderClient, OpenMeteoClient>()
            .AddResilienceHandler("open-meteo", pipeline =>
            {
                pipeline.AddRetry(new HttpRetryStrategyOptions
                {
                    MaxRetryAttempts = 3,
                    Delay = TimeSpan.FromSeconds(2),
                    BackoffType = DelayBackoffType.Exponential
                });

                pipeline.AddCircuitBreaker(
                    new HttpCircuitBreakerStrategyOptions
                    {
                        FailureRatio = 0.5,
                        SamplingDuration = TimeSpan.FromSeconds(30),
                        MinimumThroughput = 5,
                        BreakDuration = TimeSpan.FromMinutes(5)
                    });

                pipeline.AddTimeout(TimeSpan.FromSeconds(10));
            });

        // Weather ingestion service and background worker
        services.AddSingleton<
            IWeatherIngestionService,
            WeatherIngestionService>();

        services.AddHostedService<WeatherIngestionWorker>();

        return services;
    }
}