using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using TextComposerLib.Structures.Tuples;

namespace TextComposerLib.Structures.Combinations;

/// <summary>
/// General utilities for computing Combinations of the form C(n, 2)
/// </summary>
public static class BinaryCombinationsUtilsUInt64
{
    /// <summary>
    /// The largest combinadic index that can be converted without overflowing
    /// the internal computation <c>1UL + 8UL * index</c>.
    /// </summary>
    private const ulong MaxCombinadicIndex = (ulong.MaxValue - 1UL) / 8UL;


    /// <summary>
    /// Converts a C(n, 2) combinadic index into the pair (n1, n2), n1 &lt; n2,
    /// such that index = n1 + n2*(n2-1)/2.
    /// </summary>
    /// <param name="index">The combinadic index.</param>
    /// <returns>The pair (n1, n2).</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when index exceeds (ulong.MaxValue - 1) / 8.
    /// </exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Pair<ulong> IndexToCombinadic(ulong index)
    {
        if (index > MaxCombinadicIndex)
            throw new ArgumentOutOfRangeException(nameof(index), index, "Combinadic index is too large.");

        var n2 = (ulong)(0.5d * (1d + Math.Sqrt(1UL + 8UL * index)));
        var n1 = index - ((n2 * (n2 - 1UL)) >> 1);

        return new Pair<ulong>(n1, n2);
    }

    /// <summary>
    /// Converts a C(n, 2) combinadic index into a 64-bit pattern with exactly two set bits,
    /// at positions n1 and n2.
    /// </summary>
    /// <param name="index">The combinadic index.</param>
    /// <returns>The two-bit combinadic pattern.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when index exceeds (ulong.MaxValue - 1) / 8.
    /// </exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ulong IndexToCombinadicPattern(ulong index)
    {
        if (index > MaxCombinadicIndex)
            throw new ArgumentOutOfRangeException(nameof(index), index, "Combinadic index is too large.");

        var n2 = (ulong)(0.5d * (1d + Math.Sqrt(1UL + 8UL * index)));
        var n1 = index - ((n2 * (n2 - 1UL)) >> 1);

        return (1UL << (int)n1) | (1UL << (int)n2);
    }

    /// <summary>
    /// Converts a combinadic pair back into its index
    /// (the inverse of <see cref="IndexToCombinadic"/>).
    /// </summary>
    /// <param name="combinadic">The pair (n1, n2) with n1 &lt; n2.</param>
    /// <returns>The combinadic index.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ulong CombinadicToIndex(Pair<ulong> combinadic)
    {
        var (n1, n2) = combinadic;

        Debug.Assert(n1 < n2);

        return n1 + ((n2 * (n2 - 1UL)) >> 1);
    }

    /// <summary>
    /// Converts two indices into their C(n, 2) combinadic index.
    /// </summary>
    /// <param name="i1">The smaller index.</param>
    /// <param name="i2">The larger index.</param>
    /// <returns>The combinadic index.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ulong CombinadicToIndex(int i1, int i2)
    {
        Debug.Assert(i1 >= 0 && i1 < i2);

        var n1 = (ulong)i1;
        var n2 = (ulong)i2;
            
        return n1 + ((n2 * (n2 - 1UL)) >> 1);
    }

    /// <summary>
    /// Converts two indices into their C(n, 2) combinadic index.
    /// </summary>
    /// <param name="n1">The smaller index.</param>
    /// <param name="n2">The larger index.</param>
    /// <returns>The combinadic index.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ulong CombinadicToIndex(ulong n1, ulong n2)
    {
        Debug.Assert(n1 < n2);

        return n1 + ((n2 * (n2 - 1UL)) >> 1);
    }

    /// <summary>
    /// Converts a two-bit combinadic pattern back into its combinadic index
    /// (the inverse of <see cref="IndexToCombinadicPattern"/>).
    /// </summary>
    /// <param name="pattern">A pattern with exactly two set bits.</param>
    /// <returns>The combinadic index.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ulong CombinadicPatternToIndex(ulong pattern)
    {
        var n2 = (ulong)BitOperations.Log2(pattern);
        var n1 = (ulong)BitOperations.Log2(pattern - (1UL << (int)n2));

        return n1 + ((n2 * (n2 - 1UL)) >> 1);
    }
}