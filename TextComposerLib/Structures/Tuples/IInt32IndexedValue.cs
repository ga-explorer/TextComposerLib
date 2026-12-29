namespace TextComposerLib.Structures.Tuples;

/// <summary>
/// Read-only covariant interface for a value paired with a 32-bit integer index.
/// </summary>
/// <typeparam name="T">The value type.</typeparam>
public interface IInt32IndexedValue<out T>
{
    /// <summary>
    /// The index of the value.
    /// </summary>
    public int Index { get; }

    /// <summary>
    /// The value stored at the index.
    /// </summary>
    public T Value { get; }
}