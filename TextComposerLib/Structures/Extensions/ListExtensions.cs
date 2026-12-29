using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace TextComposerLib.Structures.Extensions;

/// <summary>
/// Extension methods for lists and sequences.
/// </summary>
public static class ListExtensions
{
    /// <summary>
    /// Add an item to a list if item is not null
    /// </summary>
    /// <param name="list"></param>
    /// <param name="item"></param>
    public static void AddIfNotNull<T>(this IList<T> list, T item)
    {
        if (item is null) return;

        list.Add(item);
    }

    /// <summary>
    /// Add an item to a list if item is not already in the list
    /// </summary>
    /// <param name="list"></param>
    /// <param name="item"></param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddDistinct(this IList<int> list, int item)
    {
        if (list.Contains(item)) return;

        list.Add(item);
    }

    /// <summary>
    /// Removes an item from a list by swapping it with the last element.
    /// Order of elements is not preserved; O(1).
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="list"></param>
    /// <param name="item"></param>
    /// <returns>true if removed, false if not found</returns>
    public static bool RemoveBySwap<T>(this IList<T> list, T item)
    {
        var index = list.IndexOf(item);
        if (index < 0) return false;

        var lastIndex = list.Count - 1;
        if (index != lastIndex)
            list[index] = list[lastIndex];

        list.RemoveAt(lastIndex);
        return true;
    }

    /// <summary>
    /// Maps each item of the sequence and collects the results into a <see cref="List{T}"/>.
    /// </summary>
    /// <typeparam name="T1">The source item type.</typeparam>
    /// <typeparam name="T2">The result item type.</typeparam>
    /// <param name="list">The source sequence.</param>
    /// <param name="itemMapping">The mapping applied to each item.</param>
    /// <returns>The mapped list.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static List<T2> SelectToList<T1, T2>(this IEnumerable<T1> list, Func<T1, T2> itemMapping)
    {
        return list.Select(itemMapping).ToList();
    }
        
    /// <summary>
    /// Maps each item of the sequence and collects the results into an <see cref="ImmutableList{T}"/>.
    /// </summary>
    /// <typeparam name="T1">The source item type.</typeparam>
    /// <typeparam name="T2">The result item type.</typeparam>
    /// <param name="list">The source sequence.</param>
    /// <param name="itemMapping">The mapping applied to each item.</param>
    /// <returns>The mapped immutable list.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ImmutableList<T2> SelectToImmutableList<T1, T2>(this IEnumerable<T1> list, Func<T1, T2> itemMapping)
    {
        return list.Select(itemMapping).ToImmutableList();
    }

    /// <summary>
    /// Maps each item of the sequence and collects the results into an array.
    /// </summary>
    /// <typeparam name="T1">The source item type.</typeparam>
    /// <typeparam name="T2">The result item type.</typeparam>
    /// <param name="list">The source sequence.</param>
    /// <param name="itemMapping">The mapping applied to each item.</param>
    /// <returns>The mapped array.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T2[] SelectToArray<T1, T2>(this IEnumerable<T1> list, Func<T1, T2> itemMapping)
    {
        return list.Select(itemMapping).ToArray();
    }

    /// <summary>
    /// Maps each item of the sequence and collects the results into an <see cref="ImmutableArray{T}"/>.
    /// </summary>
    /// <typeparam name="T1">The source item type.</typeparam>
    /// <typeparam name="T2">The result item type.</typeparam>
    /// <param name="list">The source sequence.</param>
    /// <param name="itemMapping">The mapping applied to each item.</param>
    /// <returns>The mapped immutable array.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ImmutableArray<T2> SelectToImmutableArray<T1, T2>(this IEnumerable<T1> list, Func<T1, T2> itemMapping)
    {
        return [..list.Select(itemMapping)];
    }
        
    /// <summary>
    /// Maps each item of the sequence and collects the results into an <see cref="ImmutableSortedSet{T}"/>.
    /// </summary>
    /// <typeparam name="T1">The source item type.</typeparam>
    /// <typeparam name="T2">The result item type.</typeparam>
    /// <param name="list">The source sequence.</param>
    /// <param name="itemMapping">The mapping applied to each item.</param>
    /// <returns>The mapped immutable sorted set.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ImmutableSortedSet<T2> SelectToImmutableSortedSet<T1, T2>(this IEnumerable<T1> list, Func<T1, T2> itemMapping)
    {
        return list.Select(itemMapping).ToImmutableSortedSet();
    }

    /// <summary>
    /// Returns the items from the given index to the end of the list as an immutable array.
    /// Returns an empty array when the index is at or past the end of the list.
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="list">The source list.</param>
    /// <param name="index">The zero-based start index (clamped).</param>
    /// <returns>The tail of the list.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IReadOnlyList<T> SubList<T>(this IReadOnlyList<T> list, int index)
    {
        if (index >= list.Count) return Array.Empty<T>();

        return list.GetItems(index, list.Count - index).ToImmutableArray();
    }
        
    /// <summary>
    /// Returns up to <paramref name="count"/> items starting at the given index as an immutable array.
    /// Returns an empty array when the index is at or past the end of the list.
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="list">The source list.</param>
    /// <param name="index">The zero-based start index (clamped).</param>
    /// <param name="count">The maximum number of items to take.</param>
    /// <returns>The sub-list.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IReadOnlyList<T> SubList<T>(this IReadOnlyList<T> list, int index, int count)
    {
        return list.GetItems(index, count).ToImmutableArray();
    }
        
    /// <summary>
    /// Yields every <paramref name="skipCount"/>-th item of the list, starting at index 0.
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="sValues">The source list.</param>
    /// <param name="skipCount">The sampling step.</param>
    /// <returns>The sampled items.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<T> Sample<T>(this IReadOnlyList<T> sValues, int skipCount)
    {
        for (var i = 0; i < sValues.Count; i += skipCount)
            yield return sValues[i];
    }

    /// <summary>
    /// Yields every <paramref name="skipCount"/>-th item of the list, starting at the given index.
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="sValues">The source list.</param>
    /// <param name="startIndex">The index of the first sampled item.</param>
    /// <param name="skipCount">The sampling step.</param>
    /// <returns>The sampled items.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<T> Sample<T>(this IReadOnlyList<T> sValues, int startIndex, int skipCount)
    {
        for (var i = startIndex; i < sValues.Count; i += skipCount)
            yield return sValues[i];
    }

    /// <summary>
    /// Yields up to <paramref name="count"/> items starting at the given index, stopping at the end of the list.
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="list">The source list.</param>
    /// <param name="index">The zero-based start index.</param>
    /// <param name="count">The maximum number of items to yield.</param>
    /// <returns>The selected items.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<T> GetItems<T>(this IReadOnlyList<T> list, int index, int count)
    {
        var listCount = list.Count;

        for (var i = 0; i < count; i++)
        {
            var listIndex = i + index;

            if (listIndex < listCount)
                yield return list[listIndex];
            else
                break;
        }
    }

    /// <summary>
    /// Yields the items between the two given indices, both inclusive.
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="list">The source list.</param>
    /// <param name="index1">The first index, inclusive.</param>
    /// <param name="index2">The last index, inclusive.</param>
    /// <returns>The selected items.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<T> GetItemsBetween<T>(this IReadOnlyList<T> list, int index1, int index2)
    {
        return list.GetItems(index1, index2 - index1 + 1);
    }

    /// <summary>
    /// Gets the first item of the list.
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="list">The source list; must be non-empty.</param>
    /// <returns>The first item.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T GetFirstItem<T>(this IList<T> list)
    {
        return list[0];
    }

    /// <summary>
    /// Gets the last item of the list.
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="list">The source list; must be non-empty.</param>
    /// <returns>The last item.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T GetLastItem<T>(this IList<T> list)
    {
        return list[^1];
    }

    /// <summary>
    /// Removes and returns the item at the given index.
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="list">The list to modify.</param>
    /// <param name="index">The zero-based index of the item to remove.</param>
    /// <returns>The removed item.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T GetAndRemoveItemAt<T>(this IList<T> list, int index)
    {
        var item = list[index];

        list.RemoveAt(index);

        return item;
    }

    /// <summary>
    /// Swaps the items at the two given indices.
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="list">The list to modify.</param>
    /// <param name="index1">The index of the first item.</param>
    /// <param name="index2">The index of the second item.</param>
    /// <returns>The same list, for chaining.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IList<T> SwapItems<T>(this IList<T> list, int index1, int index2)
    {
        (list[index1], list[index2]) = (list[index2], list[index1]);

        return list;
    }

    /// <summary>
    /// Moves the item at the given index to the start of the list.
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="list">The list to modify.</param>
    /// <param name="oldIndex">The current index of the item.</param>
    /// <returns>The same list, for chaining.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IList<T> SetItemFirst<T>(this IList<T> list, int oldIndex)
    {
        var item = list[oldIndex];
        list.RemoveAt(oldIndex);
        list.Insert(0, item);

        return list;
    }

    /// <summary>
    /// Moves the item at the given index to the end of the list.
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="list">The list to modify.</param>
    /// <param name="oldIndex">The current index of the item.</param>
    /// <returns>The same list, for chaining.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IList<T> SetItemLast<T>(this IList<T> list, int oldIndex)
    {
        var item = list[oldIndex];
        list.RemoveAt(oldIndex);
        list.Add(item);

        return list;
    }

    /// <summary>
    /// Moves the item at <paramref name="oldIndex"/> to the given new index, which is clamped
    /// to the valid range after removal.
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="list">The list to modify.</param>
    /// <param name="oldIndex">The current index of the item.</param>
    /// <param name="newIndex">The target index (clamped).</param>
    /// <returns>The same list, for chaining.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IList<T> SetItemIndex<T>(this IList<T> list, int oldIndex, int newIndex)
    {
        var item = list[oldIndex];
        list.RemoveAt(oldIndex);

        if (newIndex <= 0)
            list.Insert(0, item);

        else if (newIndex >= list.Count)
            list.Add(item);

        else
            list.Insert(newIndex, item);

        return list;
    }

    /// <summary>
    /// Yields (index, item) tuples for each item of the sequence.
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="itemsList">The source sequence.</param>
    /// <returns>A sequence of (zero-based index, item) tuples.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<Tuple<int, T>> ToIndexItemTuples<T>(this IEnumerable<T> itemsList)
    {
        return itemsList
            .Select(
                (item, index) => Tuple.Create(index, item)
            );
    }


    private static int Merge<T>(IList<T> inputArray, IList<T> tempArray, int left, int mid, int right)
        where T : IComparable<T>
    {
        // Stores the count of swaps
        var swaps = 0;
        int i = left, j = mid, k = left;

        while (i < mid && j <= right)
        {
            if (inputArray[i].CompareTo(inputArray[j]) <= 0)
            {
                tempArray[k] = inputArray[i];
                k++; i++;
            }
            else
            {
                tempArray[k] = inputArray[j];
                k++; j++;
                swaps += mid - i;
            }
        }

        while (i < mid)
        {
            tempArray[k] = inputArray[i];
            k++; i++;
        }

        while (j <= right)
        {
            tempArray[k] = inputArray[j];
            k++; j++;
        }

        while (left <= right)
        {
            inputArray[left] = tempArray[left];
            left++;
        }

        return swaps;
    }
        
    private static int MergeInsertionSwap<T>(IList<T> inputArray, IList<T> tempArray, int left, int right)
        where T : IComparable<T>
    {
        // Stores the total count
        // of swaps required
        var swaps = 0;

        if (left >= right) 
            return swaps;

        // Find the middle index
        // splitting the two halves
        var mid = left + (right - left) / 2;

        // Count the number of swaps
        // required to sort the left sub-array
        swaps += MergeInsertionSwap(inputArray, tempArray, left, mid);

        // Count the number of swaps
        // required to sort the right sub-array
        swaps += MergeInsertionSwap(inputArray, tempArray, mid + 1, right);

        // Count the number of swaps required
        // to sort the two sorted sub-arrays
        swaps += Merge(inputArray, tempArray, left, mid + 1, right);

        return swaps;
    }
        
    /// <summary>
    /// Sort in-place the array and count the minimum number of swaps required to sort the array
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="inputArray"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int SortWithSwapCount<T>(this IList<T> inputArray)
        where T : IComparable<T>
    {
        var tempArray = new T[inputArray.Count];

        return MergeInsertionSwap(inputArray, tempArray, 0, inputArray.Count - 1);
    }


    //private static int Merge(IList<int> inputArray, IList<int> tempArray, int left, int mid, int right)
    //{
    //    // Stores the count of swaps
    //    var swaps = 0;
    //    int i = left, j = mid, k = left;

    //    while (i < mid && j <= right)
    //    {
    //        if (inputArray[i] <= inputArray[j])
    //        {
    //            tempArray[k] = inputArray[i];
    //            k++; i++;
    //        }
    //        else
    //        {
    //            tempArray[k] = inputArray[j];
    //            k++; j++;
    //            swaps += mid - i;
    //        }
    //    }

    //    while (i < mid)
    //    {
    //        tempArray[k] = inputArray[i];
    //        k++; i++;
    //    }

    //    while (j <= right)
    //    {
    //        tempArray[k] = inputArray[j];
    //        k++; j++;
    //    }

    //    while (left <= right)
    //    {
    //        inputArray[left] = tempArray[left];
    //        left++;
    //    }

    //    return swaps;
    //}

    //private static int MergeInsertionSwap(IList<int> inputArray, IList<int> tempArray, int left, int right)
    //{
    //    // Stores the total count
    //    // of swaps required
    //    var swaps = 0;

    //    if (left >= right) 
    //        return swaps;

    //    // Find the middle index
    //    // splitting the two halves
    //    var mid = left + (right - left) / 2;

    //    // Count the number of swaps
    //    // required to sort the left sub-array
    //    swaps += MergeInsertionSwap(inputArray, tempArray, left, mid);

    //    // Count the number of swaps
    //    // required to sort the right sub-array
    //    swaps += MergeInsertionSwap(inputArray, tempArray, mid + 1, right);

    //    // Count the number of swaps required
    //    // to sort the two sorted sub-arrays
    //    swaps += Merge(inputArray, tempArray, left, mid + 1, right);

    //    return swaps;
    //}

    ///// <summary>
    ///// Sort the array and count the minimum number of swaps required to sort the array
    ///// </summary>
    ///// <param name="inputArray"></param>
    ///// <returns></returns>
    //[MethodImpl(MethodImplOptions.AggressiveInlining)]
    //public static int SortWithSwapCount(this IList<int> inputArray)
    //{
    //    var tempArray = new int[inputArray.Count];

    //    return MergeInsertionSwap(inputArray, tempArray, 0, inputArray.Count - 1);
    //}
}