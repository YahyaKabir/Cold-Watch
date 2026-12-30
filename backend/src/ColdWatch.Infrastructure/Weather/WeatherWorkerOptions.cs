namespace ColdWatch.Infrastructure.Weather;

public sealed class WeatherWorkerOptions
{
    public bool Enabled { get; set; } = true;

    public int IntervalMinutes { get; set; } = 60;

    public string OpenMeteoBaseUrl { get; set; } =
        "https://api.open-meteo.com/v1/forecast";

    public int ObservationStaleHours { get; set; } = 2;

    public int ForecastStaleHours { get; set; } = 6;
}