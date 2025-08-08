namespace Weather.Abstractions;

/// <summary>
/// Observer that receives weather updates from a subject.
/// </summary>
public interface IObserver
{
    /// <summary>
    /// Called by the subject when new weather data is available.
    /// </summary>
    /// <param name="data">The latest weather reading.</param>
    void Update(WeatherInfo data);
}
