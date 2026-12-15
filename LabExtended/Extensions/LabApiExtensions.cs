using LabApi.Events;
using LabApi.Loader.Features.Plugins.Enums;

namespace LabExtended.Extensions;

/// <summary>
/// Provides extension methods for registering handlers with LabAPI events.
/// </summary>
public static class LabApiExtensions
{
    /// <summary>
    /// Adds an event handler to a parameterless LabAPI event.
    /// </summary>
    /// <param name="labEvent">The LabAPI event to which the handler will be added.</param>
    /// <param name="labEventHandler">The handler to register.</param>
    /// <param name="loadPriority">The priority used when loading the handler.</param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="labEvent"/> or <paramref name="labEventHandler"/> is <see langword="null"/>.
    /// </exception>
    public static void AddHandler(this LabEvent labEvent, LabEventHandler labEventHandler, LoadPriority loadPriority = LoadPriority.Medium)
    {
        if (labEvent == null)
            throw new ArgumentNullException(nameof(labEvent));

        if (labEventHandler == null)
            throw new ArgumentNullException(nameof(labEventHandler));

        labEvent.Add(labEventHandler, loadPriority);
    }

    /// <summary>
    /// Adds an event handler to a generic LabAPI event.
    /// </summary>
    /// <typeparam name="T">The event argument type, which must derive from <see cref="EventArgs"/>.</typeparam>
    /// <param name="labEvent">The generic LabAPI event to which the handler will be added.</param>
    /// <param name="labEventHandler">The handler to register.</param>
    /// <param name="loadPriority">The priority used when loading the handler.</param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="labEvent"/> or <paramref name="labEventHandler"/> is <see langword="null"/>.
    /// </exception>
    public static void AddHandler<T>(this LabEvent<T> labEvent, LabEventHandler<T> labEventHandler, LoadPriority loadPriority = LoadPriority.Medium) where T : EventArgs
    {
        if (labEvent == null)
            throw new ArgumentNullException(nameof(labEvent));

        if (labEventHandler == null)
            throw new ArgumentNullException(nameof(labEventHandler));

        labEvent.Add(labEventHandler, loadPriority);
    }
}