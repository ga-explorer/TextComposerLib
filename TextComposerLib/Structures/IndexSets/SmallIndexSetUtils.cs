using System.Diagnostics;

namespace TextComposerLib.Structures.IndexSets;

/// <summary>
/// Internal merge-style set-algebra algorithms operating on the sorted index arrays
/// of <see cref="SmallIndexSet"/> instances. Each method walks both arrays once,
/// in the manner of the merge step of merge sort.
/// </summary>
internal static class SmallIndexSetUtils
{

    /// <summary>
    /// Determines whether the first set is a superset of the second set.
    /// </summary>
    /// <param name="indexSet1">The potential superset.</param>
    /// <param name="indexSet2">The potential subset.</param>
    /// <returns>True when indexSet1 contains all indices of indexSet2; the empty set is a subset of every set.</returns>
    public static bool IsSuperset(SmallIndexSet indexSet1, SmallIndexSet indexSet2)
    {
        var indexArray1 = indexSet1.GetInternalIndexArray();
        var indexArray2 = indexSet2.GetInternalIndexArray();

        if (indexArray2.Length == 0)
            return true;

        if (indexArray1.Length == 0)
            return false;

        var count1 = indexArray1.Length;
        var count2 = indexArray2.Length;

        var index1Order = 0;
        var index2Order = 0;

        var index1 = indexArray1[0];
        var index2 = indexArray2[0];

        while (index1Order < count1 && index2Order < count2)
        {
            if (index1 < index2) // Take value from first array, no swaps needed
            {
                index1Order++;

                if (index1Order < count1) index1 = indexArray1[index1Order];
            }
            else if (index1 > index2) // Take value from second array, do swaps
            {
                return false;
            }
            else // Found common integer, do swaps
            {
                index1Order++;
                index2Order++;

                if (index1Order < count1) index1 = indexArray1[index1Order];
                if (index2Order < count2) index2 = indexArray2[index2Order];
            }
        }

        return index2Order >= count2;
    }

    /// <summary>
    /// Determines whether the first set is a superset of the second set.
    /// </summary>
    /// <param name="indexSet1">The potential container.</param>
    /// <param name="indexSet2">The potential containee.</param>
    /// <returns>True when indexSet1 contains all indices of indexSet2; every set contains the empty set.</returns>
    public static bool Contains(SmallIndexSet indexSet1, SmallIndexSet indexSet2)
    {
        var indexArray1 = indexSet1.GetInternalIndexArray();
        var indexArray2 = indexSet2.GetInternalIndexArray();

        // Every set contains the empty set.
        if (indexArray2.Length == 0)
            return true;

        if (indexArray1.Length == 0)
            return false;

        var count1 = indexArray1.Length;
        var count2 = indexArray2.Length;

        var index1Order = 0;
        var index2Order = 0;

        var index1 = indexArray1[0];
        var index2 = indexArray2[0];

        while (index1Order < count1 && index2Order < count2)
        {
            if (index1 < index2) // Take value from first array, no swaps needed
            {
                index1Order++;

                if (index1Order < count1) index1 = indexArray1[index1Order];
            }
            else if (index1 > index2) // Take value from second array, do swaps
            {
                return false;
            }
            else // Found common integer, do swaps
            {
                index1Order++;
                index2Order++;

                if (index1Order < count1) index1 = indexArray1[index1Order];
                if (index2Order < count2) index2 = indexArray2[index2Order];
            }
        }

        return index2Order >= count2;
    }

    /// <summary>
    /// Determines whether the two sets share at least one index.
    /// </summary>
    /// <param name="indexSet1">The first set.</param>
    /// <param name="indexSet2">The second set.</param>
    /// <returns>True when the sets overlap; false when either set is empty.</returns>
    public static bool Overlaps(SmallIndexSet indexSet1, SmallIndexSet indexSet2)
    {
        var indexArray1 = indexSet1.GetInternalIndexArray();
        var indexArray2 = indexSet2.GetInternalIndexArray();

        if (indexArray1.Length == 0 || indexArray2.Length == 0)
            return false;

        var count1 = indexArray1.Length;
        var count2 = indexArray2.Length;

        var index1Order = 0;
        var index2Order = 0;

        var index1 = indexArray1[0];
        var index2 = indexArray2[0];

        while (index1Order < count1 && index2Order < count2)
        {
            if (index1 < index2) // Take value from first array, no swaps needed
            {
                index1Order++;

                if (index1Order < count1) index1 = indexArray1[index1Order];
            }
            else if (index1 > index2) // Take value from second array, do swaps
            {
                index2Order++;

                if (index2Order < count2) index2 = indexArray2[index2Order];
            }
            else // Found common integer, do swaps
            {
                return true;
            }
        }

        return false;
    }


    /// <summary>
    /// Intersects a set with a single index.
    /// </summary>
    /// <param name="indexSet1">The set.</param>
    /// <param name="index2">The index.</param>
    /// <returns>{index2} when the index is present, else the empty set.</returns>
    public static SmallIndexSet Intersect(SmallIndexSet indexSet1, int index2)
    {
        var indexArray1 = indexSet1.GetInternalIndexArray();

        if (indexArray1.Length == 0)
            return SmallIndexSet.EmptySet;

        var count1 = indexArray1.Length;

        var index1Order = 0;

        var index1 = indexArray1[0];

        var commonBufferIndex = 0;
        Span<int> commonBuffer = stackalloc int[1];

        while (index1Order < count1)
        {
            if (index1 < index2) // Take value from first array, no swaps needed
            {
                index1Order++;

                if (index1Order < count1) index1 = indexArray1[index1Order];
            }
            else if (index1 > index2) // Take value from second array, do swaps
            {
                break;
            }
            else // Found common integer, do swaps
            {
                commonBuffer[commonBufferIndex++] = index1;

                break;
            }
        }

        return SmallIndexSet.Create(commonBuffer[..commonBufferIndex]);
    }

    /// <summary>
    /// Computes the intersection of two sets.
    /// </summary>
    /// <param name="indexSet1">The first set.</param>
    /// <param name="indexSet2">The second set.</param>
    /// <returns>The common indices of both sets.</returns>
    public static SmallIndexSet Intersect(SmallIndexSet indexSet1, SmallIndexSet indexSet2)
    {
        var indexArray1 = indexSet1.GetInternalIndexArray();
        var indexArray2 = indexSet2.GetInternalIndexArray();

        if (indexArray1.Length == 0 || indexArray2.Length == 0)
            return SmallIndexSet.EmptySet;

        var count1 = indexArray1.Length;
        var count2 = indexArray2.Length;

        var index1Order = 0;
        var index2Order = 0;

        var index1 = indexArray1[0];
        var index2 = indexArray2[0];

        var commonBufferIndex = 0;
        Span<int> commonBuffer = stackalloc int[Math.Min(count1, count2)];

        while (index1Order < count1 && index2Order < count2)
        {
            if (index1 < index2) // Take value from first array, no swaps needed
            {
                index1Order++;

                if (index1Order < count1) index1 = indexArray1[index1Order];
            }
            else if (index1 > index2) // Take value from second array, do swaps
            {
                index2Order++;

                if (index2Order < count2) index2 = indexArray2[index2Order];
            }
            else // Found common integer, do swaps
            {
                index1Order++;
                index2Order++;

                commonBuffer[commonBufferIndex++] = index1;

                if (index1Order < count1) index1 = indexArray1[index1Order];
                if (index2Order < count2) index2 = indexArray2[index2Order];
            }
        }

        return SmallIndexSet.Create(commonBuffer[..commonBufferIndex]);
    }


    /// <summary>
    /// Computes the union of a set and a single index.
    /// </summary>
    /// <param name="indexSet1">The set.</param>
    /// <param name="index2">The index to add.</param>
    /// <returns>The union.</returns>
    public static SmallIndexSet Join(SmallIndexSet indexSet1, int index2)
    {
        Debug.Assert(index2 >= 0);

        var indexArray1 = indexSet1.GetInternalIndexArray();

        if (indexArray1.Length == 0)
            return SmallIndexSet.Create(index2);

        var count1 = indexArray1.Length;

        var index1Order = 0;
        var index2Order = 0;

        var index1 = indexArray1[0];

        var mergedBufferIndex = 0;
        Span<int> mergedBuffer = stackalloc int[count1 + 1];

        while (index1Order < count1 && index2Order < 1)
        {
            if (index1 < index2) // Take value from first array, no swaps needed
            {
                index1Order++;

                mergedBuffer[mergedBufferIndex++] = index1;

                if (index1Order < count1) index1 = indexArray1[index1Order];
            }
            else if (index1 > index2) // Take value from second array, do swaps
            {
                index2Order++;

                mergedBuffer[mergedBufferIndex++] = index2;
            }
            else // Found common integer, do swaps
            {
                index1Order++;
                index2Order++;

                mergedBuffer[mergedBufferIndex++] = index1;

                if (index1Order < count1) index1 = indexArray1[index1Order];
            }
        }

        // Copy remaining from arr1
        while (index1Order < count1)
            mergedBuffer[mergedBufferIndex++] = indexArray1[index1Order++];

        // Copy remaining from arr2
        if (index2Order < 1)
            mergedBuffer[mergedBufferIndex++] = index2;

        return SmallIndexSet.Create(mergedBuffer[..mergedBufferIndex]);
    }

    /// <summary>
    /// Computes the union of two sets.
    /// </summary>
    /// <param name="indexSet1">The first set.</param>
    /// <param name="indexSet2">The second set.</param>
    /// <returns>The union.</returns>
    public static SmallIndexSet Join(SmallIndexSet indexSet1, SmallIndexSet indexSet2)
    {
        var indexArray1 = indexSet1.GetInternalIndexArray();
        var indexArray2 = indexSet2.GetInternalIndexArray();

        if (indexArray1.Length == 0)
            return indexSet2;

        if (indexArray2.Length == 0)
            return indexSet1;

        var count1 = indexArray1.Length;
        var count2 = indexArray2.Length;

        var index1Order = 0;
        var index2Order = 0;

        var index1 = indexArray1[0];
        var index2 = indexArray2[0];

        var mergedBufferIndex = 0;
        Span<int> mergedBuffer = stackalloc int[count1 + count2];

        while (index1Order < count1 && index2Order < count2)
        {
            if (index1 < index2) // Take value from first array, no swaps needed
            {
                index1Order++;

                mergedBuffer[mergedBufferIndex++] = index1;

                if (index1Order < count1) index1 = indexArray1[index1Order];
            }
            else if (index1 > index2) // Take value from second array, do swaps
            {
                index2Order++;

                mergedBuffer[mergedBufferIndex++] = index2;

                if (index2Order < count2) index2 = indexArray2[index2Order];
            }
            else // Found common integer, do swaps
            {
                index1Order++;
                index2Order++;

                mergedBuffer[mergedBufferIndex++] = index1;

                if (index1Order < count1) index1 = indexArray1[index1Order];
                if (index2Order < count2) index2 = indexArray2[index2Order];
            }
        }

        // Copy remaining from arr1
        while (index1Order < count1)
            mergedBuffer[mergedBufferIndex++] = indexArray1[index1Order++];

        // Copy remaining from arr2
        while (index2Order < count2)
            mergedBuffer[mergedBufferIndex++] = indexArray2[index2Order++];

        return SmallIndexSet.Create(mergedBuffer[..mergedBufferIndex]);
    }


    /// <summary>
    /// Computes the symmetric difference of a set and a single index (toggles membership).
    /// </summary>
    /// <param name="indexSet1">The set.</param>
    /// <param name="index2">The index to toggle.</param>
    /// <returns>The symmetric difference.</returns>
    public static SmallIndexSet Merge(SmallIndexSet indexSet1, int index2)
    {
        Debug.Assert(index2 >= 0);

        var indexArray1 = indexSet1.GetInternalIndexArray();

        if (indexArray1.Length == 0)
            return SmallIndexSet.Create(index2);

        var count1 = indexArray1.Length;

        var index1Order = 0;
        var index2Order = 0;

        var index1 = indexArray1[0];

        var mergedBufferIndex = 0;
        Span<int> mergedBuffer = stackalloc int[count1 + 1];

        while (index1Order < count1 && index2Order < 1)
        {
            if (index1 < index2) // Take value from first array, no swaps needed
            {
                index1Order++;

                mergedBuffer[mergedBufferIndex++] = index1;

                if (index1Order < count1) index1 = indexArray1[index1Order];
            }
            else if (index1 > index2) // Take value from second array, do swaps
            {
                index2Order++;

                mergedBuffer[mergedBufferIndex++] = index2;
            }
            else // Found common integer, do swaps
            {
                index1Order++;
                index2Order++;

                if (index1Order < count1) index1 = indexArray1[index1Order];
            }
        }

        // Copy remaining from arr1
        while (index1Order < count1)
            mergedBuffer[mergedBufferIndex++] = indexArray1[index1Order++];

        // Copy remaining from arr2
        if (index2Order < 1)
            mergedBuffer[mergedBufferIndex++] = index2;

        return SmallIndexSet.Create(mergedBuffer[..mergedBufferIndex]);
    }

    /// <summary>
    /// Computes the symmetric difference of two sets.
    /// </summary>
    /// <param name="indexSet1">The first set.</param>
    /// <param name="indexSet2">The second set.</param>
    /// <returns>The symmetric difference.</returns>
    public static SmallIndexSet Merge(SmallIndexSet indexSet1, SmallIndexSet indexSet2)
    {
        var indexArray1 = indexSet1.GetInternalIndexArray();
        var indexArray2 = indexSet2.GetInternalIndexArray();

        if (indexArray1.Length == 0)
            return indexSet2;

        if (indexArray2.Length == 0)
            return indexSet1;

        var count1 = indexArray1.Length;
        var count2 = indexArray2.Length;

        var index1Order = 0;
        var index2Order = 0;

        var index1 = indexArray1[0];
        var index2 = indexArray2[0];

        var mergedBufferIndex = 0;
        Span<int> mergedBuffer = stackalloc int[count1 + count2];

        while (index1Order < count1 && index2Order < count2)
        {
            if (index1 < index2) // Take value from first array, no swaps needed
            {
                index1Order++;

                mergedBuffer[mergedBufferIndex++] = index1;

                if (index1Order < count1) index1 = indexArray1[index1Order];
            }
            else if (index1 > index2) // Take value from second array, do swaps
            {
                index2Order++;

                mergedBuffer[mergedBufferIndex++] = index2;

                if (index2Order < count2) index2 = indexArray2[index2Order];
            }
            else // Found common integer, do swaps
            {
                index1Order++;
                index2Order++;

                if (index1Order < count1) index1 = indexArray1[index1Order];
                if (index2Order < count2) index2 = indexArray2[index2Order];
            }
        }

        // Copy remaining from arr1
        while (index1Order < count1)
            mergedBuffer[mergedBufferIndex++] = indexArray1[index1Order++];

        // Copy remaining from arr2
        while (index2Order < count2)
            mergedBuffer[mergedBufferIndex++] = indexArray2[index2Order++];

        return SmallIndexSet.Create(mergedBuffer[..mergedBufferIndex]);
    }


    /// <summary>
    /// Computes the difference of two sets: the indices of the first set absent from the second.
    /// </summary>
    /// <param name="indexSet1">The set to subtract from.</param>
    /// <param name="indexSet2">The set to subtract.</param>
    /// <returns>The difference.</returns>
    public static SmallIndexSet Difference(SmallIndexSet indexSet1, SmallIndexSet indexSet2)
    {
        var indexArray1 = indexSet1.GetInternalIndexArray();
        var indexArray2 = indexSet2.GetInternalIndexArray();

        if (indexArray1.Length == 0)
            return SmallIndexSet.EmptySet;

        if (indexArray2.Length == 0)
            return indexSet1;

        var count1 = indexArray1.Length;
        var count2 = indexArray2.Length;

        var index1Order = 0;
        var index2Order = 0;

        var index1 = indexArray1[0];
        var index2 = indexArray2[0];

        var mergedBufferIndex = 0;
        Span<int> mergedBuffer = stackalloc int[count1 + count2];

        while (index1Order < count1 && index2Order < count2)
        {
            if (index1 < index2) // Take value from first array, no swaps needed
            {
                index1Order++;

                mergedBuffer[mergedBufferIndex++] = index1;

                if (index1Order < count1) index1 = indexArray1[index1Order];
            }
            else if (index1 > index2) // Take value from second array, do swaps
            {
                index2Order++;

                if (index2Order < count2) index2 = indexArray2[index2Order];
            }
            else // Found common integer, do swaps
            {
                index1Order++;
                index2Order++;

                if (index1Order < count1) index1 = indexArray1[index1Order];
                if (index2Order < count2) index2 = indexArray2[index2Order];
            }
        }

        // Copy remaining from arr1
        while (index1Order < count1)
            mergedBuffer[mergedBufferIndex++] = indexArray1[index1Order++];

        return SmallIndexSet.Create(mergedBuffer[..mergedBufferIndex]);
    }


    /// <summary>
    /// Computes the number of adjacent swaps needed to sort the concatenation of a set
    /// with itself; equals n*(n-1)/2 for a set of n indices.
    /// </summary>
    /// <param name="indexSet1">The set.</param>
    /// <returns>The swap count.</returns>
    public static int CountSwapsWithSelf(SmallIndexSet indexSet1)
    {
        var indexArray1 = indexSet1.GetInternalIndexArray();

        if (indexArray1.Length == 0)
            return 0;

        var swapCount = 0;
        var count1 = indexArray1.Length;
        var index1Order = 0;

        while (index1Order < count1)
        {
            index1Order++;

            swapCount += count1 - index1Order;
        }

        return swapCount;
    }

    /// <summary>
    /// Computes the number of adjacent swaps needed to merge a set with a single index.
    /// </summary>
    /// <param name="indexSet1">The set.</param>
    /// <param name="index2">The index to merge with.</param>
    /// <returns>The swap count.</returns>
    public static int CountSwaps(SmallIndexSet indexSet1, int index2)
    {
        Debug.Assert(index2 >= 0);

        var indexArray1 = indexSet1.GetInternalIndexArray();

        if (indexArray1.Length == 0)
            return 0;

        var swapCount = 0;

        var count1 = indexArray1.Length;

        var index1Order = 0;
        var index2Order = 0;

        var index1 = indexArray1[0];

        while (index1Order < count1 && index2Order < 1)
        {
            if (index1 < index2) // Take value from first array, no swaps needed
            {
                index1Order++;

                if (index1Order < count1) index1 = indexArray1[index1Order];
            }
            else if (index1 > index2) // Take value from second array, do swaps
            {
                index2Order++;

                swapCount += count1 - index1Order;
            }
            else // Found common integer, do swaps
            {
                index1Order++;
                index2Order++;

                swapCount += count1 - index1Order;

                if (index1Order < count1) index1 = indexArray1[index1Order];
            }
        }

        return swapCount;
    }

    /// <summary>
    /// Computes the number of adjacent swaps needed to merge two sets,
    /// i.e. to sort the concatenation of both index sequences.
    /// </summary>
    /// <param name="indexSet1">The first set.</param>
    /// <param name="indexSet2">The second set.</param>
    /// <returns>The swap count.</returns>
    public static int CountSwaps(SmallIndexSet indexSet1, SmallIndexSet indexSet2)
    {
        var indexArray1 = indexSet1.GetInternalIndexArray();
        var indexArray2 = indexSet2.GetInternalIndexArray();

        if (indexArray1.Length == 0 || indexArray2.Length == 0)
            return 0;

        var swapCount = 0;

        var count1 = indexArray1.Length;
        var count2 = indexArray2.Length;

        var index1Order = 0;
        var index2Order = 0;

        var index1 = indexArray1[0];
        var index2 = indexArray2[0];

        while (index1Order < count1 && index2Order < count2)
        {
            if (index1 < index2) // Take value from first array, no swaps needed
            {
                index1Order++;

                if (index1Order < count1) index1 = indexArray1[index1Order];
            }
            else if (index1 > index2) // Take value from second array, do swaps
            {
                index2Order++;

                swapCount += count1 - index1Order;

                if (index2Order < count2) index2 = indexArray2[index2Order];
            }
            else // Found common integer, do swaps
            {
                index1Order++;
                index2Order++;

                swapCount += count1 - index1Order;

                if (index1Order < count1) index1 = indexArray1[index1Order];
                if (index2Order < count2) index2 = indexArray2[index2Order];
            }
        }

        return swapCount;
    }


    /// <summary>
    /// Fused merge of a set with a single index, computing the symmetric difference and
    /// the adjacent-swap count in a single pass.
    /// </summary>
    /// <param name="indexSet1">The set.</param>
    /// <param name="index2">The index to merge with.</param>
    /// <returns>The swap count and the merged set.</returns>
    public static (int swapCount, SmallIndexSet mergedSmallIndexSet) MergeCountSwaps(SmallIndexSet indexSet1, int index2)
    {
        Debug.Assert(index2 >= 0);

        var indexArray1 = indexSet1.GetInternalIndexArray();

        if (indexArray1.Length == 0)
            return (
                0,
                SmallIndexSet.Create(index2)
            );

        var swapCount = 0;

        var count1 = indexArray1.Length;

        var index1Order = 0;
        var index2Order = 0;

        var index1 = indexArray1[0];

        var mergedBufferIndex = 0;
        Span<int> mergedBuffer = stackalloc int[count1 + 1];

        while (index1Order < count1 && index2Order < 1)
        {
            if (index1 < index2) // Take value from first array, no swaps needed
            {
                index1Order++;

                mergedBuffer[mergedBufferIndex++] = index1;

                if (index1Order < count1) index1 = indexArray1[index1Order];
            }
            else if (index1 > index2) // Take value from second array, do swaps
            {
                index2Order++;

                mergedBuffer[mergedBufferIndex++] = index2;
                swapCount += count1 - index1Order;
            }
            else // Found common integer, do swaps
            {
                index1Order++;
                index2Order++;

                swapCount += count1 - index1Order;

                if (index1Order < count1) index1 = indexArray1[index1Order];
            }
        }

        // Copy remaining from arr1
        while (index1Order < count1)
            mergedBuffer[mergedBufferIndex++] = indexArray1[index1Order++];

        // Copy remaining from arr2
        if (index2Order < 1)
            mergedBuffer[mergedBufferIndex++] = index2;

        var mergedSmallIndexSet = SmallIndexSet.Create(mergedBuffer[..mergedBufferIndex]);

        return (swapCount, mergedSmallIndexSet);
    }

    /// <summary>
    /// Fused merge of two sets, computing the symmetric difference and the adjacent-swap
    /// count in a single pass.
    /// </summary>
    /// <param name="indexSet1">The first set.</param>
    /// <param name="indexSet2">The second set.</param>
    /// <returns>The swap count and the merged set.</returns>
    public static (int swapCount, SmallIndexSet mergedSmallIndexSet) MergeCountSwaps(SmallIndexSet indexSet1, SmallIndexSet indexSet2)
    {
        var indexArray1 = indexSet1.GetInternalIndexArray();
        var indexArray2 = indexSet2.GetInternalIndexArray();

        if (indexArray1.Length == 0)
            return (0, indexSet2);

        if (indexArray2.Length == 0)
            return (0, indexSet1);

        var swapCount = 0;

        var count1 = indexArray1.Length;
        var count2 = indexArray2.Length;

        var index1Order = 0;
        var index2Order = 0;

        var index1 = indexArray1[0];
        var index2 = indexArray2[0];

        var mergedBufferIndex = 0;
        Span<int> mergedBuffer = stackalloc int[count1 + count2];

        while (index1Order < count1 && index2Order < count2)
        {
            if (index1 < index2) // Take value from first array, no swaps needed
            {
                index1Order++;

                mergedBuffer[mergedBufferIndex++] = index1;

                if (index1Order < count1) index1 = indexArray1[index1Order];
            }
            else if (index1 > index2) // Take value from second array, do swaps
            {
                index2Order++;

                mergedBuffer[mergedBufferIndex++] = index2;
                swapCount += count1 - index1Order;

                if (index2Order < count2) index2 = indexArray2[index2Order];
            }
            else // Found common integer, do swaps
            {
                index1Order++;
                index2Order++;

                swapCount += count1 - index1Order;

                if (index1Order < count1) index1 = indexArray1[index1Order];
                if (index2Order < count2) index2 = indexArray2[index2Order];
            }
        }

        // Copy remaining from arr1
        while (index1Order < count1)
            mergedBuffer[mergedBufferIndex++] = indexArray1[index1Order++];

        // Copy remaining from arr2
        while (index2Order < count2)
            mergedBuffer[mergedBufferIndex++] = indexArray2[index2Order++];

        var mergedSmallIndexSet = SmallIndexSet.Create(mergedBuffer[..mergedBufferIndex]);

        return (swapCount, mergedSmallIndexSet);
    }


    /// <summary>
    /// Fused merge of a set with a single index that also tracks the common (intersection) indices.
    /// </summary>
    /// <param name="indexSet1">The set.</param>
    /// <param name="index2">The index to merge with.</param>
    /// <returns>The swap count, the merged set, and the common set.</returns>
    public static (int swapCount, SmallIndexSet mergedSmallIndexSet, SmallIndexSet commonSmallIndexSet) MergeCountSwapsTrackCommon(SmallIndexSet indexSet1, int index2)
    {
        Debug.Assert(index2 >= 0);

        var indexArray1 = indexSet1.GetInternalIndexArray();

        if (indexArray1.Length == 0)
            return (
                0,
                SmallIndexSet.Create(index2),
                SmallIndexSet.EmptySet
            );

        var swapCount = 0;

        var count1 = indexArray1.Length;

        var index1Order = 0;
        var index2Order = 0;

        var index1 = indexArray1[0];

        var mergedBufferIndex = 0;
        Span<int> mergedBuffer = stackalloc int[count1 + 1];

        var common = false;

        while (index1Order < count1 && index2Order < 1)
        {
            if (index1 < index2) // Take value from first array, no swaps needed
            {
                index1Order++;

                mergedBuffer[mergedBufferIndex++] = index1;

                if (index1Order < count1) index1 = indexArray1[index1Order];
            }
            else if (index1 > index2) // Take value from second array, do swaps
            {
                index2Order++;

                mergedBuffer[mergedBufferIndex++] = index2;
                swapCount += count1 - index1Order;
            }
            else // Found common integer, do swaps
            {
                index1Order++;
                index2Order++;

                common = true;
                swapCount += count1 - index1Order;

                if (index1Order < count1) index1 = indexArray1[index1Order];
            }
        }

        // Copy remaining from arr1
        while (index1Order < count1)
            mergedBuffer[mergedBufferIndex++] = indexArray1[index1Order++];

        // Copy remaining from arr2
        if (index2Order < 1)
            mergedBuffer[mergedBufferIndex++] = index2;

        var mergedSmallIndexSet = SmallIndexSet.Create(mergedBuffer[..mergedBufferIndex]);
        var commonSmallIndexSet = common ? SmallIndexSet.Create(index2) : SmallIndexSet.EmptySet;

        return (swapCount, mergedSmallIndexSet, commonSmallIndexSet);
    }

    /// <summary>
    /// Fused merge of two sets that also tracks the common (intersection) indices.
    /// </summary>
    /// <param name="indexSet1">The first set.</param>
    /// <param name="indexSet2">The second set.</param>
    /// <returns>The swap count, the merged set, and the common set.</returns>
    public static (int swapCount, SmallIndexSet mergedSmallIndexSet, SmallIndexSet commonSmallIndexSet) MergeCountSwapsTrackCommon(SmallIndexSet indexSet1, SmallIndexSet indexSet2)
    {
        var indexArray1 = indexSet1.GetInternalIndexArray();
        var indexArray2 = indexSet2.GetInternalIndexArray();

        if (indexArray1.Length == 0)
            return (0, indexSet2, SmallIndexSet.EmptySet);

        if (indexArray2.Length == 0)
            return (0, indexSet1, SmallIndexSet.EmptySet);

        var swapCount = 0;

        var count1 = indexArray1.Length;
        var count2 = indexArray2.Length;

        var index1Order = 0;
        var index2Order = 0;

        var index1 = indexArray1[0];
        var index2 = indexArray2[0];

        var mergedBufferIndex = 0;
        Span<int> mergedBuffer = stackalloc int[count1 + count2];

        var commonBufferIndex = 0;
        Span<int> commonBuffer = stackalloc int[Math.Min(count1, count2)];

        while (index1Order < count1 && index2Order < count2)
        {
            if (index1 < index2) // Take value from first array, no swaps needed
            {
                index1Order++;

                mergedBuffer[mergedBufferIndex++] = index1;

                if (index1Order < count1) index1 = indexArray1[index1Order];
            }
            else if (index1 > index2) // Take value from second array, do swaps
            {
                index2Order++;

                mergedBuffer[mergedBufferIndex++] = index2;
                swapCount += count1 - index1Order;

                if (index2Order < count2) index2 = indexArray2[index2Order];
            }
            else // Found common integer, do swaps
            {
                index1Order++;
                index2Order++;

                commonBuffer[commonBufferIndex++] = index1;
                swapCount += count1 - index1Order;

                if (index1Order < count1) index1 = indexArray1[index1Order];
                if (index2Order < count2) index2 = indexArray2[index2Order];
            }
        }

        // Copy remaining from arr1
        while (index1Order < count1)
            mergedBuffer[mergedBufferIndex++] = indexArray1[index1Order++];

        // Copy remaining from arr2
        while (index2Order < count2)
            mergedBuffer[mergedBufferIndex++] = indexArray2[index2Order++];

        var mergedSmallIndexSet = SmallIndexSet.Create(mergedBuffer[..mergedBufferIndex]);
        var commonSmallIndexSet = SmallIndexSet.Create(commonBuffer[..commonBufferIndex]);

        return (swapCount, mergedSmallIndexSet, commonSmallIndexSet);
    }


}