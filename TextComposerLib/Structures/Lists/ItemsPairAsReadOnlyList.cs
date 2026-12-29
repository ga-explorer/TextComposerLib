using System.Collections;
using TextComposerLib.Structures.Tuples;

namespace TextComposerLib.Structures.Lists;

/// <summary>
/// A read-only list wrapping two values, with a count of 2.
/// </summary>
/// <typeparam name="T">The item type.</typeparam>
public readonly struct ItemsPairAsReadOnlyList<T> :
    IReadOnlyList<T>
{
    /// <summary>
    /// The first wrapped value (index 0).
    /// </summary>
    public T Value1 { get; }

    /// <summary>
    /// The second wrapped value (index 1).
    /// </summary>
    public T Value2 { get; }

    /// <summary>
    /// Always 2.
    /// </summary>
    public int Count => 2;

    /// <summary>
    /// Gets the wrapped value at index 0 or 1.
    /// </summary>
    /// <param name="index">The index; must be 0 or 1.</param>
    /// <exception cref="IndexOutOfRangeException">Thrown when the index is not 0 or 1.</exception>
    public T this[int index]
    {
        get
        {
            return index switch
            {
                0 => Value1,
                1 => Value2,
                _ => throw new IndexOutOfRangeException()
            };
        }
    }


    /// <summary>
    /// Initializes the list from two values.
    /// </summary>
    /// <param name="value1">The first value (index 0).</param>
    /// <param name="value2">The second value (index 1).</param>
    public ItemsPairAsReadOnlyList(T value1, T value2)
    {
        Value1 = value1;
        Value2 = value2;
    }

    /// <summary>
    /// Initializes the list from a 2-tuple.
    /// </summary>
    /// <param name="valueTuple">The tuple holding both values.</param>
    public ItemsPairAsReadOnlyList(Tuple<T, T> valueTuple)
    {
        Value1 = valueTuple.Item1;
        Value2 = valueTuple.Item2;
    }

    /// <summary>
    /// Initializes the list from a pair.
    /// </summary>
    /// <param name="valuePair">The pair holding both values.</param>
    public ItemsPairAsReadOnlyList(IPair<T> valuePair)
    {
        Value1 = valuePair.Item1;
        Value2 = valuePair.Item2;
    }


    /// <summary>
    /// Enumerates the two wrapped values.
    /// </summary>
    /// <returns>An enumerator yielding two items.</returns>
    public IEnumerator<T> GetEnumerator()
    {
        yield return Value1;
        yield return Value2;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        yield return Value1;
        yield return Value2;
    }
}