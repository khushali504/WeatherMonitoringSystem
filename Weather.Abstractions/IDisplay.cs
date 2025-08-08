namespace Weather.Abstractions;

/// <summary>
/// Contract for UI display elements in the weather app.
/// </summary>
public interface IDisplay
{
    /// <summary>
    /// Renders the current view to the console (or any output).
    /// </summary>
    void Display();
}
