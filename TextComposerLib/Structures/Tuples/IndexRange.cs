using System.Collections;
using System.Runtime.CompilerServices;

namespace TextComposerLib.Structures.Tuples;

/// <summary>
/// A sealed record representing the inclusive integer index range [Index1, Index2].
/// It implements <see cref="IReadOnlyList{Int32}"/> where this[index] = Index1 + index
/// and Count = Index2 - Index1 + 1; the count may be zero or negative when Index1 &gt; Index2,
/// in which case the range is invalid and enumerates no items.
/// </summary>
public sealed record IndexRange : 
    IReadOnlyList<int>
{
    /// <summary>
    /// The first (inclusive) index of the range.
    /// </summary>
    public int Index1 { get; private set; }

    /// <summary>
    /// The second (inclusive) index of the range.
    /// </summary>
    public int Index2 { get; private set; }

    /// <summary>
    /// The number of items in the range, computed as Index2 - Index1 + 1.
    /// This may be zero or negative when the range is invalid.
    /// </summary>
    public int Count { get; private set; }

    /// <summary>
    /// Gets the integer at the given zero-based position, that is Index1 + index.
    /// </summary>
    /// <param name="index">The zero-based position; must be in [0, Count).</param>
    /// <exception cref="IndexOutOfRangeException">Thrown when the position is outside [0, Count).</exception>
    public int this[int index] 
        => index >= 0 && index < Count
            ? Index1 + index
            : throw new IndexOutOfRangeException();

    /// <summary>
    /// True when the range contains at least one index (Count &gt; 0).
    /// </summary>
    public bool IsValid 
        => Count > 0;

    /// <summary>
    /// True when the range is valid and its count is even; false for an invalid range.
    /// </summary>
    public bool IsCountEven 
        => Count > 0 && (Count & 1) == 0;

    /// <summary>
    /// True when the range is valid and its count is odd; false for an invalid range.
    /// </summary>
    public bool IsCountOdd 
        => Count > 0 && (Count & 1) != 0;


    /// <summary>
    /// Initializes the range [0, index2].
    /// </summary>
    /// <param name="index2">The second (inclusive) index of the range.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IndexRange(int index2)
    {
        Index1 = 0;
        Index2 = index2;

        Count = Index2 - Index1 + 1;
    }

    /// <summary>
    /// Initializes the range [index1, index2].
    /// </summary>
    /// <param name="index1">The first (inclusive) index of the range.</param>
    /// <param name="index2">The second (inclusive) index of the range.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IndexRange(int index1, int index2)
    {
        Index1 = index1;
        Index2 = index2;

        Count = Index2 - Index1 + 1;
    }


    /// <summary>
    /// Selects the items of <paramref name="itemList"/> at positions Index1 through Index2 (inclusive).
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="itemList">The list to select items from.</param>
    /// <returns>The items itemList[Index1..Index2].</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<T> GetItems<T>(IReadOnlyList<T> itemList)
    {
        for (var i = Index1; i <= Index2; i++)
            yield return itemList[i];
    }

    /// <summary>
    /// Increases the first index of the range by one and recomputes the count.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void IncreaseIndex1()
    {
        Index1++;
        Count = Index2 - Index1 + 1;
    }

    /// <summary>
    /// Increases the second index of the range by one and recomputes the count.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void IncreaseIndex2()
    {
        Index2++;
        Count = Index2 - Index1 + 1;
    }

    /// <summary>
    /// Decreases the first index of the range by one and recomputes the count.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void DecreaseIndex1()
    {
        Index1--;
        Count = Index2 - Index1 + 1;
    }

    /// <summary>
    /// Decreases the second index of the range by one and recomputes the count.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void DecreaseIndex2()
    {
        Index2--;
        Count = Index2 - Index1 + 1;
    }

    /// <summary>
    /// Enumerates the integers Index1 through Index2; an invalid range enumerates no items.
    /// </summary>
    /// <returns>An enumerator over the indices of the range.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerator<int> GetEnumerator()
    {
        return IsValid
            ? Enumerable.Range(Index1, Count).GetEnumerator()
            : Enumerable.Empty<int>().GetEnumerator();
    }

    /// <summary>
    /// Returns a non-generic enumerator over the indices of the range.
    /// </summary>
    /// <returns>An enumerator over the indices of the range.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    /// <summary>
    /// Returns a text representation of the range.
    /// </summary>
    /// <returns>The string "[Index1, Index2] : Count", suffixed with " (Invalid)" when the range is invalid.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override string ToString()
    {
        var invalidText = IsValid ? string.Empty : " (Invalid)";

        return $"[{Index1}, {Index2}] : {Count}{invalidText}";
    }
}