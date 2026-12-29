namespace TextComposerLib.Structures.Tuples;

/// <summary>
/// Read-only covariant interface for a hexad of items of the same type.
/// </summary>
/// <typeparam name="TValue">The item type.</typeparam>
public interface IHexad<out TValue>
{
    /// <summary>
    /// The first item of the hexad.
    /// </summary>
    TValue Item1 { get; }

    /// <summary>
    /// The second item of the hexad.
    /// </summary>
    TValue Item2 { get; }

    /// <summary>
    /// The third item of the hexad.
    /// </summary>
    TValue Item3 { get; }

    /// <summary>
    /// The fourth item of the hexad.
    /// </summary>
    TValue Item4 { get; }

    /// <summary>
    /// The fifth item of the hexad.
    /// </summary>
    TValue Item5 { get; }

    /// <summary>
    /// The sixth item of the hexad.
    /// </summary>
    TValue Item6 { get; }
}