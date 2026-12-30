
using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using ColdWatch.Application.Weather.Dtos;
using ColdWatch.Application.Weather.Interfaces;
using ColdWatch.Application.Weather.Services;
using Microsoft.Extensions.Options;

namespace ColdWatch.Infrastructure.Weather;

public sealed class OpenMeteoClient : IWeatherProviderClient
{
    private readonly HttpClient _http;
    private readonly string _baseUrl;

    public OpenMeteoClient(
        HttpClient http,
        IOptions<WeatherWorkerOptions> options)
    {
        _http = http;
        _baseUrl = options.Value.OpenMeteoBaseUrl;
    }

    public async Task<ProviderWeather> GetAsync(
        decimal latitude,
        decimal longitude,
        CancellationToken ct = default)
    {
        var url = _baseUrl
            + FormattableString.Invariant(
                $"?latitude={latitude}&longitude={longitude}")
            + "&current=temperature_2m,relative_humidity_2m"
            + "&hourly=temperature_2m,relative_humidity_2m"
            + "&forecast_hours=48&timezone=UTC";

        var body = await _http.GetFromJsonAsync<Response>(url, ct)
            ?? throw new InvalidDataException(
                "Open-Meteo returned an empty body.");

        return Map(body);
    }

    private static ProviderWeather Map(Response body)
    {
        var c = body.Current;

        if (c?.Time is null ||
            c.Temperature is null ||
            c.Humidity is null)
        {
            throw new InvalidDataException(
                "Current weather is missing.");
        }

        var current = new WeatherPoint(
            ParseUtc(c.Time),
            c.Temperature.Value,
            c.Humidity.Value);

        if (!WeatherRules.IsBelievable(current))
            throw new InvalidDataException(
                "Current weather is outside believable limits.");

        var h = body.Hourly;

        if (h?.Time is null ||
            h.Temperature is null ||
            h.Humidity is null ||
            h.Temperature.Count != h.Time.Count ||
            h.Humidity.Count != h.Time.Count)
        {
            throw new InvalidDataException(
                "Hourly forecast is missing or incomplete.");
        }

        var forecast = new List<WeatherPoint>();

        for (var i = 0; i < h.Time.Count; i++)
        {
            var temperature = h.Temperature[i];
            var humidity = h.Humidity[i];

            if (temperature is null || humidity is null)
                continue;

            var point = new WeatherPoint(
                ParseUtc(h.Time[i]),
                temperature.Value,
                humidity.Value);

            if (WeatherRules.IsBelievable(point))
                forecast.Add(point);
        }

        if (forecast.Count == 0)
            throw new InvalidDataException(
                "Forecast has no usable hours.");

        return new ProviderWeather(current, forecast);
    }

    private static DateTime ParseUtc(string value) =>
        DateTime.Parse(
            value,
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal |
            DateTimeStyles.AdjustToUniversal);

    private sealed record Response(
        [property: JsonPropertyName("current")]
        CurrentBlock? Current,

        [property: JsonPropertyName("hourly")]
        HourlyBlock? Hourly);

    private sealed record CurrentBlock(
        [property: JsonPropertyName("time")]
        string? Time,

        [property: JsonPropertyName("temperature_2m")]
        decimal? Temperature,

        [property: JsonPropertyName("relative_humidity_2m")]
        decimal? Humidity);

    private sealed record HourlyBlock(
        [property: JsonPropertyName("time")]
        List<string>? Time,

        [property: JsonPropertyName("temperature_2m")]
        List<decimal?>? Temperature,

        [property: JsonPropertyName("relative_humidity_2m")]
        List<decimal?>? Humidity);
}
