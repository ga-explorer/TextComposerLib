using System.Runtime.CompilerServices;

namespace TextComposerLib.Structures.Tuples;

/// <summary>
/// An immutable record pair of 32-bit integers with value equality and
/// lexicographic comparison on (Item1, Item2).
/// </summary>
public sealed record Int32Pair : 
    IPair<int>,
    IComparable<Int32Pair>
{
    /// <summary>
    /// The first item of the pair.
    /// </summary>
    public int Item1 { get; }

    /// <summary>
    /// The second item of the pair.
    /// </summary>
    public int Item2 { get; }


    /// <summary>
    /// Initializes a pair from its two items.
    /// </summary>
    /// <param name="item1">The first item.</param>
    /// <param name="item2">The second item.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Int32Pair(int item1, int item2)
    {
        Item1 = item1;
        Item2 = item2;
    }

    /// <summary>
    /// Initializes a pair from the items of the given pair.
    /// </summary>
    /// <param name="pair">The source pair.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Int32Pair(IPair<int> pair)
    {
        Item1 = pair.Item1;
        Item2 = pair.Item2;
    }


    /// <summary>
    /// Deconstructs this pair into its two items.
    /// </summary>
    /// <param name="item1">Receives the first item.</param>
    /// <param name="item2">Receives the second item.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Deconstruct(out int item1, out int item2)
    {
        item1 = Item1;
        item2 = Item2;
    }

    /// <summary>
    /// Compares this pair with <paramref name="other"/> lexicographically on (Item1, Item2).
    /// </summary>
    /// <param name="other">The other pair.</param>
    /// <returns>A negative value, zero, or a positive value as this pair is before, equal to, or after the other.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(Int32Pair? other)
    {
        if (ReferenceEquals(this, other)) return 0;
        if (other is null) return 1;
        var item1Comparison = Item1.CompareTo(other.Item1);
        if (item1Comparison != 0) return item1Comparison;
        return Item2.CompareTo(other.Item2);
    }

    /// <summary>
    /// Returns a text representation of the pair.
    /// </summary>
    /// <returns>The string "(Item1, Item2)".</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override string ToString()
    {
        return $"({Item1}, {Item2})";
    }
}