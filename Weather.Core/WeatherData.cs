using Weather.Abstractions;

namespace Weather.Core;

/// <summary>
/// Singleton weather data source that also acts as the Subject in the Observer pattern.
/// Generates or accepts measurements and notifies all observers.
/// </summary>
public sealed class WeatherData : ISubject
{
    private static readonly Lazy<WeatherData> _instance = new(() => new WeatherData());
    private readonly List<IObserver> _observers = new();
    private WeatherInfo _current;

    private WeatherData() { }

    /// <summary>Gets the one-and-only instance.</summary>
    public static WeatherData Instance => _instance.Value;

    /// <summary>
    /// Pushes a new weather reading and notifies observers.
    /// </summary>
    /// <param name="info">The reading to publish.</param>
    public void SetMeasurements(WeatherInfo info)
    {
        _current = info;
        NotifyObservers();
    }

    /// <inheritdoc/>
    public void RegisterObserver(IObserver observer)
    {
        if (!_observers.Contains(observer))
            _observers.Add(observer);
    }

    /// <inheritdoc/>
    public void RemoveObserver(IObserver observer) => _observers.Remove(observer);

    /// <inheritdoc/>
    public void NotifyObservers()
    {
        // copy to avoid modification during enumeration
        foreach (var obs in _observers.ToArray())
            obs.Update(_current);
    }

    /// <summary>
    /// Helper to generate a random reading (simulates a weather station).
    /// </summary>
    /// <param name="rng">Optional RNG (for deterministic tests, pass your own).</param>
    public void GenerateRandomMeasurements(Random? rng = null)
    {
        rng ??= new Random();
        var info = new WeatherInfo(
            TemperatureC: (float)Math.Round(rng.Next(150, 400) / 10f, 1),   // 15.0–40.0 °C
            HumidityPct: rng.Next(20, 100),
            PressurehPa: (float)Math.Round(rng.Next(9800, 10400) / 10f, 1), // 980.0–1040.0 hPa
            Timestamp: DateTime.Now
        );

        SetMeasurements(info);
    }
}
