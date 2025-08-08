using Weather.Abstractions;

namespace Weather.Core.Displays;

/// <summary>
/// Simple, undecorated current-conditions display.
/// Intended to be wrapped by a decorator.
/// </summary>
public class PlainCurrentConditionsDisplay : IDisplay
{
    private WeatherInfo _last;

    /// <summary>Injects the latest reading to be rendered.</summary>
    /// <param name="info">The reading.</param>
    public void Set(WeatherInfo info) => _last = info;

    /// <inheritdoc/>
    public void Display()
    {
        Console.WriteLine($"Current: {_last.TemperatureC:F1}°C, {_last.HumidityPct:F0}% humidity, {_last.PressurehPa:F1} hPa");
    }
}
