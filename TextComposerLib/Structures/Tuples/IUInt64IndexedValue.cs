namespace TextComposerLib.Structures.Tuples;

/// <summary>
/// Read-only covariant interface for a value paired with a 64-bit unsigned integer index.
/// </summary>
/// <typeparam name="T">The value type.</typeparam>
public interface IUInt64IndexedValue<out T>
{
    /// <summary>
    /// The index of the value.
    /// </summary>
    public ulong Index { get; }

    /// <summary>
    /// The value stored at the index.
    /// </summary>
    public T Value { get; }
}