namespace TextComposerLib.Structures.Tuples;

/// <summary>
/// Read-only covariant interface for a pair of items of the same type.
/// </summary>
/// <typeparam name="TValue">The item type.</typeparam>
public interface IPair<out TValue>
{
    /// <summary>
    /// The first item of the pair.
    /// </summary>
    TValue Item1 { get; }

    /// <summary>
    /// The second item of the pair.
    /// </summary>
    TValue Item2 { get; }
}