using ColdWatch.Domain.Enums;

namespace ColdWatch.Domain.Entities;

public sealed class WeatherReading
{
    public long Id { get; set; }

    public int LocationId { get; set; }

    public WeatherReadingKind Kind { get; set; }

    // UTC hour this weather value belongs to
    public DateTime AppliesAt { get; set; }

    // UTC time when we fetched this value
    public DateTime FetchedAt { get; set; }

    public decimal TemperatureC { get; set; }

    public decimal Humidity { get; set; }
}