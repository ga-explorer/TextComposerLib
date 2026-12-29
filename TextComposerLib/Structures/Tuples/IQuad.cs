namespace TextComposerLib.Structures.Tuples;

/// <summary>
/// Read-only covariant interface for a quad of items of the same type.
/// </summary>
/// <typeparam name="TValue">The item type.</typeparam>
public interface IQuad<out TValue>
{
    /// <summary>
    /// The first item of the quad.
    /// </summary>
    TValue Item1 { get; }

    /// <summary>
    /// The second item of the quad.
    /// </summary>
    TValue Item2 { get; }

    /// <summary>
    /// The third item of the quad.
    /// </summary>
    TValue Item3 { get; }

    /// <summary>
    /// The fourth item of the quad.
    /// </summary>
    TValue Item4 { get; }
}