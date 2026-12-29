namespace TextComposerLib.Structures.Tuples;

/// <summary>
/// Read-only covariant interface for a quint of items of the same type.
/// </summary>
/// <typeparam name="TValue">The item type.</typeparam>
public interface IQuint<out TValue>
{
    /// <summary>
    /// The first item of the quint.
    /// </summary>
    TValue Item1 { get; }

    /// <summary>
    /// The second item of the quint.
    /// </summary>
    TValue Item2 { get; }

    /// <summary>
    /// The third item of the quint.
    /// </summary>
    TValue Item3 { get; }

    /// <summary>
    /// The fourth item of the quint.
    /// </summary>
    TValue Item4 { get; }

    /// <summary>
    /// The fifth item of the quint.
    /// </summary>
    TValue Item5 { get; }
}