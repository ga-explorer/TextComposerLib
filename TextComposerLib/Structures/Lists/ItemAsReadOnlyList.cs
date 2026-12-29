using System.Collections;

namespace TextComposerLib.Structures.Lists;

/// <summary>
/// A read-only list wrapping a single value, with a count of 1.
/// </summary>
/// <typeparam name="T">The item type.</typeparam>
public readonly struct ItemAsReadOnlyList<T> :
    IReadOnlyList<T>
{
    /// <summary>
    /// The single wrapped value.
    /// </summary>
    public T Value { get; }

    /// <summary>
    /// Always 1.
    /// </summary>
    public int Count => 1;

    /// <summary>
    /// Gets the wrapped value when the index is 0.
    /// </summary>
    /// <param name="index">The index; must be 0.</param>
    /// <exception cref="IndexOutOfRangeException">Thrown when the index is not 0.</exception>
    public T this[int index]
        => index == 0
            ? Value
            : throw new IndexOutOfRangeException();


    /// <summary>
    /// Initializes the list with the given value.
    /// </summary>
    /// <param name="value">The value to wrap.</param>
    public ItemAsReadOnlyList(T value)
    {
        Value = value;
    }


    /// <summary>
    /// Enumerates the single wrapped value.
    /// </summary>
    /// <returns>An enumerator yielding one item.</returns>
    public IEnumerator<T> GetEnumerator()
    {
        yield return Value;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        yield return Value;
    }
}