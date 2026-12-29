namespace TextComposerLib.Structures.Tuples;

/// <summary>
/// Read-only covariant interface for a triplet of items of the same type.
/// </summary>
/// <typeparam name="TValue">The item type.</typeparam>
public interface ITriplet<out TValue>
{
    /// <summary>
    /// The first item of the triplet.
    /// </summary>
    TValue Item1 { get; }

    /// <summary>
    /// The second item of the triplet.
    /// </summary>
    TValue Item2 { get; }

    /// <summary>
    /// The third item of the triplet.
    /// </summary>
    TValue Item3 { get; }
}