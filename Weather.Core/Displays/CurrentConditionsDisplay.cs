using Weather.Abstractions;

namespace Weather.Core.Displays;

/// <summary>
/// Observer + Decorator: wraps a base current-conditions display and adds
/// additional information (e.g., timestamp).
/// </summary>
public class CurrentConditionsDisplay : DisplayDecorator, IObserver
{
    private WeatherInfo _last;

    /// <summary>Creates the decorator that also listens for weather updates.</summary>
    /// <param name="inner">The base current-conditions display.</param>
    public CurrentConditionsDisplay(IDisplay inner) : base(inner) { }

    /// <inheritdoc/>
    public void Update(WeatherInfo data)
    {
        _last = data;

        // Forward the data to the inner component if it needs it
        if (Inner is PlainCurrentConditionsDisplay plain)
            plain.Set(data);

        // Auto-render on update
        Display();
    }

    /// <inheritdoc/>
    public override void Display()
    {
        base.Display();
        Console.WriteLine($"As of: {_last.Timestamp:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine(new string('-', 40));
    }
}
