using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace TextComposerLib.Structures.Tuples;

/// <summary>
/// A readonly pair of non-negative integer indices. Comparison and equality are
/// lexicographic on (Index1, Index2).
/// </summary>
public readonly struct IndexPair :
    IPair<int>,
    IEquatable<IPair<int>>,
    IEquatable<IndexPair>,
    IComparable<IPair<int>>,
    IComparable<IndexPair>
{
    /// <summary>
    /// The first index of the pair.
    /// </summary>
    public int Index1 { get; }

    /// <summary>
    /// The second index of the pair.
    /// </summary>
    public int Index2 { get; }

    /// <summary>
    /// Alias of <see cref="Index1"/>; the first item of the pair.
    /// </summary>
    public int Item1
        => Index1;

    /// <summary>
    /// Alias of <see cref="Index2"/>; the second item of the pair.
    /// </summary>
    public int Item2
        => Index2;

    /// <summary>
    /// True when both indices of the pair are equal.
    /// </summary>
    public bool IsSymmetric 
        => Index1 == Index2;


    /// <summary>
    /// Initializes a symmetric index pair where both indices equal <paramref name="index1"/>.
    /// </summary>
    /// <param name="index1">The value of both indices; must be non-negative.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IndexPair(int index1)
    {
        Debug.Assert(index1 >= 0);

        Index1 = index1;
        Index2 = index1;
    }

    /// <summary>
    /// Initializes an index pair from its two indices.
    /// </summary>
    /// <param name="index1">The first index; must be non-negative.</param>
    /// <param name="index2">The second index; must be non-negative.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IndexPair(int index1, int index2)
    {
        Debug.Assert(index1 >= 0 && index2 >= 0);

        Index1 = index1;
        Index2 = index2;
    }

    /// <summary>
    /// Initializes an index pair from the items of the given pair.
    /// </summary>
    /// <param name="pair">The source pair; both items must be non-negative.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IndexPair(IPair<int> pair)
    {
        Debug.Assert(pair is { Item1: >= 0, Item2: >= 0 });

        Index1 = pair.Item1;
        Index2 = pair.Item2;
    }


    /// <summary>
    /// Returns the transposed pair (Index2, Index1).
    /// </summary>
    /// <returns>The pair with its two indices swapped.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IndexPair Transpose()
    {
        return new IndexPair(Index2, Index1);
    }


    /// <summary>
    /// Deconstructs this pair into its two indices.
    /// </summary>
    /// <param name="index1">Receives the first index.</param>
    /// <param name="index2">Receives the second index.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Deconstruct(out int index1, out int index2)
    {
        index1 = Index1;
        index2 = Index2;
    }

    /// <summary>
    /// Indicates whether this pair has the same indices as <paramref name="other"/>.
    /// </summary>
    /// <param name="other">The other pair.</param>
    /// <returns>True if both indices are equal.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(IndexPair other)
    {
        return Index1 == other.Index1 && Index2 == other.Index2;
    }

    /// <summary>
    /// Indicates whether this pair has the same items as <paramref name="other"/>.
    /// </summary>
    /// <param name="other">The other pair, or null.</param>
    /// <returns>True if <paramref name="other"/> is non-null and both items are equal.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(IPair<int>? other)
    {
        if (ReferenceEquals(other, null)) return false;

        return Index1 == other.Item1 && Index2 == other.Item2;
    }

    /// <summary>
    /// Indicates whether <paramref name="obj"/> is an IndexPair or IPair&lt;int&gt; with the same indices.
    /// </summary>
    /// <param name="obj">The object to compare against.</param>
    /// <returns>True if the object is an equal index pair.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(object? obj)
    {
        return obj is IndexPair other && Equals(other) ||
               obj is IPair<int> other1 && Equals(other1);
    }

    /// <summary>
    /// Returns a hash code computed from the two indices.
    /// </summary>
    /// <returns>The hash code of this pair.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetHashCode()
    {
        return HashCode.Combine(Index1, Index2);
    }

    /// <summary>
    /// Compares this pair with <paramref name="other"/> lexicographically on (Index1, Index2).
    /// </summary>
    /// <param name="other">The other pair; must not be null.</param>
    /// <returns>A negative value, zero, or a positive value as this pair is before, equal to, or after the other.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(IPair<int>? other)
    {
        Debug.Assert(other != null, nameof(other) + " != null");

        var item1Comparison = Index1.CompareTo(other.Item1);
        if (item1Comparison != 0) return item1Comparison;
        return Index2.CompareTo(other.Item2);
    }

    /// <summary>
    /// Compares this pair with <paramref name="other"/> lexicographically on (Index1, Index2).
    /// </summary>
    /// <param name="other">The other pair.</param>
    /// <returns>A negative value, zero, or a positive value as this pair is before, equal to, or after the other.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(IndexPair other)
    {
        var item1Comparison = Index1.CompareTo(other.Item1);
        if (item1Comparison != 0) return item1Comparison;
        return Index2.CompareTo(other.Item2);
    }

    /// <summary>
    /// Returns a text representation of the form "&lt;i1, i2&gt;".
    /// </summary>
    /// <returns>The string "&lt;Index1, Index2&gt;".</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override string ToString()
    {
        return $"<{Index1}, {Index2}>";
    }
}