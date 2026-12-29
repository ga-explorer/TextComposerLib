using System.Runtime.CompilerServices;

namespace TextComposerLib.Structures.Extensions;

/// <summary>
/// Extension methods for sequences of values.
/// </summary>
public static class SequenceExtensions
{
    /// <summary>
    /// Finds the index and value of the minimum of a double sequence.
    /// The return tuple fields are misleadingly named MaxValueIndex/MaxValue.
    /// </summary>
    /// <param name="valueList">The sequence to scan.</param>
    /// <returns>A tuple of the zero-based index and the minimum value;
    /// (-1, <see cref="double.PositiveInfinity"/>) for an empty sequence.</returns>
    public static (int MaxValueIndex, double MaxValue) GetMinValueIndex(this IEnumerable<double> valueList)
    {
        var maxValueIndex = -1;
        var maxValue = double.PositiveInfinity;

        var i = 0;
        foreach (var value in valueList)
        {
            if (maxValue > value)
            {
                maxValueIndex = i;
                maxValue = value;
            }

            i++;
        }

        return (maxValueIndex, maxValue);
    }

    /// <summary>
    /// Finds the index and value of the maximum of a double sequence.
    /// </summary>
    /// <param name="valueList">The sequence to scan.</param>
    /// <returns>A tuple of the zero-based index and the maximum value;
    /// (-1, <see cref="double.NegativeInfinity"/>) for an empty sequence.</returns>
    public static (int MaxValueIndex, double MaxValue) GetMaxValueIndex(this IEnumerable<double> valueList)
    {
        var maxValueIndex = -1;
        var maxValue = double.NegativeInfinity;

        var i = 0;
        foreach (var value in valueList)
        {
            if (maxValue < value)
            {
                maxValueIndex = i;
                maxValue = value;
            }

            i++;
        }

        return (maxValueIndex, maxValue);
    }


    /// <summary>
    /// Gets the first item of the sequence.
    /// </summary>
    /// <typeparam name="T">The type of elements in the sequence</typeparam>
    /// <param name="source">The sequence to get the first item from</param>
    /// <returns>The first item in the sequence</returns>
    /// <exception cref="ArgumentNullException">Thrown when source is null</exception>
    /// <exception cref="InvalidOperationException">Thrown when the sequence is empty</exception>
    public static T FirstItem<T>(this IEnumerable<T> source)
    {
        if (source == null)
            throw new ArgumentNullException(nameof(source));
        
        if (source is IList<T> list)
        {
            if (list.Count > 0)
                return list[0];

            throw new InvalidOperationException("The sequence is empty.");
        }
        
        if (source is IReadOnlyList<T> readOnlyList)
        {
            if (readOnlyList.Count > 0)
                return readOnlyList[0];

            throw new InvalidOperationException("The sequence is empty.");
        }

        using var enumerator = source.GetEnumerator();
        if (enumerator.MoveNext())
            return enumerator.Current;

        throw new InvalidOperationException("The sequence is empty.");
    }
    
    /// <summary>
    /// Gets the second item of the sequence.
    /// </summary>
    /// <typeparam name="T">The type of elements in the sequence</typeparam>
    /// <param name="source">The sequence to get the second item from</param>
    /// <returns>The second item in the sequence</returns>
    /// <exception cref="ArgumentNullException">Thrown when source is null</exception>
    /// <exception cref="InvalidOperationException">Thrown when the sequence has fewer than 2 items</exception>
    public static T SecondItem<T>(this IEnumerable<T> source)
    {
        if (source == null)
            throw new ArgumentNullException(nameof(source));
        
        if (source is IList<T> list)
        {
            if (list.Count > 1)
                return list[1];

            throw new InvalidOperationException("The sequence does not contain a second item.");
        }
        
        if (source is IReadOnlyList<T> readOnlyList)
        {
            if (readOnlyList.Count > 1)
                return readOnlyList[1];

            throw new InvalidOperationException("The sequence does not contain a second item.");
        }

        using var enumerator = source.GetEnumerator();
        if (!enumerator.MoveNext())
            throw new InvalidOperationException("The sequence does not contain a second item.");
            
        if (!enumerator.MoveNext())
            throw new InvalidOperationException("The sequence does not contain a second item.");
            
        return enumerator.Current;
    }

    /// <summary>
    /// Safely gets the first item of the sequence, or a default value if empty.
    /// </summary>
    /// <typeparam name="T">The type of elements in the sequence</typeparam>
    /// <param name="source">The sequence to get the first item from</param>
    /// <param name="defaultValue"></param>
    /// <returns>The first item in the sequence, or defaultValue if empty</returns>
    /// <exception cref="ArgumentNullException">Thrown when source is null</exception>
    public static T FirstItemOrDefault<T>(this IEnumerable<T> source, T defaultValue = default!)
    {
        if (source == null)
            throw new ArgumentNullException(nameof(source));
        
        if (source is IList<T> list)
            return (list.Count > 0 ? list[0] : defaultValue)!;
        
        if (source is IReadOnlyList<T> readOnlyList)
            return (readOnlyList.Count > 0 ? readOnlyList[0] : defaultValue)!;

        using var enumerator = source.GetEnumerator();
        return (enumerator.MoveNext() ? enumerator.Current : defaultValue)!;
    }

    /// <summary>
    /// Safely gets the second item of the sequence, or a default value if not enough items.
    /// </summary>
    /// <typeparam name="T">The type of elements in the sequence</typeparam>
    /// <param name="source">The sequence to get the second item from</param>
    /// <param name="defaultValue"></param>
    /// <returns>The second item in the sequence, or defaultValue if fewer than 2 items</returns>
    /// <exception cref="ArgumentNullException">Thrown when source is null</exception>
    public static T SecondItemOrDefault<T>(this IEnumerable<T> source, T defaultValue = default!)
    {
        if (source == null)
            throw new ArgumentNullException(nameof(source));
        
        if (source is IList<T> list)
            return (list.Count > 1 ? list[1] : defaultValue)!;
        
        if (source is IReadOnlyList<T> readOnlyList)
            return (readOnlyList.Count > 1 ? readOnlyList[1] : defaultValue)!;

        using var enumerator = source.GetEnumerator();
        if (!enumerator.MoveNext())
            return defaultValue;
            
        if (!enumerator.MoveNext())
            return defaultValue;
            
        return enumerator.Current;
    }


    /// <summary>
    /// Folds the sequence with the bitwise XOR operation.
    /// </summary>
    /// <param name="sequence">The sequence of integers.</param>
    /// <returns>The XOR of all values; 0 for an empty sequence.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int BitwiseXor(this IEnumerable<int> sequence)
    {
        return sequence.Aggregate(0, (acc, value) => acc ^ value);
    }

    
    /// <summary>
    /// Returns the zero-based index of the first item satisfying the predicate.
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="sequence">The sequence to scan.</param>
    /// <param name="valueFilter">The predicate applied to each item.</param>
    /// <returns>The first matching index, or -1 when no item matches.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int SelectFirstIndexWhere<T>(this IEnumerable<T> sequence, Func<T, bool> valueFilter)
    {
        var i = 0;
        foreach (var value in sequence)
        {
            if (valueFilter(value))
                return i;

            i++;
        }

        return -1;
    }

    /// <summary>
    /// Returns the zero-based index of the first item satisfying an index-aware predicate.
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="sequence">The sequence to scan.</param>
    /// <param name="valueFilter">The predicate applied to each index and item.</param>
    /// <returns>The first matching index, or -1 when no item matches.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int SelectFirstIndexWhere<T>(this IEnumerable<T> sequence, Func<int, T, bool> valueFilter)
    {
        var i = 0;
        foreach (var value in sequence)
        {
            if (valueFilter(i, value))
                return i;

            i++;
        }

        return -1;
    }

    /// <summary>
    /// Returns the index and value of the first item satisfying the predicate.
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="sequence">The sequence to scan.</param>
    /// <param name="valueFilter">The predicate applied to each item.</param>
    /// <returns>The first matching (index, value) pair, or (-1, default) when no item matches.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static KeyValuePair<int, T> SelectFirstIndexValueWhere<T>(this IEnumerable<T> sequence, Func<T, bool> valueFilter)
    {
        var i = 0;
        foreach (var value in sequence)
        {
            if (valueFilter(value))
                return new KeyValuePair<int, T>(i, value);

            i++;
        }

        return new KeyValuePair<int, T>(-1, default!);
    }

    /// <summary>
    /// Returns the index and value of the first item satisfying an index-aware predicate.
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="sequence">The sequence to scan.</param>
    /// <param name="valueFilter">The predicate applied to each index and item.</param>
    /// <returns>The first matching (index, value) pair, or (-1, default) when no item matches.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static KeyValuePair<int, T> SelectFirstIndexValueWhere<T>(this IEnumerable<T> sequence, Func<int, T, bool> valueFilter)
    {
        var i = 0;
        foreach (var value in sequence)
        {
            if (valueFilter(i, value)) 
                return new KeyValuePair<int, T>(i, value);

            i++;
        }

        return new KeyValuePair<int, T>(-1, default!);
    }

    /// <summary>
    /// Yields the zero-based indices of all items satisfying the predicate.
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="sequence">The sequence to scan.</param>
    /// <param name="valueFilter">The predicate applied to each item.</param>
    /// <returns>The matching indices, in order.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<int> SelectIndexWhere<T>(this IEnumerable<T> sequence, Func<T, bool> valueFilter)
    {
        var i = 0;
        foreach (var value in sequence)
        {
            if (valueFilter(value))
                yield return i;

            i++;
        }
    }

    /// <summary>
    /// Yields the zero-based indices of all items satisfying an index-aware predicate.
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="sequence">The sequence to scan.</param>
    /// <param name="valueFilter">The predicate applied to each index and item.</param>
    /// <returns>The matching indices, in order.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<int> SelectIndexWhere<T>(this IEnumerable<T> sequence, Func<int, T, bool> valueFilter)
    {
        var i = 0;
        foreach (var value in sequence)
        {
            if (valueFilter(i, value))
                yield return i;

            i++;
        }
    }

    /// <summary>
    /// Yields the (index, value) pairs of all items satisfying the predicate.
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="sequence">The sequence to scan.</param>
    /// <param name="valueFilter">The predicate applied to each item.</param>
    /// <returns>The matching (index, value) pairs, in order.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<KeyValuePair<int, T>> SelectIndexValueWhere<T>(this IEnumerable<T> sequence, Func<T, bool> valueFilter)
    {
        var i = 0;
        foreach (var value in sequence)
        {
            if (valueFilter(value))
                yield return new KeyValuePair<int, T>(i, value);

            i++;
        }
    }

    /// <summary>
    /// Yields the (index, value) pairs of all items satisfying an index-aware predicate.
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="sequence">The sequence to scan.</param>
    /// <param name="valueFilter">The predicate applied to each index and item.</param>
    /// <returns>The matching (index, value) pairs, in order.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<KeyValuePair<int, T>> SelectIndexValueWhere<T>(this IEnumerable<T> sequence, Func<int, T, bool> valueFilter)
    {
        var i = 0;
        foreach (var value in sequence)
        {
            if (valueFilter(i, value)) 
                yield return new KeyValuePair<int, T>(i, value);

            i++;
        }
    }

    
    /// <summary>
    /// Maps each item of the sequence; equivalent to <see cref="Enumerable.Select{TSource,TResult}(IEnumerable{TSource},Func{TSource,TResult})"/>.
    /// </summary>
    /// <typeparam name="T">The source item type.</typeparam>
    /// <typeparam name="T2">The result item type.</typeparam>
    /// <param name="sequence">The source sequence.</param>
    /// <param name="itemMapping">The mapping applied to each item.</param>
    /// <returns>The mapped sequence.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<T2> MapItems<T, T2>(this IEnumerable<T> sequence, Func<T, T2> itemMapping)
    {
        return sequence.Select(itemMapping);
    }

    /// <summary>
    /// Maps each item of the sequence with its zero-based index passed as the first argument.
    /// </summary>
    /// <typeparam name="T">The source item type.</typeparam>
    /// <typeparam name="T2">The result item type.</typeparam>
    /// <param name="sequence">The source sequence.</param>
    /// <param name="itemMapping">The mapping applied to each (index, item) pair.</param>
    /// <returns>The mapped sequence.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<T2> MapItems<T, T2>(this IEnumerable<T> sequence, Func<int, T, T2> itemMapping)
    {
        return sequence.Select((item, index) => itemMapping(index, item));
    }

    /// <summary>
    /// Aggregates the sequence without a seed; equivalent to <see cref="Enumerable.Aggregate{TSource}(IEnumerable{TSource},Func{TSource,TSource,TSource})"/>.
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="sequence">The source sequence.</param>
    /// <param name="itemMapping">The aggregation function.</param>
    /// <returns>The aggregated result.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T ReduceItems<T>(this IEnumerable<T> sequence, Func<T, T, T> itemMapping)
    {
        return sequence.Aggregate(itemMapping);
    }

    /// <summary>
    /// Aggregates the sequence starting from a seed value; equivalent to
    /// <see cref="Enumerable.Aggregate{TSource,TAccumulate}(IEnumerable{TSource},TAccumulate,Func{TAccumulate,TSource,TAccumulate})"/>.
    /// </summary>
    /// <typeparam name="T">The source item type.</typeparam>
    /// <typeparam name="T2">The accumulator and result type.</typeparam>
    /// <param name="sequence">The source sequence.</param>
    /// <param name="initialValue">The seed accumulator value.</param>
    /// <param name="itemMapping">The aggregation function.</param>
    /// <returns>The aggregated result.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T2 FoldItems<T, T2>(this IEnumerable<T> sequence, T2 initialValue, Func<T2, T, T2> itemMapping)
    {
        return sequence.Aggregate(initialValue, itemMapping);
    }

    /// <summary>
    /// Computes a running prefix of the aggregation: yields the seed and every intermediate
    /// accumulator value produced while folding the sequence.
    /// </summary>
    /// <typeparam name="T">The source item type.</typeparam>
    /// <typeparam name="T2">The accumulator type.</typeparam>
    /// <param name="sequence">The source sequence.</param>
    /// <param name="initialValue">The seed accumulator value.</param>
    /// <param name="itemMapping">The aggregation function.</param>
    /// <returns>The seed followed by each intermediate result.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<T2> ScanItems<T, T2>(this IEnumerable<T> sequence, T2 initialValue, Func<T2, T, T2> itemMapping)
    {
        var oldItem = initialValue;
        yield return oldItem;

        foreach (var item in sequence)
        {
            oldItem = itemMapping(oldItem, item);
            yield return oldItem;
        }
    }


    /// <summary>
    /// Returns the distinct items of the sequence in ascending order.
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="sequence">The source sequence.</param>
    /// <returns>The distinct items, sorted ascending.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<T> SortDistinct<T>(this IEnumerable<T> sequence)
    {
        return sequence.Distinct().OrderBy(i => i);
    }

    /// <summary>
    /// Builds a <see cref="SortedSet{T}"/> from the sequence.
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="sequence">The source sequence.</param>
    /// <returns>The newly created sorted set.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SortedSet<T> ToSortedSet<T>(this IEnumerable<T> sequence)
    {
        return new SortedSet<T>(sequence);
    }
}