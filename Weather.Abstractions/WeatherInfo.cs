namespace Weather.Abstractions;

/// <summary>
/// Immutable snapshot of a weather reading.
/// </summary>
/// <param name="TemperatureC">Temperature in °C.</param>
/// <param name="HumidityPct">Relative humidity in percent (0-100).</param>
/// <param name="PressurehPa">Barometric pressure in hPa.</param>
/// <param name="Timestamp">Time the reading was taken.</param>
public readonly record struct WeatherInfo(
    float TemperatureC,
    float HumidityPct,
    float PressurehPa,
    DateTime Timestamp
);
