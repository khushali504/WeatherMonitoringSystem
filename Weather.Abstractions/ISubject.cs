namespace Weather.Abstractions;

/// <summary>
/// Subject in the Observer pattern.
/// </summary>
public interface ISubject
{
    /// <summary>Registers an observer for updates.</summary>
    void RegisterObserver(IObserver observer);

    /// <summary>Removes an observer.</summary>
    void RemoveObserver(IObserver observer);

    /// <summary>Notifies all observers with the latest data.</summary>
    void NotifyObservers();
}
