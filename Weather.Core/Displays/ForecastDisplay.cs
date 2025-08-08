using Weather.Abstractions;

namespace Weather.Core.Displays;

/// <summary>
/// Observer that prints a naive forecast based on pressure trend.
/// </summary>
public class ForecastDisplay : IDisplay, IObserver
{
    private float _lastPressure;
    private bool _hasLast;

    /// <inheritdoc/>
    public void Update(WeatherInfo data)
    {
        string outlook;

        if (!_hasLast)
        {
            outlook = "Forecast: steady conditions";
            _hasLast = true;
        }
        else if (data.PressurehPa > _lastPressure + 0.5f)
        {
            outlook = "Forecast: improving weather on the way";
        }
        else if (data.PressurehPa < _lastPressure - 0.5f)
        {
            outlook = "Forecast: watch out for cooler, rainy weather";
        }
        else
        {
            outlook = "Forecast: more of the same";
        }

        _lastPressure = data.PressurehPa;

        Console.WriteLine(outlook);
        Console.WriteLine(new string('-', 40));
    }

    /// <inheritdoc/>
    public void Display()
    {
        // Nothing additional to render on demand; output happens on Update().
    }
}
