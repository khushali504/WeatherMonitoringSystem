using Weather.Abstractions;
using Weather.Core.Displays;

namespace Weather.Core;

/// <summary>
/// Factory for creating display elements.
/// </summary>
public static class WeatherStation
{
    /// <summary>Types of displays this factory can create.</summary>
    public enum DisplayType { CurrentConditions, Statistics, Forecast }

    /// <summary>
    /// Creates a display for the requested type.
    /// For CurrentConditions, returns a decorator that adds timestamp info.
    /// </summary>
    /// <param name="type">The display type to create.</param>
    /// <returns>An <see cref="IDisplay"/> instance (some also implement <see cref="IObserver"/>).</returns>
    public static IDisplay CreateDisplay(DisplayType type) =>
        type switch
        {
            DisplayType.CurrentConditions => new CurrentConditionsDisplay(new PlainCurrentConditionsDisplay()),
            DisplayType.Statistics        => new StatisticsDisplay(),
            DisplayType.Forecast          => new ForecastDisplay(),
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };
}
