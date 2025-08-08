using Weather.Abstractions;

namespace Weather.Core.Displays;

/// <summary>
/// Base class for display decorators.
/// </summary>
public abstract class DisplayDecorator : IDisplay
{
    /// <summary>The wrapped display component.</summary>
    protected readonly IDisplay Inner;

    /// <summary>Creates a decorator.</summary>
    /// <param name="inner">The component to decorate.</param>
    protected DisplayDecorator(IDisplay inner) => Inner = inner;

    /// <inheritdoc/>
    public virtual void Display() => Inner.Display();
}
