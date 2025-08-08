using Weather.Abstractions;

namespace Weather.Core.Displays;

/// <summary>
/// Observer that maintains average, min, and max temperature.
/// </summary>
public class StatisticsDisplay : IDisplay, IObserver
{
    private float _min = float.PositiveInfinity;
    private float _max = float.NegativeInfinity;
    private double _sum;
    private int _count;

    /// <inheritdoc/>
    public void Update(WeatherInfo data)
    {
        _min = Math.Min(_min, data.TemperatureC);
        _max = Math.Max(_max, data.TemperatureC);
        _sum += data.TemperatureC;
        _count++;
        Display();
    }

    /// <inheritdoc/>
    public void Display()
    {
        var avg = _count > 0 ? _sum / _count : 0.0;
        Console.WriteLine($"Stats: avg={avg:F1}°C, min={_min:F1}°C, max={_max:F1}°C");
        Console.WriteLine(new string('-', 40));
    }
}
