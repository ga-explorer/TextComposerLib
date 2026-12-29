using System.Collections;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TextComposerLib.Structures.BitManipulation;
using TextComposerLib.Structures.Combinations;
using TextComposerLib.Structures.Tuples;

namespace TextComposerLib.Structures.IndexSets;

/// <summary>
/// Represents an ordered set of at most 7 distinct, non-negative integer indices,
/// stored internally as a bit-packed <see cref="ulong"/>. Used to denote basis blades
/// in geometric algebra computations where the blade grade is known to be small.
/// All operations preserve the canonical ascending order of the indices.
/// </summary>
public readonly struct SmallIndexSet :
    IReadOnlyList<int>,
    IEquatable<SmallIndexSet>,
    IComparable<SmallIndexSet>
{
    /// <summary>
    /// The canonical empty set, also interpreted as the scalar identity blade.
    /// </summary>
    public static SmallIndexSet EmptySet { get; }
        = new SmallIndexSet();



    /// <summary>
    /// Creates a small index set containing the single given index.
    /// </summary>
    /// <param name="index1">The 1st index.</param>
    /// <returns>The created index set.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when any index is negative or the indices are not strictly ascending.
    /// </exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet Create(int index1)
    {
        if (index1 < 0)
            throw new InvalidOperationException();

        return new SmallIndexSet(index1);
    }

    /// <summary>
    /// Creates a small index set containing the two given indices.
    /// </summary>
    /// <param name="index1">The 1st index.</param>
    /// <param name="index2">The 2nd index.</param>
    /// <returns>The created index set.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when any index is negative or the indices are not strictly ascending.
    /// </exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet Create(int index1, int index2)
    {
        if (index1 < 0 || index2 <= index1)
            throw new InvalidOperationException();

        return new SmallIndexSet(index1, index2);
    }

    /// <summary>
    /// Creates a small index set containing the three given indices.
    /// </summary>
    /// <param name="index1">The 1st index.</param>
    /// <param name="index2">The 2nd index.</param>
    /// <param name="index3">The 3rd index.</param>
    /// <returns>The created index set.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when any index is negative or the indices are not strictly ascending.
    /// </exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet Create(int index1, int index2, int index3)
    {
        if (index1 < 0 || index2 <= index1 || index3 <= index2)
            throw new InvalidOperationException();

        return new SmallIndexSet(index1, index2, index3);
    }

    /// <summary>
    /// Creates a small index set containing the four given indices.
    /// </summary>
    /// <param name="index1">The 1st index.</param>
    /// <param name="index2">The 2nd index.</param>
    /// <param name="index3">The 3rd index.</param>
    /// <param name="index4">The 4th index.</param>
    /// <returns>The created index set.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when any index is negative or the indices are not strictly ascending.
    /// </exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet Create(int index1, int index2, int index3, int index4)
    {
        if (index1 < 0 || index2 <= index1 || index3 <= index2 || index4 <= index3)
            throw new InvalidOperationException();

        return new SmallIndexSet(index1, index2, index3, index4);
    }

    /// <summary>
    /// Creates a small index set containing the five given indices.
    /// </summary>
    /// <param name="index1">The 1st index.</param>
    /// <param name="index2">The 2nd index.</param>
    /// <param name="index3">The 3rd index.</param>
    /// <param name="index4">The 4th index.</param>
    /// <param name="index5">The 5th index.</param>
    /// <returns>The created index set.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when any index is negative or the indices are not strictly ascending.
    /// </exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet Create(int index1, int index2, int index3, int index4, int index5)
    {
        if (index1 < 0 || index2 <= index1 || index3 <= index2 || index4 <= index3 || index5 <= index4)
            throw new InvalidOperationException();

        return new SmallIndexSet(index1, index2, index3, index4, index5);
    }

    /// <summary>
    /// Creates a small index set containing the six given indices.
    /// </summary>
    /// <param name="index1">The 1st index.</param>
    /// <param name="index2">The 2nd index.</param>
    /// <param name="index3">The 3rd index.</param>
    /// <param name="index4">The 4th index.</param>
    /// <param name="index5">The 5th index.</param>
    /// <param name="index6">The 6th index.</param>
    /// <returns>The created index set.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when any index is negative or the indices are not strictly ascending.
    /// </exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet Create(int index1, int index2, int index3, int index4, int index5, int index6)
    {
        if (index1 < 0 || index2 <= index1 || index3 <= index2 || index4 <= index3 || index5 <= index4 || index6 <= index5)
            throw new InvalidOperationException();

        return new SmallIndexSet(index1, index2, index3, index4, index5, index6);
    }

    /// <summary>
    /// Creates a small index set containing the seven given indices.
    /// </summary>
    /// <param name="index1">The 1st index.</param>
    /// <param name="index2">The 2nd index.</param>
    /// <param name="index3">The 3rd index.</param>
    /// <param name="index4">The 4th index.</param>
    /// <param name="index5">The 5th index.</param>
    /// <param name="index6">The 6th index.</param>
    /// <param name="index7">The 7th index.</param>
    /// <returns>The created index set.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when any index is negative or the indices are not strictly ascending.
    /// </exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet Create(int index1, int index2, int index3, int index4, int index5, int index6, int index7)
    {
        if (index1 < 0 || index2 <= index1 || index3 <= index2 || index4 <= index3 || index5 <= index4 || index6 <= index5 || index7 <= index6)
            throw new InvalidOperationException();

        return new SmallIndexSet(index1, index2, index3, index4, index5, index6, index7);
    }

    /// <summary>
    /// Creates a small index set from an array of at most 7 indices.
    /// An empty array yields the empty set.
    /// </summary>
    /// <param name="indexArray">The indices; must be non-negative and strictly ascending.</param>
    /// <returns>The created index set.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when any index is negative or the indices are not strictly ascending.
    /// </exception>
    /// <exception cref="NotSupportedException">Thrown when more than 7 indices are given.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet Create(params int[] indexArray)
    {
        if (indexArray.Length == 0)
            return EmptySet;

        if (indexArray[0] < 0)
            throw new InvalidOperationException("Indices must be non-negative and given in strict ascending order.");

        for (var i = 1; i < indexArray.Length; i++)
            if (indexArray[i] <= indexArray[i - 1])
                throw new InvalidOperationException("Indices must be non-negative and given in strict ascending order.");

        return indexArray.Length switch
        {
            0 => EmptySet,
            1 => new SmallIndexSet(indexArray[0]),
            2 => new SmallIndexSet(indexArray[0], indexArray[1]),
            3 => new SmallIndexSet(indexArray[0], indexArray[1], indexArray[2]),
            4 => new SmallIndexSet(indexArray[0], indexArray[1], indexArray[2], indexArray[3]),
            5 => new SmallIndexSet(indexArray[0], indexArray[1], indexArray[2], indexArray[3], indexArray[4]),
            6 => new SmallIndexSet(indexArray[0], indexArray[1], indexArray[2], indexArray[3], indexArray[4], indexArray[5]),
            7 => new SmallIndexSet(indexArray[0], indexArray[1], indexArray[2], indexArray[3], indexArray[4], indexArray[5], indexArray[6]),
            _ => throw new NotSupportedException()
        };
    }

    /// <summary>
    /// Creates a small index set from an array of at most 7 indices.
    /// An empty array yields the empty set.
    /// </summary>
    /// <param name="indexArray">The indices; must be non-negative and strictly ascending.</param>
    /// <returns>The created index set.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when any index is negative or the indices are not strictly ascending.
    /// </exception>
    /// <exception cref="NotSupportedException">Thrown when more than 7 indices are given.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet Create(Span<int> indexArray)
    {
        if (indexArray.Length == 0)
            return EmptySet;

        if (indexArray[0] < 0)
            throw new InvalidOperationException("Indices must be non-negative and given in strict ascending order.");

        for (var i = 1; i < indexArray.Length; i++)
            if (indexArray[i] <= indexArray[i - 1])
                throw new InvalidOperationException("Indices must be non-negative and given in strict ascending order.");

        return indexArray.Length switch
        {
            0 => EmptySet,
            1 => new SmallIndexSet(indexArray[0]),
            2 => new SmallIndexSet(indexArray[0], indexArray[1]),
            3 => new SmallIndexSet(indexArray[0], indexArray[1], indexArray[2]),
            4 => new SmallIndexSet(indexArray[0], indexArray[1], indexArray[2], indexArray[3]),
            5 => new SmallIndexSet(indexArray[0], indexArray[1], indexArray[2], indexArray[3], indexArray[4]),
            6 => new SmallIndexSet(indexArray[0], indexArray[1], indexArray[2], indexArray[3], indexArray[4], indexArray[5]),
            7 => new SmallIndexSet(indexArray[0], indexArray[1], indexArray[2], indexArray[3], indexArray[4], indexArray[5], indexArray[6]),
            _ => throw new NotSupportedException()
        };
    }

    /// <summary>
    /// Creates a small index set from an array of at most 7 indices.
    /// An empty array yields the empty set.
    /// </summary>
    /// <param name="indexArray">The indices; must be non-negative and strictly ascending.</param>
    /// <returns>The created index set.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when any index is negative or the indices are not strictly ascending.
    /// </exception>
    /// <exception cref="NotSupportedException">Thrown when more than 7 indices are given.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet Create(ReadOnlySpan<int> indexArray)
    {
        if (indexArray.Length == 0)
            return EmptySet;

        if (indexArray[0] < 0)
            throw new InvalidOperationException("Indices must be non-negative and given in strict ascending order.");

        for (var i = 1; i < indexArray.Length; i++)
            if (indexArray[i] <= indexArray[i - 1])
                throw new InvalidOperationException("Indices must be non-negative and given in strict ascending order.");

        return indexArray.Length switch
        {
            0 => EmptySet,
            1 => new SmallIndexSet(indexArray[0]),
            2 => new SmallIndexSet(indexArray[0], indexArray[1]),
            3 => new SmallIndexSet(indexArray[0], indexArray[1], indexArray[2]),
            4 => new SmallIndexSet(indexArray[0], indexArray[1], indexArray[2], indexArray[3]),
            5 => new SmallIndexSet(indexArray[0], indexArray[1], indexArray[2], indexArray[3], indexArray[4]),
            6 => new SmallIndexSet(indexArray[0], indexArray[1], indexArray[2], indexArray[3], indexArray[4], indexArray[5]),
            7 => new SmallIndexSet(indexArray[0], indexArray[1], indexArray[2], indexArray[3], indexArray[4], indexArray[5], indexArray[6]),
            _ => throw new NotSupportedException()
        };
    }

    /// <summary>
    /// Creates a small index set from a sequence of indices. When
    /// <paramref name="assumeOrderedDistinct"/> is <c>false</c>, the items are
    /// de-duplicated and sorted before construction.
    /// </summary>
    /// <param name="indexArray">The sequence of indices.</param>
    /// <param name="assumeOrderedDistinct">If true, the caller asserts the items are distinct and sorted.</param>
    /// <returns>The created index set.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet Create(IReadOnlyList<int> indexArray, bool assumeOrderedDistinct)
    {
        return Create(
            assumeOrderedDistinct
                ? indexArray.ToArray()
                : indexArray.Distinct().OrderBy(i => i).ToArray()
        );
    }

    /// <summary>
    /// Creates a small index set from a sequence of indices. When
    /// <paramref name="assumeOrderedDistinct"/> is <c>false</c>, the items are
    /// de-duplicated and sorted before construction.
    /// </summary>
    /// <param name="indexArray">The sequence of indices.</param>
    /// <param name="assumeOrderedDistinct">If true, the caller asserts the items are distinct and sorted.</param>
    /// <returns>The created index set.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet Create(IEnumerable<int> indexArray, bool assumeOrderedDistinct)
    {
        return Create(
            assumeOrderedDistinct
                ? indexArray.ToArray()
                : indexArray.Distinct().OrderBy(i => i).ToArray()
        );
    }

    /// <summary>
    /// Creates a dense index set <c>{0, 1, ..., count-1}</c>.
    /// </summary>
    /// <param name="count">The number of indices; must be between 0 and 7.</param>
    /// <returns>The dense index set.</returns>
    /// <exception cref="NotSupportedException">Thrown when count is greater than 7.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet CreateDense(int count)
    {
        return count switch
        {
            0 => EmptySet,
            1 => new SmallIndexSet(0),
            2 => new SmallIndexSet(0, 1),
            3 => new SmallIndexSet(0, 1, 2),
            4 => new SmallIndexSet(0, 1, 2, 3),
            5 => new SmallIndexSet(0, 1, 2, 3, 4),
            6 => new SmallIndexSet(0, 1, 2, 3, 4, 5),
            7 => new SmallIndexSet(0, 1, 2, 3, 4, 5, 6),
            _ => throw new NotSupportedException()
        };
    }

    /// <summary>
    /// Creates a dense index set <c>{firstIndex, ..., firstIndex + count - 1}</c>.
    /// </summary>
    /// <param name="firstIndex">The smallest index; must be non-negative.</param>
    /// <param name="count">The number of indices; must be between 0 and 7.</param>
    /// <returns>The dense index set.</returns>
    /// <exception cref="InvalidOperationException">Thrown when firstIndex is negative.</exception>
    /// <exception cref="NotSupportedException">Thrown when count is greater than 7.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet CreateDense(int firstIndex, int count)
    {
        if (firstIndex < 0)
            throw new InvalidOperationException();

        return count switch
        {
            0 => EmptySet,
            1 => new SmallIndexSet(firstIndex),
            2 => new SmallIndexSet(firstIndex, firstIndex + 1),
            3 => new SmallIndexSet(firstIndex, firstIndex + 1, firstIndex + 2),
            4 => new SmallIndexSet(firstIndex, firstIndex + 1, firstIndex + 2, firstIndex + 3),
            5 => new SmallIndexSet(firstIndex, firstIndex + 1, firstIndex + 2, firstIndex + 3, firstIndex + 4),
            6 => new SmallIndexSet(firstIndex, firstIndex + 1, firstIndex + 2, firstIndex + 3, firstIndex + 4, firstIndex + 5),
            7 => new SmallIndexSet(firstIndex, firstIndex + 1, firstIndex + 2, firstIndex + 3, firstIndex + 4, firstIndex + 5, firstIndex + 6),
            _ => throw new InvalidOperationException()
        };
    }

    /// <summary>
    /// Creates an index set from a 32-bit bit pattern: set bit <c>i</c> means index <c>i</c> is in the set.
    /// A zero pattern yields the empty set.
    /// </summary>
    /// <param name="bitPattern">The bit pattern.</param>
    /// <returns>The corresponding index set.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet CreateFromUInt32Pattern(uint bitPattern)
    {
        return bitPattern == 0
            ? EmptySet
            : Create(bitPattern.PatternToPositions().ToArray());
    }

    /// <summary>
    /// Creates an index set from a 64-bit bit pattern: set bit <c>i</c> means index <c>i</c> is in the set.
    /// A zero pattern yields the empty set.
    /// </summary>
    /// <param name="bitPattern">The bit pattern.</param>
    /// <returns>The corresponding index set.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet CreateFromUInt64Pattern(ulong bitPattern)
    {
        return bitPattern == 0
            ? EmptySet
            : Create(bitPattern.GetSetBitPositionsAsArray());
    }

    /// <summary>
    /// Encodes a non-negative integer as a combinadic with the given number of digits
    /// and returns the corresponding index set (the inverse of
    /// <see cref="DecodeCombinadicToUInt64"/>).
    /// </summary>
    /// <param name="intValue">The integer to encode; must be non-negative.</param>
    /// <param name="digitsCount">The number of combinadic digits.</param>
    /// <returns>The corresponding index set.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet EncodeUInt64AsCombinadic(int intValue, int digitsCount)
    {
        return Create(
            ((ulong)intValue).IndexToCombinadic(digitsCount),
            false
        );
    }

    /// <summary>
    /// Encodes a 64-bit integer as a combinadic with the given number of digits
    /// and returns the corresponding index set.
    /// </summary>
    /// <param name="intValue">The integer to encode.</param>
    /// <param name="digitsCount">The number of combinadic digits.</param>
    /// <returns>The corresponding index set.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet EncodeUInt64AsCombinadic(ulong intValue, int digitsCount)
    {
        return Create(
            intValue.IndexToCombinadic(digitsCount),
            false
        );
    }


    /// <summary>
    /// Explicit conversion to a signed 32-bit bit pattern; valid only when every index is &lt; 31.
    /// Returns 0 for the empty set.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator int(SmallIndexSet indexSet)
    {
        return indexSet.ToInt32();
    }

    /// <summary>
    /// Explicit conversion to an unsigned 32-bit bit pattern; valid only when every index is &lt; 32.
    /// Returns 0 for the empty set.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator uint(SmallIndexSet indexSet)
    {
        return indexSet.ToUInt32();
    }

    /// <summary>
    /// Explicit conversion to a signed 64-bit bit pattern; valid only when every index is &lt; 63.
    /// Returns 0 for the empty set.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator long(SmallIndexSet indexSet)
    {
        return indexSet.ToInt64();
    }

    /// <summary>
    /// Explicit conversion to an unsigned 64-bit bit pattern; valid only when all indices are &lt; 64.
    /// Returns 0 for the empty set.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ulong(SmallIndexSet indexSet)
    {
        return indexSet.ToUInt64();
    }

    /// <summary>
    /// Explicit conversion from a non-negative 32-bit bit pattern. A zero value yields the empty set.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator SmallIndexSet(int indexSet)
    {
        return indexSet == 0 ? EmptySet : Create(indexSet);
    }

    /// <summary>
    /// Explicit conversion from a 64-bit bit pattern. A zero value yields the empty set.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator SmallIndexSet(ulong indexSet)
    {
        return indexSet == 0UL ? EmptySet : CreateFromUInt64Pattern(indexSet);
    }


    /// <summary>
    /// Shifts every index up by <paramref name="shift"/> (see <see cref="ShiftIndices"/>).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet operator <<(SmallIndexSet operand1, int shift)
    {
        return operand1.ShiftIndices(shift);
    }

    /// <summary>
    /// Shifts every index down by <paramref name="shift"/>; throws when the result would be negative.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet operator >>(SmallIndexSet operand1, int shift)
    {
        return operand1.ShiftIndices(-shift);
    }


    /// <summary>
    /// Symmetric-difference (merge) operator: returns the indices present in exactly one operand.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet operator ^(ulong operand1, SmallIndexSet operand2)
    {
        return CreateFromUInt64Pattern(operand1).SetMerge(operand2);
    }

    /// <summary>
    /// Symmetric-difference (merge) operator: returns the indices present in exactly one operand.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet operator ^(SmallIndexSet operand1, ulong operand2)
    {
        return operand1.SetMerge(CreateFromUInt64Pattern(operand2));
    }

    /// <summary>
    /// Symmetric-difference (merge) operator: returns the indices present in exactly one operand.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet operator ^(SmallIndexSet operand1, SmallIndexSet operand2)
    {
        return operand1.SetMerge(operand2);
    }


    /// <summary>
    /// Intersection operator: returns the indices present in both operands.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet operator &(ulong operand1, SmallIndexSet operand2)
    {
        return CreateFromUInt64Pattern(operand1).SetIntersect(operand2);
    }

    /// <summary>
    /// Intersection operator: returns the indices present in both operands.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet operator &(SmallIndexSet operand1, ulong operand2)
    {
        return operand1.SetIntersect(CreateFromUInt64Pattern(operand2));
    }

    /// <summary>
    /// Intersection operator: returns the indices present in both operands.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet operator &(SmallIndexSet operand1, SmallIndexSet operand2)
    {
        return operand1.SetIntersect(operand2);
    }


    /// <summary>
    /// Union operator: returns the indices present in either operand.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet operator |(ulong operand1, SmallIndexSet operand2)
    {
        return CreateFromUInt64Pattern(operand1).SetUnion(operand2);
    }

    /// <summary>
    /// Union operator: returns the indices present in either operand.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet operator |(SmallIndexSet operand1, ulong operand2)
    {
        return operand1.SetUnion(CreateFromUInt64Pattern(operand2));
    }

    /// <summary>
    /// Union operator: returns the indices present in either operand.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet operator |(SmallIndexSet operand1, SmallIndexSet operand2)
    {
        return operand1.SetUnion(operand2);
    }


    /// <summary>
    /// Set-difference operator: returns the indices of the first operand absent from the second.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet operator -(ulong operand1, SmallIndexSet operand2)
    {
        return CreateFromUInt64Pattern(operand1).SetDifference(operand2);
    }

    /// <summary>
    /// Set-difference operator: returns the indices of the first operand absent from the second.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet operator -(SmallIndexSet operand1, ulong operand2)
    {
        return operand1.SetDifference(CreateFromUInt64Pattern(operand2));
    }

    /// <summary>
    /// Set-difference operator: returns the indices of the first operand absent from the second.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SmallIndexSet operator -(SmallIndexSet operand1, SmallIndexSet operand2)
    {
        return operand1.SetDifference(operand2);
    }


    /// <summary>Value-equality operator (see <see cref="Equals(SmallIndexSet)"/>).</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(SmallIndexSet operand1, SmallIndexSet operand2)
    {
        return operand1.Equals(operand2);
    }

    /// <summary>Value-inequality operator.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(SmallIndexSet operand1, SmallIndexSet operand2)
    {
        return !operand1.Equals(operand2);
    }

    /// <summary>
    /// Greater-than operator using the ordering defined by <see cref="CompareTo(SmallIndexSet)"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(SmallIndexSet operand1, SmallIndexSet operand2)
    {
        return operand1.CompareTo(operand2) > 0;
    }

    /// <summary>
    /// Less-than operator using the ordering defined by <see cref="CompareTo(SmallIndexSet)"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(SmallIndexSet operand1, SmallIndexSet operand2)
    {
        return operand1.CompareTo(operand2) < 0;
    }

    /// <summary>
    /// Greater-than-or-equal operator using the ordering defined by <see cref="CompareTo(SmallIndexSet)"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(SmallIndexSet operand1, SmallIndexSet operand2)
    {
        return operand1.CompareTo(operand2) >= 0;
    }

    /// <summary>
    /// Less-than-or-equal operator using the ordering defined by <see cref="CompareTo(SmallIndexSet)"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(SmallIndexSet operand1, SmallIndexSet operand2)
    {
        return operand1.CompareTo(operand2) <= 0;
    }


    private const int Mask2SizeX1 = 32;
    private const ulong Mask2 = (1UL << Mask2SizeX1) - 1;

    private const int Mask3SizeX1 = 21;
    private const int Mask3SizeX2 = Mask3SizeX1 * 2;
    private const ulong Mask3 = (1UL << Mask3SizeX1) - 1;

    private const int Mask4SizeX1 = 16;
    private const int Mask4SizeX2 = Mask4SizeX1 * 2;
    private const int Mask4SizeX3 = Mask4SizeX1 * 3;
    private const ulong Mask4 = (1UL << Mask4SizeX1) - 1;

    private const int Mask5SizeX1 = 12;
    private const int Mask5SizeX2 = Mask5SizeX1 * 2;
    private const int Mask5SizeX3 = Mask5SizeX1 * 3;
    private const int Mask5SizeX4 = Mask5SizeX1 * 4;
    private const ulong Mask5 = (1UL << Mask5SizeX1) - 1;

    private const int Mask6SizeX1 = 10;
    private const int Mask6SizeX2 = Mask6SizeX1 * 2;
    private const int Mask6SizeX3 = Mask6SizeX1 * 3;
    private const int Mask6SizeX4 = Mask6SizeX1 * 4;
    private const int Mask6SizeX5 = Mask6SizeX1 * 5;
    private const ulong Mask6 = (1UL << Mask6SizeX1) - 1;

    private const int Mask7SizeX1 = 9;
    private const int Mask7SizeX2 = Mask7SizeX1 * 2;
    private const int Mask7SizeX3 = Mask7SizeX1 * 3;
    private const int Mask7SizeX4 = Mask7SizeX1 * 4;
    private const int Mask7SizeX5 = Mask7SizeX1 * 5;
    private const int Mask7SizeX6 = Mask7SizeX1 * 6;
    private const ulong Mask7 = (1UL << Mask7SizeX1) - 1;


    private readonly ulong _value;

    /// <summary>
    /// True when the set contains no indices.
    /// </summary>
    public bool IsEmptySet
        => Count == 0;

    /// <summary>
    /// True when the set contains exactly one index.
    /// </summary>
    public bool IsUnitSet
        => Count == 1;

    /// <summary>
    /// True when the set contains exactly two indices.
    /// </summary>
    public bool IsPairSet
        => Count == 2;

    /// <summary>
    /// True when the set contains exactly three indices.
    /// </summary>
    public bool IsTripletSet
        => Count == 3;

    /// <summary>
    /// True when the range [FirstIndex, LastIndex] spans more positions than there are members; true for the empty set.
    /// </summary>
    public bool IsSparseSet
        => LastIndex - FirstIndex + 1 > Count;

    /// <summary>
    /// True when the set contains every index in [FirstIndex, LastIndex]; false for the empty set.
    /// </summary>
    public bool IsDenseSet
        => LastIndex - FirstIndex + 1 == Count;

    /// <summary>
    /// True when every index is &lt; 64, i.e. the set fits in a single 64-bit bit pattern.
    /// </summary>
    public bool IsUInt64Set { get; }

    /// <summary>
    /// The smallest index in the set, or 0 for the empty set.
    /// </summary>
    public int FirstIndex
        => Count == 0 ? 0 : this[0];

    /// <summary>
    /// The first two indices of the set as a Pair&lt;int&gt;.
    /// Missing positions are filled with 0; the empty set yields new Pair&lt;int&gt;(0, 0).
    /// </summary>
    public Pair<int> FirstIndexPair
        => Count switch
        {
            0 => new Pair<int>(0, 0),
            1 => new Pair<int>(this[0], 0),
            _ => new Pair<int>(this[0], this[1])
        };

    /// <summary>
    /// The first three indices of the set as a Triplet&lt;int&gt;.
    /// Missing positions are filled with 0; the empty set yields a zero triplet.
    /// </summary>
    public Triplet<int> FirstIndexTriplet
        => Count switch
        {
            0 => new Triplet<int>(0, 0, 0),
            1 => new Triplet<int>(this[0], 0, 0),
            2 => new Triplet<int>(this[0], this[1], 0),
            _ => new Triplet<int>(this[0], this[1], this[2])
        };

    /// <summary>
    /// The first four indices of the set as a Quad&lt;int&gt;.
    /// Missing positions are filled with 0; the empty set yields a zero quad.
    /// </summary>
    public Quad<int> FirstIndexQuad
        => Count switch
        {
            0 => new Quad<int>(0, 0, 0, 0),
            1 => new Quad<int>(this[0], 0, 0, 0),
            2 => new Quad<int>(this[0], this[1], 0, 0),
            3 => new Quad<int>(this[0], this[1], this[2], 0),
            _ => new Quad<int>(this[0], this[1], this[2], this[3])
        };

    /// <summary>
    /// The first five indices of the set as a Quint&lt;int&gt;.
    /// Missing positions are filled with 0; the empty set yields a zero quint.
    /// </summary>
    public Quint<int> FirstIndexQuint
        => Count switch
        {
            0 => new Quint<int>(0, 0, 0, 0, 0),
            1 => new Quint<int>(this[0], 0, 0, 0, 0),
            2 => new Quint<int>(this[0], this[1], 0, 0, 0),
            3 => new Quint<int>(this[0], this[1], this[2], 0, 0),
            4 => new Quint<int>(this[0], this[1], this[2], this[3], 0),
            _ => new Quint<int>(this[0], this[1], this[2], this[3], this[4])
        };

    /// <summary>
    /// The first six indices of the set as a Hexad&lt;int&gt;.
    /// Missing positions are filled with 0; the empty set yields a zero hexad.
    /// </summary>
    public Hexad<int> FirstIndexHexad
        => Count switch
        {
            0 => new Hexad<int>(0, 0, 0, 0, 0, 0),
            1 => new Hexad<int>(this[0], 0, 0, 0, 0, 0),
            2 => new Hexad<int>(this[0], this[1], 0, 0, 0, 0),
            3 => new Hexad<int>(this[0], this[1], this[2], 0, 0, 0),
            4 => new Hexad<int>(this[0], this[1], this[2], this[3], 0, 0),
            5 => new Hexad<int>(this[0], this[1], this[2], this[3], this[4], 0),
            _ => new Hexad<int>(this[0], this[1], this[2], this[3], this[4], this[5])
        };

    /// <summary>
    /// The largest index in the set, or 0 for the empty set.
    /// </summary>
    public int LastIndex
        => Count == 0 ? 0 : this[^1];

    /// <summary>
    /// The pair (FirstIndex, LastIndex); (0, 0) for the empty set.
    /// </summary>
    public Pair<int> IndexRange
        => Count == 0
            ? new Pair<int>(0, 0)
            : new Pair<int>(this[0], this[^1]);

    /// <summary>
    /// The number of indices in the set.
    /// </summary>
    public int Count { get; }

    /// <summary>
    /// The number of indices in the set (alias of <see cref="Count"/>).
    /// </summary>
    public int Length
        => Count;

    /// <summary>
    /// Gets the index at the given 0-based ordinal position within the sorted set.
    /// </summary>
    /// <param name="index">The 0-based ordinal position.</param>
    /// <returns>The index at that position.</returns>
    /// <exception cref="IndexOutOfRangeException">Thrown when the position is out of range.</exception>
    public int this[int index]
    {
        get
        {
            if (index < 0 || index >= Count)
                throw new IndexOutOfRangeException();

            return Count switch
            {
                1 => (int)_value,

                2 => index == 0
                    ? (int)(_value & Mask2)
                    : (int)(_value >> Mask2SizeX1),

                3 => index switch
                {
                    0 => (int)(_value & Mask3),
                    1 => (int)((_value >> Mask3SizeX1) & Mask3),
                    _ => (int)(_value >> Mask3SizeX2)
                },

                4 => index switch
                {
                    0 => (int)(_value & Mask4),
                    1 => (int)((_value >> Mask4SizeX1) & Mask4),
                    2 => (int)((_value >> Mask4SizeX2) & Mask4),
                    _ => (int)(_value >> Mask4SizeX3)
                },

                5 => index switch
                {
                    0 => (int)(_value & Mask5),
                    1 => (int)((_value >> Mask5SizeX1) & Mask5),
                    2 => (int)((_value >> Mask5SizeX2) & Mask5),
                    3 => (int)((_value >> Mask5SizeX3) & Mask5),
                    _ => (int)(_value >> Mask5SizeX4)
                },

                6 => index switch
                {
                    0 => (int)(_value & Mask6),
                    1 => (int)((_value >> Mask6SizeX1) & Mask6),
                    2 => (int)((_value >> Mask6SizeX2) & Mask6),
                    3 => (int)((_value >> Mask6SizeX3) & Mask6),
                    4 => (int)((_value >> Mask6SizeX4) & Mask6),
                    _ => (int)(_value >> Mask6SizeX5)
                },

                7 => index switch
                {
                    0 => (int)(_value & Mask7),
                    1 => (int)((_value >> Mask7SizeX1) & Mask7),
                    2 => (int)((_value >> Mask7SizeX2) & Mask7),
                    3 => (int)((_value >> Mask7SizeX3) & Mask7),
                    4 => (int)((_value >> Mask7SizeX4) & Mask7),
                    5 => (int)((_value >> Mask7SizeX5) & Mask7),
                    _ => (int)(_value >> Mask7SizeX6)
                },

                _ => throw new NotSupportedException()
            };
        }
    }


    /// <summary>
    /// Initializes the empty set.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public SmallIndexSet()
    {
        Count = 0;
        IsUInt64Set = true;
        _value = 0UL;

        Debug.Assert(IsValid());
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private SmallIndexSet(int i1)
    {
        Count = 1;
        IsUInt64Set = i1 < 64;
        _value = (ulong)i1;

        Debug.Assert(IsValid());
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private SmallIndexSet(int i1, int i2)
    {
        Count = 2;
        IsUInt64Set = i2 < 64;
        _value =
            (uint)i1 |
            ((ulong)i2 << Mask2SizeX1);

        Debug.Assert(IsValid());
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private SmallIndexSet(int i1, int i2, int i3)
    {
        Count = 3;
        IsUInt64Set = i3 < 64;
        _value =
            (uint)i1 |
            ((ulong)i2 << Mask3SizeX1) |
            ((ulong)i3 << Mask3SizeX2);

        Debug.Assert(IsValid());
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private SmallIndexSet(int i1, int i2, int i3, int i4)
    {
        Count = 4;
        IsUInt64Set = i4 < 64;
        _value =
            (uint)i1 |
            ((ulong)i2 << Mask4SizeX1) |
            ((ulong)i3 << Mask4SizeX2) |
            ((ulong)i4 << Mask4SizeX3);

        Debug.Assert(IsValid());

    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private SmallIndexSet(int i1, int i2, int i3, int i4, int i5)
    {
        Count = 5;
        IsUInt64Set = i5 < 64;
        _value =
            (uint)i1 |
            ((ulong)i2 << Mask5SizeX1) |
            ((ulong)i3 << Mask5SizeX2) |
            ((ulong)i4 << Mask5SizeX3) |
            ((ulong)i5 << Mask5SizeX4);

        Debug.Assert(IsValid());

    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private SmallIndexSet(int i1, int i2, int i3, int i4, int i5, int i6)
    {
        Count = 6;
        IsUInt64Set = i6 < 64;
        _value =
            (uint)i1 |
            ((ulong)i2 << Mask6SizeX1) |
            ((ulong)i3 << Mask6SizeX2) |
            ((ulong)i4 << Mask6SizeX3) |
            ((ulong)i5 << Mask6SizeX4) |
            ((ulong)i6 << Mask6SizeX5);

        Debug.Assert(IsValid());

    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private SmallIndexSet(int i1, int i2, int i3, int i4, int i5, int i6, int i7)
    {
        Count = 7;
        IsUInt64Set = i7 < 64;
        _value =
            (uint)i1 |
            ((ulong)i2 << Mask7SizeX1) |
            ((ulong)i3 << Mask7SizeX2) |
            ((ulong)i4 << Mask7SizeX3) |
            ((ulong)i5 << Mask7SizeX4) |
            ((ulong)i6 << Mask7SizeX5) |
            ((ulong)i7 << Mask7SizeX6);

        Debug.Assert(IsValid());
    }


    /// <summary>
    /// Validates the internal storage: indices must be non-negative and strictly
    /// ascending. The empty set is always valid.
    /// </summary>
    /// <returns>True when the set is valid.</returns>
    public bool IsValid()
    {
        if (Count == 0) return _value == 0;

        var firstIndex = this[0];
        if (firstIndex < 0) return false;

        for (var i = 1; i < Count; i++)
        {
            var nextIndex = this[i];
            if (nextIndex <= firstIndex) return false;

            firstIndex = nextIndex;
        }

        return true;
    }

    /// <summary>
    /// Determines whether the given object is an equal small index set.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(object? obj)
    {
        return obj is SmallIndexSet other && Equals(other);
    }

    /// <summary>
    /// Value equality: two sets are equal when they contain the same indices.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(SmallIndexSet other)
    {
        return Count == other.Count && _value == other._value;
    }

    /// <summary>
    /// Computes a hash code by mixing the index count with the bit-packed internal
    /// representation of the set. Equal sets always produce equal hash codes, and
    /// distinct sets spread over the full 32-bit hash space (unlike a plain XOR of
    /// indices, where e.g. {0, 3} and {1, 2} collide).
    /// </summary>
    public override int GetHashCode()
    {
        //NOTE: hashing the packed _value ulong directly is equivalent to XOR-ing
        //its halves (ulong.GetHashCode folds the upper 32 bits with XOR), which
        //recreates the old {0,3}/{1,2}-style collisions. Hashing the two halves
        //as separate values is injective for the packed representation.
        return HashCode.Combine(Count, (uint)_value, (uint)(_value >> 32));
    }

    /// <summary>
    /// Compares this set with another by comparing indices from the largest to the
    /// smallest; a proper prefix sorts before a set that extends it.
    /// </summary>
    /// <param name="other">The set to compare with.</param>
    /// <returns>A signed value indicating the relative order.</returns>
    public int CompareTo(SmallIndexSet other)
    {
        var n1 = Count;
        var n2 = other.Count;

        while (n1 > 0 && n2 > 0)
        {
            n1--;
            n2--;

            var index1 = this[n1];
            var index2 = other[n2];

            if (index1 > index2) return 1;
            if (index1 < index2) return -1;
        }

        if (n1 == 0) return n2 == 0 ? 0 : -1;

        return 1;
    }


    /// <summary>
    /// Returns the 0-based ordinal position of the given index within the set.
    /// </summary>
    /// <param name="index">The index to locate.</param>
    /// <returns>The ordinal position of the index.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the index is not in the set.</exception>
    public int GetIndexPosition(int index)
    {
        var low = 0;
        var high = Count - 1;

        while (low <= high)
        {
            var mid = (int)((uint)low + (uint)(high - low) / 2);
            var midValue = this[mid];

            if (midValue < index)
                low = mid + 1;
            else if (midValue > index)
                high = mid - 1;
            else
                return mid; // Found
        }

        throw new InvalidOperationException(); // Not found
    }

    /// <summary>
    /// Attempts to locate the ordinal position of the given index.
    /// </summary>
    /// <param name="index">The index to locate.</param>
    /// <returns>The position, or the bitwise complement of the insertion point when absent.</returns>
    public int TryGetIndexPosition(int index)
    {
        var low = 0;
        var high = Count - 1;

        while (low <= high)
        {
            var mid = (int)((uint)low + (uint)(high - low) / 2);
            var midValue = this[mid];

            if (midValue < index)
                low = mid + 1;
            else if (midValue > index)
                high = mid - 1;
            else
                return mid; // Found
        }

        return ~low; // Not found, return bitwise complement of insertion point
    }

    /// <summary>
    /// Materializes the indices into a newly allocated array in ascending order.
    /// </summary>
    /// <returns>An array containing all indices of the set.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int[] GetInternalIndexArray()
    {
        return Count switch
        {
            0 => [],

            1 => [
                (int)_value
            ],

            2 => [
                (int)(_value & Mask2),
                (int)(_value >> Mask2SizeX1)
            ],

            3 => [
                (int)(_value & Mask3),
                (int)((_value >> Mask3SizeX1) & Mask3),
                (int)(_value >> Mask3SizeX2)
            ],

            4 => [
                (int)(_value & Mask4),
                (int)((_value >> Mask4SizeX1) & Mask4),
                (int)((_value >> Mask4SizeX2) & Mask4),
                (int)(_value >> Mask4SizeX3)
            ],

            5 => [
                (int)(_value & Mask5),
                (int)((_value >> Mask5SizeX1) & Mask5),
                (int)((_value >> Mask5SizeX2) & Mask5),
                (int)((_value >> Mask5SizeX3) & Mask5),
                (int)(_value >> Mask5SizeX4)
            ],

            6 => [
                (int)(_value & Mask6),
                (int)((_value >> Mask6SizeX1) & Mask6),
                (int)((_value >> Mask6SizeX2) & Mask6),
                (int)((_value >> Mask6SizeX3) & Mask6),
                (int)((_value >> Mask6SizeX4) & Mask6),
                (int)(_value >> Mask6SizeX5)
            ],

            7 => [
                (int)(_value & Mask7),
                (int)((_value >> Mask7SizeX1) & Mask7),
                (int)((_value >> Mask7SizeX2) & Mask7),
                (int)((_value >> Mask7SizeX3) & Mask7),
                (int)((_value >> Mask7SizeX4) & Mask7),
                (int)((_value >> Mask7SizeX5) & Mask7),
                (int)(_value >> Mask7SizeX6)
            ],

            _ => throw new NotSupportedException()
        };
    }

    /// <summary>
    /// Returns a read-only span over the indices (allocates the backing array internally).
    /// </summary>
    /// <returns>A span over the sorted indices.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<int> AsSpan()
    {
        return new ReadOnlySpan<int>(GetInternalIndexArray());
    }

    /// <summary>
    /// Returns the subset given by the ordinal range [index, index + count - 1].
    /// </summary>
    /// <param name="index">The starting ordinal position.</param>
    /// <param name="count">The number of indices to take.</param>
    /// <returns>The selected subset.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public SmallIndexSet GetSubset(int index, int count)
    {
        return count == 0
            ? EmptySet
            : Create(AsSpan().Slice(index, count));
    }

    /// <summary>
    /// Enumerates all indices in ascending order.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<int> GetIndices()
    {
        if (Count == 0) yield break;

        if (Count == 1)
        {
            yield return (int)_value;
        }
        else if (Count == 2)
        {
            yield return (int)(_value & Mask2);
            yield return (int)(_value >> Mask2SizeX1);
        }
        else if (Count == 3)
        {

            yield return (int)(_value & Mask3);
            yield return (int)((_value >> Mask3SizeX1) & Mask3);
            yield return (int)(_value >> Mask3SizeX2);
        }
        else if (Count == 4)
        {
            yield return (int)(_value & Mask4);
            yield return (int)((_value >> Mask4SizeX1) & Mask4);
            yield return (int)((_value >> Mask4SizeX2) & Mask4);
            yield return (int)(_value >> Mask4SizeX3);
        }
        else if (Count == 5)
        {
            yield return (int)(_value & Mask5);
            yield return (int)((_value >> Mask5SizeX1) & Mask5);
            yield return (int)((_value >> Mask5SizeX2) & Mask5);
            yield return (int)((_value >> Mask5SizeX3) & Mask5);
            yield return (int)(_value >> Mask5SizeX4);
        }
        else if (Count == 6)
        {
            yield return (int)(_value & Mask6);
            yield return (int)((_value >> Mask6SizeX1) & Mask6);
            yield return (int)((_value >> Mask6SizeX2) & Mask6);
            yield return (int)((_value >> Mask6SizeX3) & Mask6);
            yield return (int)((_value >> Mask6SizeX4) & Mask6);
            yield return (int)(_value >> Mask6SizeX5);
        }
        else if (Count == 7)
        {
            yield return (int)(_value & Mask7);
            yield return (int)((_value >> Mask7SizeX1) & Mask7);
            yield return (int)((_value >> Mask7SizeX2) & Mask7);
            yield return (int)((_value >> Mask7SizeX3) & Mask7);
            yield return (int)((_value >> Mask7SizeX4) & Mask7);
            yield return (int)((_value >> Mask7SizeX5) & Mask7);
            yield return (int)(_value >> Mask7SizeX6);
        }
    }

    /// <summary>
    /// Enumerates the indices in ascending order, mapped through a function.
    /// </summary>
    /// <typeparam name="T">The mapped result type.</typeparam>
    /// <param name="indexMapFunc">The mapping function.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<T> GetIndices<T>(Func<int, T> indexMapFunc)
    {
        return GetIndices().Select(indexMapFunc);
    }

    /// <summary>
    /// Enumerates all indices in descending order.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<int> GetReversedIndices()
    {
        if (Count == 0) yield break;

        if (Count == 1)
        {
            yield return (int)_value;
        }
        else if (Count == 2)
        {
            yield return (int)(_value >> Mask2SizeX1);
            yield return (int)(_value & Mask2);
        }
        else if (Count == 3)
        {
            yield return (int)(_value >> Mask3SizeX2);
            yield return (int)((_value >> Mask3SizeX1) & Mask3);
            yield return (int)(_value & Mask3);
        }
        else if (Count == 4)
        {
            yield return (int)(_value >> Mask4SizeX3);
            yield return (int)((_value >> Mask4SizeX2) & Mask4);
            yield return (int)((_value >> Mask4SizeX1) & Mask4);
            yield return (int)(_value & Mask4);
        }
        else if (Count == 5)
        {
            yield return (int)(_value >> Mask5SizeX4);
            yield return (int)((_value >> Mask5SizeX3) & Mask5);
            yield return (int)((_value >> Mask5SizeX2) & Mask5);
            yield return (int)((_value >> Mask5SizeX1) & Mask5);
            yield return (int)(_value & Mask5);
        }
        else if (Count == 6)
        {
            yield return (int)(_value >> Mask6SizeX5);
            yield return (int)((_value >> Mask6SizeX4) & Mask6);
            yield return (int)((_value >> Mask6SizeX3) & Mask6);
            yield return (int)((_value >> Mask6SizeX2) & Mask6);
            yield return (int)((_value >> Mask6SizeX1) & Mask6);
            yield return (int)(_value & Mask6);
        }
        else if (Count == 7)
        {
            yield return (int)(_value >> Mask7SizeX6);
            yield return (int)((_value >> Mask7SizeX5) & Mask7);
            yield return (int)((_value >> Mask7SizeX4) & Mask7);
            yield return (int)((_value >> Mask7SizeX3) & Mask7);
            yield return (int)((_value >> Mask7SizeX2) & Mask7);
            yield return (int)((_value >> Mask7SizeX1) & Mask7);
            yield return (int)(_value & Mask7);
        }
    }

    /// <summary>
    /// Enumerates the indices in descending order, mapped through a function.
    /// </summary>
    /// <typeparam name="T">The mapped result type.</typeparam>
    /// <param name="indexMapFunc">The mapping function.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<T> GetReversedIndices<T>(Func<int, T> indexMapFunc)
    {
        return GetReversedIndices().Select(indexMapFunc);
    }

    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets00()
    {
        yield return EmptySet;
    }


    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets10()
    {
        yield return EmptySet;
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets11()
    {
        var i1 = (int)_value;
        
        yield return new SmallIndexSet(i1);
    }


    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets20()
    {
        yield return EmptySet;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets21()
    {
        var i1 = (int)(_value & Mask2);
        var i2 = (int)(_value >> Mask2SizeX1);
        
        yield return new SmallIndexSet(i1);
        yield return new SmallIndexSet(i2);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets22()
    {
        var i1 = (int)(_value & Mask2);
        var i2 = (int)(_value >> Mask2SizeX1);
        
        yield return new SmallIndexSet(i1, i2);
    }


    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets30()
    {
        yield return EmptySet;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets31()
    {
        var i1 = (int)(_value & Mask3);
        var i2 = (int)((_value >> Mask3SizeX1) & Mask3);
        var i3 = (int)(_value >> Mask3SizeX2);
        
        yield return new SmallIndexSet(i1);
        yield return new SmallIndexSet(i2);
        yield return new SmallIndexSet(i3);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets32()
    {
        var i1 = (int)(_value & Mask3);
        var i2 = (int)((_value >> Mask3SizeX1) & Mask3);
        var i3 = (int)(_value >> Mask3SizeX2);
        
        yield return new SmallIndexSet(i1, i2);
        yield return new SmallIndexSet(i1, i3);
        yield return new SmallIndexSet(i2, i3);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets33()
    {
        var i1 = (int)(_value & Mask3);
        var i2 = (int)((_value >> Mask3SizeX1) & Mask3);
        var i3 = (int)(_value >> Mask3SizeX2);
        
        yield return new SmallIndexSet(i1, i2, i3);
    }


    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets40()
    {
        yield return EmptySet;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets41()
    {
        var i1 = (int)(_value & Mask4);
        var i2 = (int)((_value >> Mask4SizeX1) & Mask4);
        var i3 = (int)((_value >> Mask4SizeX2) & Mask4);
        var i4 = (int)(_value >> Mask4SizeX3);
        
        yield return new SmallIndexSet(i1);
        yield return new SmallIndexSet(i2);
        yield return new SmallIndexSet(i3);
        yield return new SmallIndexSet(i4);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets42()
    {
        var i1 = (int)(_value & Mask4);
        var i2 = (int)((_value >> Mask4SizeX1) & Mask4);
        var i3 = (int)((_value >> Mask4SizeX2) & Mask4);
        var i4 = (int)(_value >> Mask4SizeX3);
        
        yield return new SmallIndexSet(i1, i2);
        yield return new SmallIndexSet(i1, i3);
        yield return new SmallIndexSet(i2, i3);
        yield return new SmallIndexSet(i1, i4);
        yield return new SmallIndexSet(i2, i4);
        yield return new SmallIndexSet(i3, i4);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets43()
    {
        var i1 = (int)(_value & Mask4);
        var i2 = (int)((_value >> Mask4SizeX1) & Mask4);
        var i3 = (int)((_value >> Mask4SizeX2) & Mask4);
        var i4 = (int)(_value >> Mask4SizeX3);
        
        yield return new SmallIndexSet(i1, i2, i3);
        yield return new SmallIndexSet(i1, i2, i4);
        yield return new SmallIndexSet(i1, i3, i4);
        yield return new SmallIndexSet(i2, i3, i4);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets44()
    {
        var i1 = (int)(_value & Mask4);
        var i2 = (int)((_value >> Mask4SizeX1) & Mask4);
        var i3 = (int)((_value >> Mask4SizeX2) & Mask4);
        var i4 = (int)(_value >> Mask4SizeX3);
        
        yield return new SmallIndexSet(i1, i2, i3, i4);
    }

    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets50()
    {
        yield return EmptySet;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets51()
    {
        var i1 = (int)(_value & Mask5);
        var i2 = (int)((_value >> Mask5SizeX1) & Mask5);
        var i3 = (int)((_value >> Mask5SizeX2) & Mask5);
        var i4 = (int)((_value >> Mask5SizeX3) & Mask5);
        var i5 = (int)(_value >> Mask5SizeX4);

        yield return new SmallIndexSet(i1);
        yield return new SmallIndexSet(i2);
        yield return new SmallIndexSet(i3);
        yield return new SmallIndexSet(i4);
        yield return new SmallIndexSet(i5);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets52()
    {
        var i1 = (int)(_value & Mask5);
        var i2 = (int)((_value >> Mask5SizeX1) & Mask5);
        var i3 = (int)((_value >> Mask5SizeX2) & Mask5);
        var i4 = (int)((_value >> Mask5SizeX3) & Mask5);
        var i5 = (int)(_value >> Mask5SizeX4);

        yield return new SmallIndexSet(i1, i2);
        yield return new SmallIndexSet(i1, i3);
        yield return new SmallIndexSet(i2, i3);
        yield return new SmallIndexSet(i1, i4);
        yield return new SmallIndexSet(i2, i4);
        yield return new SmallIndexSet(i3, i4);
        yield return new SmallIndexSet(i1, i5);
        yield return new SmallIndexSet(i2, i5);
        yield return new SmallIndexSet(i3, i5);
        yield return new SmallIndexSet(i4, i5);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets53()
    {
        var i1 = (int)(_value & Mask5);
        var i2 = (int)((_value >> Mask5SizeX1) & Mask5);
        var i3 = (int)((_value >> Mask5SizeX2) & Mask5);
        var i4 = (int)((_value >> Mask5SizeX3) & Mask5);
        var i5 = (int)(_value >> Mask5SizeX4);

        yield return new SmallIndexSet(i1, i2, i3);
        yield return new SmallIndexSet(i1, i2, i4);
        yield return new SmallIndexSet(i1, i3, i4);
        yield return new SmallIndexSet(i2, i3, i4);
        yield return new SmallIndexSet(i1, i2, i5);
        yield return new SmallIndexSet(i1, i3, i5);
        yield return new SmallIndexSet(i2, i3, i5);
        yield return new SmallIndexSet(i1, i4, i5);
        yield return new SmallIndexSet(i2, i4, i5);
        yield return new SmallIndexSet(i3, i4, i5);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets54()
    {
        var i1 = (int)(_value & Mask5);
        var i2 = (int)((_value >> Mask5SizeX1) & Mask5);
        var i3 = (int)((_value >> Mask5SizeX2) & Mask5);
        var i4 = (int)((_value >> Mask5SizeX3) & Mask5);
        var i5 = (int)(_value >> Mask5SizeX4);

        yield return new SmallIndexSet(i1, i2, i3, i4);
        yield return new SmallIndexSet(i1, i2, i3, i5);
        yield return new SmallIndexSet(i1, i2, i4, i5);
        yield return new SmallIndexSet(i1, i3, i4, i5);
        yield return new SmallIndexSet(i2, i3, i4, i5);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets55()
    {
        var i1 = (int)(_value & Mask5);
        var i2 = (int)((_value >> Mask5SizeX1) & Mask5);
        var i3 = (int)((_value >> Mask5SizeX2) & Mask5);
        var i4 = (int)((_value >> Mask5SizeX3) & Mask5);
        var i5 = (int)(_value >> Mask5SizeX4);

        yield return new SmallIndexSet(i1, i2, i3, i4, i5);
    }
    

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets60()
    {
        yield return EmptySet;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets61()
    {
        var i1 = (int)(_value & Mask6);
        var i2 = (int)((_value >> Mask6SizeX1) & Mask6);
        var i3 = (int)((_value >> Mask6SizeX2) & Mask6);
        var i4 = (int)((_value >> Mask6SizeX3) & Mask6);
        var i5 = (int)((_value >> Mask6SizeX4) & Mask6);
        var i6 = (int)(_value >> Mask6SizeX5);

        yield return new SmallIndexSet(i1);
        yield return new SmallIndexSet(i2);
        yield return new SmallIndexSet(i3);
        yield return new SmallIndexSet(i4);
        yield return new SmallIndexSet(i5);
        yield return new SmallIndexSet(i6);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets62()
    {
        var i1 = (int)(_value & Mask6);
        var i2 = (int)((_value >> Mask6SizeX1) & Mask6);
        var i3 = (int)((_value >> Mask6SizeX2) & Mask6);
        var i4 = (int)((_value >> Mask6SizeX3) & Mask6);
        var i5 = (int)((_value >> Mask6SizeX4) & Mask6);
        var i6 = (int)(_value >> Mask6SizeX5);

        yield return new SmallIndexSet(i1, i2);
        yield return new SmallIndexSet(i1, i3);
        yield return new SmallIndexSet(i2, i3);
        yield return new SmallIndexSet(i1, i4);
        yield return new SmallIndexSet(i2, i4);
        yield return new SmallIndexSet(i3, i4);
        yield return new SmallIndexSet(i1, i5);
        yield return new SmallIndexSet(i2, i5);
        yield return new SmallIndexSet(i3, i5);
        yield return new SmallIndexSet(i4, i5);
        yield return new SmallIndexSet(i1, i6);
        yield return new SmallIndexSet(i2, i6);
        yield return new SmallIndexSet(i3, i6);
        yield return new SmallIndexSet(i4, i6);
        yield return new SmallIndexSet(i5, i6);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets63()
    {
        var i1 = (int)(_value & Mask6);
        var i2 = (int)((_value >> Mask6SizeX1) & Mask6);
        var i3 = (int)((_value >> Mask6SizeX2) & Mask6);
        var i4 = (int)((_value >> Mask6SizeX3) & Mask6);
        var i5 = (int)((_value >> Mask6SizeX4) & Mask6);
        var i6 = (int)(_value >> Mask6SizeX5);

        yield return new SmallIndexSet(i1, i2, i3);
        yield return new SmallIndexSet(i1, i2, i4);
        yield return new SmallIndexSet(i1, i3, i4);
        yield return new SmallIndexSet(i2, i3, i4);
        yield return new SmallIndexSet(i1, i2, i5);
        yield return new SmallIndexSet(i1, i3, i5);
        yield return new SmallIndexSet(i2, i3, i5);
        yield return new SmallIndexSet(i1, i4, i5);
        yield return new SmallIndexSet(i2, i4, i5);
        yield return new SmallIndexSet(i3, i4, i5);
        yield return new SmallIndexSet(i1, i2, i6);
        yield return new SmallIndexSet(i1, i3, i6);
        yield return new SmallIndexSet(i2, i3, i6);
        yield return new SmallIndexSet(i1, i4, i6);
        yield return new SmallIndexSet(i2, i4, i6);
        yield return new SmallIndexSet(i3, i4, i6);
        yield return new SmallIndexSet(i1, i5, i6);
        yield return new SmallIndexSet(i2, i5, i6);
        yield return new SmallIndexSet(i3, i5, i6);
        yield return new SmallIndexSet(i4, i5, i6);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets64()
    {
        var i1 = (int)(_value & Mask6);
        var i2 = (int)((_value >> Mask6SizeX1) & Mask6);
        var i3 = (int)((_value >> Mask6SizeX2) & Mask6);
        var i4 = (int)((_value >> Mask6SizeX3) & Mask6);
        var i5 = (int)((_value >> Mask6SizeX4) & Mask6);
        var i6 = (int)(_value >> Mask6SizeX5);

        yield return new SmallIndexSet(i1, i2, i3, i4);
        yield return new SmallIndexSet(i1, i2, i3, i5);
        yield return new SmallIndexSet(i1, i2, i4, i5);
        yield return new SmallIndexSet(i1, i3, i4, i5);
        yield return new SmallIndexSet(i2, i3, i4, i5);
        yield return new SmallIndexSet(i1, i2, i3, i6);
        yield return new SmallIndexSet(i1, i2, i4, i6);
        yield return new SmallIndexSet(i1, i3, i4, i6);
        yield return new SmallIndexSet(i2, i3, i4, i6);
        yield return new SmallIndexSet(i1, i2, i5, i6);
        yield return new SmallIndexSet(i1, i3, i5, i6);
        yield return new SmallIndexSet(i2, i3, i5, i6);
        yield return new SmallIndexSet(i1, i4, i5, i6);
        yield return new SmallIndexSet(i2, i4, i5, i6);
        yield return new SmallIndexSet(i3, i4, i5, i6);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets65()
    {
        var i1 = (int)(_value & Mask6);
        var i2 = (int)((_value >> Mask6SizeX1) & Mask6);
        var i3 = (int)((_value >> Mask6SizeX2) & Mask6);
        var i4 = (int)((_value >> Mask6SizeX3) & Mask6);
        var i5 = (int)((_value >> Mask6SizeX4) & Mask6);
        var i6 = (int)(_value >> Mask6SizeX5);

        yield return new SmallIndexSet(i1, i2, i3, i4, i5);
        yield return new SmallIndexSet(i1, i2, i3, i4, i6);
        yield return new SmallIndexSet(i1, i2, i3, i5, i6);
        yield return new SmallIndexSet(i1, i2, i4, i5, i6);
        yield return new SmallIndexSet(i1, i3, i4, i5, i6);
        yield return new SmallIndexSet(i2, i3, i4, i5, i6);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets66()
    {
        var i1 = (int)(_value & Mask6);
        var i2 = (int)((_value >> Mask6SizeX1) & Mask6);
        var i3 = (int)((_value >> Mask6SizeX2) & Mask6);
        var i4 = (int)((_value >> Mask6SizeX3) & Mask6);
        var i5 = (int)((_value >> Mask6SizeX4) & Mask6);
        var i6 = (int)(_value >> Mask6SizeX5);

        yield return new SmallIndexSet(i1, i2, i3, i4, i5, i6);
    }


    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets70()
    {
        yield return EmptySet;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets71()
    {
        var i1 = (int)(_value & Mask7);
        var i2 = (int)((_value >> Mask7SizeX1) & Mask7);
        var i3 = (int)((_value >> Mask7SizeX2) & Mask7);
        var i4 = (int)((_value >> Mask7SizeX3) & Mask7);
        var i5 = (int)((_value >> Mask7SizeX4) & Mask7);
        var i6 = (int)((_value >> Mask7SizeX5) & Mask7);
        var i7 = (int)(_value >> Mask7SizeX6);

        yield return new SmallIndexSet(i1);
        yield return new SmallIndexSet(i2);
        yield return new SmallIndexSet(i3);
        yield return new SmallIndexSet(i4);
        yield return new SmallIndexSet(i5);
        yield return new SmallIndexSet(i6);
        yield return new SmallIndexSet(i7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets72()
    {
        var i1 = (int)(_value & Mask7);
        var i2 = (int)((_value >> Mask7SizeX1) & Mask7);
        var i3 = (int)((_value >> Mask7SizeX2) & Mask7);
        var i4 = (int)((_value >> Mask7SizeX3) & Mask7);
        var i5 = (int)((_value >> Mask7SizeX4) & Mask7);
        var i6 = (int)((_value >> Mask7SizeX5) & Mask7);
        var i7 = (int)(_value >> Mask7SizeX6);

        yield return new SmallIndexSet(i1, i2);
        yield return new SmallIndexSet(i1, i3);
        yield return new SmallIndexSet(i2, i3);
        yield return new SmallIndexSet(i1, i4);
        yield return new SmallIndexSet(i2, i4);
        yield return new SmallIndexSet(i3, i4);
        yield return new SmallIndexSet(i1, i5);
        yield return new SmallIndexSet(i2, i5);
        yield return new SmallIndexSet(i3, i5);
        yield return new SmallIndexSet(i4, i5);
        yield return new SmallIndexSet(i1, i6);
        yield return new SmallIndexSet(i2, i6);
        yield return new SmallIndexSet(i3, i6);
        yield return new SmallIndexSet(i4, i6);
        yield return new SmallIndexSet(i5, i6);
        yield return new SmallIndexSet(i1, i7);
        yield return new SmallIndexSet(i2, i7);
        yield return new SmallIndexSet(i3, i7);
        yield return new SmallIndexSet(i4, i7);
        yield return new SmallIndexSet(i5, i7);
        yield return new SmallIndexSet(i6, i7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets73()
    {
        var i1 = (int)(_value & Mask7);
        var i2 = (int)((_value >> Mask7SizeX1) & Mask7);
        var i3 = (int)((_value >> Mask7SizeX2) & Mask7);
        var i4 = (int)((_value >> Mask7SizeX3) & Mask7);
        var i5 = (int)((_value >> Mask7SizeX4) & Mask7);
        var i6 = (int)((_value >> Mask7SizeX5) & Mask7);
        var i7 = (int)(_value >> Mask7SizeX6);

        yield return new SmallIndexSet(i1, i2, i3);
        yield return new SmallIndexSet(i1, i2, i4);
        yield return new SmallIndexSet(i1, i3, i4);
        yield return new SmallIndexSet(i2, i3, i4);
        yield return new SmallIndexSet(i1, i2, i5);
        yield return new SmallIndexSet(i1, i3, i5);
        yield return new SmallIndexSet(i2, i3, i5);
        yield return new SmallIndexSet(i1, i4, i5);
        yield return new SmallIndexSet(i2, i4, i5);
        yield return new SmallIndexSet(i3, i4, i5);
        yield return new SmallIndexSet(i1, i2, i6);
        yield return new SmallIndexSet(i1, i3, i6);
        yield return new SmallIndexSet(i2, i3, i6);
        yield return new SmallIndexSet(i1, i4, i6);
        yield return new SmallIndexSet(i2, i4, i6);
        yield return new SmallIndexSet(i3, i4, i6);
        yield return new SmallIndexSet(i1, i5, i6);
        yield return new SmallIndexSet(i2, i5, i6);
        yield return new SmallIndexSet(i3, i5, i6);
        yield return new SmallIndexSet(i4, i5, i6);
        yield return new SmallIndexSet(i1, i2, i7);
        yield return new SmallIndexSet(i1, i3, i7);
        yield return new SmallIndexSet(i2, i3, i7);
        yield return new SmallIndexSet(i1, i4, i7);
        yield return new SmallIndexSet(i2, i4, i7);
        yield return new SmallIndexSet(i3, i4, i7);
        yield return new SmallIndexSet(i1, i5, i7);
        yield return new SmallIndexSet(i2, i5, i7);
        yield return new SmallIndexSet(i3, i5, i7);
        yield return new SmallIndexSet(i4, i5, i7);
        yield return new SmallIndexSet(i1, i6, i7);
        yield return new SmallIndexSet(i2, i6, i7);
        yield return new SmallIndexSet(i3, i6, i7);
        yield return new SmallIndexSet(i4, i6, i7);
        yield return new SmallIndexSet(i5, i6, i7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets74()
    {
        var i1 = (int)(_value & Mask7);
        var i2 = (int)((_value >> Mask7SizeX1) & Mask7);
        var i3 = (int)((_value >> Mask7SizeX2) & Mask7);
        var i4 = (int)((_value >> Mask7SizeX3) & Mask7);
        var i5 = (int)((_value >> Mask7SizeX4) & Mask7);
        var i6 = (int)((_value >> Mask7SizeX5) & Mask7);
        var i7 = (int)(_value >> Mask7SizeX6);

        yield return new SmallIndexSet(i1, i2, i3, i4);
        yield return new SmallIndexSet(i1, i2, i3, i5);
        yield return new SmallIndexSet(i1, i2, i4, i5);
        yield return new SmallIndexSet(i1, i3, i4, i5);
        yield return new SmallIndexSet(i2, i3, i4, i5);
        yield return new SmallIndexSet(i1, i2, i3, i6);
        yield return new SmallIndexSet(i1, i2, i4, i6);
        yield return new SmallIndexSet(i1, i3, i4, i6);
        yield return new SmallIndexSet(i2, i3, i4, i6);
        yield return new SmallIndexSet(i1, i2, i5, i6);
        yield return new SmallIndexSet(i1, i3, i5, i6);
        yield return new SmallIndexSet(i2, i3, i5, i6);
        yield return new SmallIndexSet(i1, i4, i5, i6);
        yield return new SmallIndexSet(i2, i4, i5, i6);
        yield return new SmallIndexSet(i3, i4, i5, i6);
        yield return new SmallIndexSet(i1, i2, i3, i7);
        yield return new SmallIndexSet(i1, i2, i4, i7);
        yield return new SmallIndexSet(i1, i3, i4, i7);
        yield return new SmallIndexSet(i2, i3, i4, i7);
        yield return new SmallIndexSet(i1, i2, i5, i7);
        yield return new SmallIndexSet(i1, i3, i5, i7);
        yield return new SmallIndexSet(i2, i3, i5, i7);
        yield return new SmallIndexSet(i1, i4, i5, i7);
        yield return new SmallIndexSet(i2, i4, i5, i7);
        yield return new SmallIndexSet(i3, i4, i5, i7);
        yield return new SmallIndexSet(i1, i2, i6, i7);
        yield return new SmallIndexSet(i1, i3, i6, i7);
        yield return new SmallIndexSet(i2, i3, i6, i7);
        yield return new SmallIndexSet(i1, i4, i6, i7);
        yield return new SmallIndexSet(i2, i4, i6, i7);
        yield return new SmallIndexSet(i3, i4, i6, i7);
        yield return new SmallIndexSet(i1, i5, i6, i7);
        yield return new SmallIndexSet(i2, i5, i6, i7);
        yield return new SmallIndexSet(i3, i5, i6, i7);
        yield return new SmallIndexSet(i4, i5, i6, i7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets75()
    {
        var i1 = (int)(_value & Mask7);
        var i2 = (int)((_value >> Mask7SizeX1) & Mask7);
        var i3 = (int)((_value >> Mask7SizeX2) & Mask7);
        var i4 = (int)((_value >> Mask7SizeX3) & Mask7);
        var i5 = (int)((_value >> Mask7SizeX4) & Mask7);
        var i6 = (int)((_value >> Mask7SizeX5) & Mask7);
        var i7 = (int)(_value >> Mask7SizeX6);

        yield return new SmallIndexSet(i1, i2, i3, i4, i5);
        yield return new SmallIndexSet(i1, i2, i3, i4, i6);
        yield return new SmallIndexSet(i1, i2, i3, i5, i6);
        yield return new SmallIndexSet(i1, i2, i4, i5, i6);
        yield return new SmallIndexSet(i1, i3, i4, i5, i6);
        yield return new SmallIndexSet(i2, i3, i4, i5, i6);
        yield return new SmallIndexSet(i1, i2, i3, i4, i7);
        yield return new SmallIndexSet(i1, i2, i3, i5, i7);
        yield return new SmallIndexSet(i1, i2, i4, i5, i7);
        yield return new SmallIndexSet(i1, i3, i4, i5, i7);
        yield return new SmallIndexSet(i2, i3, i4, i5, i7);
        yield return new SmallIndexSet(i1, i2, i3, i6, i7);
        yield return new SmallIndexSet(i1, i2, i4, i6, i7);
        yield return new SmallIndexSet(i1, i3, i4, i6, i7);
        yield return new SmallIndexSet(i2, i3, i4, i6, i7);
        yield return new SmallIndexSet(i1, i2, i5, i6, i7);
        yield return new SmallIndexSet(i1, i3, i5, i6, i7);
        yield return new SmallIndexSet(i2, i3, i5, i6, i7);
        yield return new SmallIndexSet(i1, i4, i5, i6, i7);
        yield return new SmallIndexSet(i2, i4, i5, i6, i7);
        yield return new SmallIndexSet(i3, i4, i5, i6, i7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets76()
    {
        var i1 = (int)(_value & Mask7);
        var i2 = (int)((_value >> Mask7SizeX1) & Mask7);
        var i3 = (int)((_value >> Mask7SizeX2) & Mask7);
        var i4 = (int)((_value >> Mask7SizeX3) & Mask7);
        var i5 = (int)((_value >> Mask7SizeX4) & Mask7);
        var i6 = (int)((_value >> Mask7SizeX5) & Mask7);
        var i7 = (int)(_value >> Mask7SizeX6);

        yield return new SmallIndexSet(i1, i2, i3, i4, i5, i6);
        yield return new SmallIndexSet(i1, i2, i3, i4, i5, i7);
        yield return new SmallIndexSet(i1, i2, i3, i4, i6, i7);
        yield return new SmallIndexSet(i1, i2, i3, i5, i6, i7);
        yield return new SmallIndexSet(i1, i2, i4, i5, i6, i7);
        yield return new SmallIndexSet(i1, i3, i4, i5, i6, i7);
        yield return new SmallIndexSet(i2, i3, i4, i5, i6, i7);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets77()
    {
        var i1 = (int)(_value & Mask7);
        var i2 = (int)((_value >> Mask7SizeX1) & Mask7);
        var i3 = (int)((_value >> Mask7SizeX2) & Mask7);
        var i4 = (int)((_value >> Mask7SizeX3) & Mask7);
        var i5 = (int)((_value >> Mask7SizeX4) & Mask7);
        var i6 = (int)((_value >> Mask7SizeX5) & Mask7);
        var i7 = (int)(_value >> Mask7SizeX6);

        yield return new SmallIndexSet(i1, i2, i3, i4, i5, i6, i7);
    }


    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets0(int k)
    {
        return k switch
        {
            0 => GetSubsets00(),
            _ => []
        };
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets1(int k)
    {
        return k switch
        {
            0 => GetSubsets10(),
            1 => GetSubsets11(),
            _ => []
        };
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets2(int k)
    {
        return k switch
        {
            0 => GetSubsets20(),
            1 => GetSubsets21(),
            2 => GetSubsets22(),
            _ => []
        };
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets3(int k)
    {
        return k switch
        {
            0 => GetSubsets30(),
            1 => GetSubsets31(),
            2 => GetSubsets32(),
            3 => GetSubsets33(),
            _ => []
        };
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets4(int k)
    {
        return k switch
        {
            0 => GetSubsets40(),
            1 => GetSubsets41(),
            2 => GetSubsets42(),
            3 => GetSubsets43(),
            4 => GetSubsets44(),
            _ => []
        };
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets5(int k)
    {
        return k switch
        {
            0 => GetSubsets50(),
            1 => GetSubsets51(),
            2 => GetSubsets52(),
            3 => GetSubsets53(),
            4 => GetSubsets54(),
            5 => GetSubsets55(),
            _ => []
        };
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets6(int k)
    {
        return k switch
        {
            0 => GetSubsets60(),
            1 => GetSubsets61(),
            2 => GetSubsets62(),
            3 => GetSubsets63(),
            4 => GetSubsets64(),
            5 => GetSubsets65(),
            6 => GetSubsets66(),
            _ => []
        };
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets7(int k)
    {
        return k switch
        {
            0 => GetSubsets70(),
            1 => GetSubsets71(),
            2 => GetSubsets72(),
            3 => GetSubsets73(),
            4 => GetSubsets74(),
            5 => GetSubsets75(),
            6 => GetSubsets76(),
            7 => GetSubsets77(),
            _ => []
        };
    }
    

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets0()
    {
        return GetSubsets00();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets1()
    {
        return GetSubsets10()
            .Concat(GetSubsets11());
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets2()
    {
        return GetSubsets20()
            .Concat(GetSubsets21())
            .Concat(GetSubsets22());
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets3()
    {
        return GetSubsets30()
            .Concat(GetSubsets31())
            .Concat(GetSubsets32())
            .Concat(GetSubsets33());
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets4()
    {
        return GetSubsets40()
            .Concat(GetSubsets41())
            .Concat(GetSubsets42())
            .Concat(GetSubsets43())
            .Concat(GetSubsets44());
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets5()
    {
        return GetSubsets50()
            .Concat(GetSubsets51())
            .Concat(GetSubsets52())
            .Concat(GetSubsets53())
            .Concat(GetSubsets54())
            .Concat(GetSubsets55());
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets6()
    {
        return GetSubsets60()
            .Concat(GetSubsets61())
            .Concat(GetSubsets62())
            .Concat(GetSubsets63())
            .Concat(GetSubsets64())
            .Concat(GetSubsets65())
            .Concat(GetSubsets66());
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IEnumerable<SmallIndexSet> GetSubsets7()
    {
        return GetSubsets70()
            .Concat(GetSubsets71())
            .Concat(GetSubsets72())
            .Concat(GetSubsets73())
            .Concat(GetSubsets74())
            .Concat(GetSubsets75())
            .Concat(GetSubsets76())
            .Concat(GetSubsets77());
    }
    

    /// <summary>
    /// Yields each index of the set as a singleton (unit) index set.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<SmallIndexSet> GetUnitSubsets()
    {
        return Count switch
        {
            1 => GetSubsets11(),
            2 => GetSubsets21(),
            3 => GetSubsets31(),
            4 => GetSubsets41(),
            5 => GetSubsets51(),
            6 => GetSubsets61(),
            7 => GetSubsets71(),
            _ => []
        };
    }

    /// <summary>
    /// Enumerates all subsets of size <paramref name="k"/>.
    /// Values of k outside [0, Count] produce an empty enumeration.
    /// </summary>
    /// <param name="k">The desired subset size.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<SmallIndexSet> GetSubsets(int k)
    {
        return Count switch
        {
            0 => GetSubsets0(k),
            1 => GetSubsets1(k),
            2 => GetSubsets2(k),
            3 => GetSubsets3(k),
            4 => GetSubsets4(k),
            5 => GetSubsets5(k),
            6 => GetSubsets6(k),
            7 => GetSubsets7(k),
            _ => []
        };
    }

    /// <summary>
    /// Enumerates all 2^Count subsets of this set, grouped by increasing size.
    /// </summary>
    /// <remarks>
    /// This enumeration order intentionally differs from
    /// <see cref="IndexSet.GetSubsets()"/>, which enumerates in descending order
    /// (full set first, empty set last). This is documented behavior of both types.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<SmallIndexSet> GetSubsets()
    {
        return Count switch
        {
            0 => GetSubsets0(),
            1 => GetSubsets1(),
            2 => GetSubsets2(),
            3 => GetSubsets3(),
            4 => GetSubsets4(),
            5 => GetSubsets5(),
            6 => GetSubsets6(),
            7 => GetSubsets7(),
            _ => []
        };
    }
    
    /// <summary>
    /// Enumerates all subsets of exactly the given size.
    /// Values outside [0, Count] produce an empty enumeration.
    /// </summary>
    /// <param name="size">The desired subset size.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<SmallIndexSet> GetSubsetsOfSize(int size)
    {
        return Count switch
        {
            0 => GetSubsets0(size),
            1 => GetSubsets1(size),
            2 => GetSubsets2(size),
            3 => GetSubsets3(size),
            4 => GetSubsets4(size),
            5 => GetSubsets5(size),
            6 => GetSubsets6(size),
            7 => GetSubsets7(size),
            _ => []
        };
    }

    /// <summary>
    /// Enumerates all subsets of size in the range [0, maxSize].
    /// </summary>
    /// <param name="maxSize">The maximum subset size (inclusive).</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<SmallIndexSet> GetSubsetsOfSizeInRange(int maxSize)
    {
        var k2 = int.Min(maxSize, Count);

        for (var k = 0; k <= k2; k++)
        {
            foreach (var subset in GetSubsets(k))
                yield return subset;
        }
    }

    /// <summary>
    /// Enumerates all subsets whose size lies in the inclusive range [minSize, maxSize].
    /// </summary>
    /// <param name="minSize">The minimum subset size (inclusive).</param>
    /// <param name="maxSize">The maximum subset size (inclusive).</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<SmallIndexSet> GetSubsetsOfSizeInRange(int minSize, int maxSize)
    {
        var k1 = int.Max(minSize, 0);
        var k2 = int.Min(maxSize, Count);

        for (var k = k1; k <= k2; k++)
        {
            foreach (var subset in GetSubsets(k))
                yield return subset;
        }
    }


    /// <summary>
    /// Converts the set to a signed 32-bit bit pattern; valid only when every index is &lt; 31.
    /// Returns 0 for the empty set.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the set cannot be represented as a 32-bit signed pattern.
    /// </exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int ToInt32()
    {
        if (IsEmptySet) return 0;

        return IsUInt64Set && LastIndex < 31
            ? this.Aggregate(0, (result, index) => result | (1 << index))
            : throw new InvalidOperationException();
    }

    /// <summary>
    /// Converts the set to an unsigned 32-bit bit pattern; valid only when every index is &lt; 32.
    /// Returns 0 for the empty set.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the set cannot be represented as a 32-bit unsigned pattern.
    /// </exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public uint ToUInt32()
    {
        if (IsEmptySet) return 0u;

        return IsUInt64Set && LastIndex < 32
            ? this.Aggregate(0u, (result, index) => result | (1u << index))
            : throw new InvalidOperationException();
    }

    /// <summary>
    /// Converts the set to a signed 64-bit bit pattern; valid only when every index is &lt; 63.
    /// Returns 0 for the empty set.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the set cannot be represented as a 64-bit signed pattern.
    /// </exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public long ToInt64()
    {
        if (IsEmptySet) return 0L;

        return IsUInt64Set && LastIndex < 63
            ? this.Aggregate(0L, (result, index) => result | (1L << index))
            : throw new InvalidOperationException();
    }

    /// <summary>
    /// Converts the set to an unsigned 64-bit bit pattern; valid only when all indices are &lt; 64.
    /// Returns 0 for the empty set.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the set cannot be represented as a 64-bit unsigned pattern.
    /// </exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ulong ToUInt64()
    {
        if (IsEmptySet) return 0UL;

        return IsUInt64Set
            ? this.Aggregate(0UL, (result, index) => result | (1UL << index))
            : throw new InvalidOperationException();
    }

    /// <summary>
    /// Attempts to obtain the 64-bit bit pattern of the set.
    /// </summary>
    /// <returns>(true, pattern) on success; (false, 0) when the set does not fit in 64 bits.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public (bool found, ulong bitPattern) TryGetUInt64()
    {
        return IsUInt64Set
            ? (true, this.Aggregate(0UL, (result, index) => result | (1UL << index)))
            : (false, 0UL);
    }


    /// <summary>
    /// https://en.wikipedia.org/wiki/Combinatorial_number_system
    /// </summary>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int DecodeCombinadicToInt32()
    {
        return checked((int)DecodeCombinadicToUInt64());
    }

    /// <summary>
    /// https://en.wikipedia.org/wiki/Combinatorial_number_system
    /// </summary>
    /// <returns></returns>
    public ulong DecodeCombinadicToUInt64()
    {
        if (IsEmptySet) return 0;
        if (IsUnitSet) return (ulong)FirstIndex;

        var intValue = 0UL;

        for (var i = 0; i < Count; i++)
            intValue += this[i].GetBinomialCoefficient(i + 1);

        return intValue;
    }


    /// <summary>
    /// Determines whether the given index is a member of this set.
    /// </summary>
    /// <param name="index">The index to test.</param>
    /// <returns>True when the index is in the set.</returns>
    public bool SetContains(int index)
    {
        var low = 0;
        var high = Count - 1;

        while (low <= high)
        {
            var mid = (int)((uint)low + (uint)(high - low) / 2);
            var midValue = this[mid];

            if (midValue < index)
                low = mid + 1;
            else if (midValue > index)
                high = mid - 1;
            else
                return true; // Found
        }

        return false; // Not found, return bitwise complement of insertion point
    }

    /// <summary>
    /// Determines whether this set consists of exactly the single given index.
    /// </summary>
    /// <param name="index">The index to test.</param>
    /// <returns>True when the set equals {index}.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool SetContainsSingleIndex(int index)
    {
        return Count == 1 && this[0] == index;
    }

    /// <summary>
    /// Determines whether this set is a subset of the given set.
    /// </summary>
    /// <param name="indexSet2">The potential superset.</param>
    /// <returns>True when all indices of this set occur in indexSet2.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool SetIsSubsetOf(SmallIndexSet indexSet2)
    {
        return indexSet2.SetIsSupersetOf(this);
    }

    /// <summary>
    /// Determines whether this set is a superset of the given set.
    /// Every set is a superset of the empty set.
    /// </summary>
    /// <param name="indexSet2">The potential subset.</param>
    /// <returns>True when all indices of indexSet2 occur in this set.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool SetIsSupersetOf(SmallIndexSet indexSet2)
    {
        return SmallIndexSetUtils.IsSuperset(this, indexSet2);
    }

    /// <summary>
    /// Determines whether this set contains all indices of the given set.
    /// Every set contains the empty set.
    /// </summary>
    /// <param name="indexSet2">The potential subset.</param>
    /// <returns>True when this set is a superset of indexSet2.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool SetContains(SmallIndexSet indexSet2)
    {
        return SmallIndexSetUtils.Contains(this, indexSet2);
    }

    /// <summary>
    /// Determines whether this set shares at least one index with the given set.
    /// </summary>
    /// <param name="indexSet2">The other set.</param>
    /// <returns>True when the sets overlap.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool SetOverlaps(SmallIndexSet indexSet2)
    {
        return SmallIndexSetUtils.Overlaps(this, indexSet2);
    }


    /// <summary>
    /// Maps every index through a function and returns the distinct sorted result.
    /// The empty set maps to itself.
    /// </summary>
    /// <param name="indexMapping">A function from old index to new index.</param>
    /// <returns>The mapped index set.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public SmallIndexSet MapIndicesByValue(Func<int, int> indexMapping)
    {
        if (IsEmptySet) return this;

        return Create(
            GetIndices().Select(indexMapping).Distinct().OrderBy(i => i).ToArray()
        );
    }

    /// <summary>
    /// Maps every index through a function that also receives the 0-based ordinal
    /// position of the index, and returns the distinct sorted result.
    /// </summary>
    /// <param name="indexMapping">A function of (order, index) returning the new index.</param>
    /// <returns>The mapped index set.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public SmallIndexSet MapIndicesByOrderValue(Func<int, int, int> indexMapping)
    {
        if (IsEmptySet) return this;

        return Create(
            GetIndices().Select((index, order) => indexMapping(order, index)).Distinct().OrderBy(i => i).ToArray()
        );
    }

    /// <summary>
    /// Shifts every index by the given signed offset; the empty set is returned unchanged.
    /// </summary>
    /// <param name="offset">The signed shift amount.</param>
    /// <returns>The shifted index set.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the shifted indices would leave the range [0, int.MaxValue].
    /// </exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public SmallIndexSet ShiftIndices(int offset)
    {
        if (IsEmptySet || offset == 0) return this;

        if ((long)FirstIndex + offset < 0L || (long)LastIndex + offset > int.MaxValue)
            throw new InvalidOperationException("Shift operation would result in indices outside the valid range.");

        return Count switch
        {
            0 => this,

            1 => new SmallIndexSet(
                (int)_value + offset
            ),

            2 => new SmallIndexSet(
                (int)(_value & Mask2) + offset,
                (int)(_value >> Mask2SizeX1) + offset
            ),

            3 => new SmallIndexSet(
                (int)(_value & Mask3) + offset,
                (int)((_value >> Mask3SizeX1) & Mask3) + offset,
                (int)(_value >> Mask3SizeX2) + offset
            ),

            4 => new SmallIndexSet(
                (int)(_value & Mask4) + offset,
                (int)((_value >> Mask4SizeX1) & Mask4) + offset,
                (int)((_value >> Mask4SizeX2) & Mask4) + offset,
                (int)(_value >> Mask4SizeX3) + offset
            ),

            5 => new SmallIndexSet(
                (int)(_value & Mask5) + offset,
                (int)((_value >> Mask5SizeX1) & Mask5) + offset,
                (int)((_value >> Mask5SizeX2) & Mask5) + offset,
                (int)((_value >> Mask5SizeX3) & Mask5) + offset,
                (int)(_value >> Mask5SizeX4) + offset
            ),

            6 => new SmallIndexSet(
                (int)(_value & Mask6) + offset,
                (int)((_value >> Mask6SizeX1) & Mask6) + offset,
                (int)((_value >> Mask6SizeX2) & Mask6) + offset,
                (int)((_value >> Mask6SizeX3) & Mask6) + offset,
                (int)((_value >> Mask6SizeX4) & Mask6) + offset,
                (int)(_value >> Mask6SizeX5) + offset
            ),

            7 => new SmallIndexSet(
                (int)(_value & Mask7) + offset,
                (int)((_value >> Mask7SizeX1) & Mask7) + offset,
                (int)((_value >> Mask7SizeX2) & Mask7) + offset,
                (int)((_value >> Mask7SizeX3) & Mask7) + offset,
                (int)((_value >> Mask7SizeX4) & Mask7) + offset,
                (int)((_value >> Mask7SizeX5) & Mask7) + offset,
                (int)(_value >> Mask7SizeX6) + offset
            ),

            _ => throw new NotSupportedException()
        };
    }


    /// <summary>
    /// Inserts the given index into the set.
    /// </summary>
    /// <param name="index">The index to insert.</param>
    /// <returns>The set with the index inserted.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the index is already present.</exception>
    public SmallIndexSet Insert(int index)
    {
        var indexArray = GetInternalIndexArray();

        // Step 1: Binary search to find index
        var indexPosition = TryGetIndexPosition(index);

        if (indexPosition >= 0)
        {
            // Value already exists
            throw new InvalidOperationException();
        }

        // Value not found; compute insertion point
        var insertionIndex = ~indexPosition;

        // Step 2: Allocate new buffer
        var buffer = new int[indexArray.Length + 1];

        // Step 3: Copy prefix
        if (insertionIndex > 0)
            indexArray[..insertionIndex].CopyTo(buffer, 0);

        // Step 4: Insert new index
        buffer[insertionIndex] = index;

        // Step 5: Copy suffix
        if (insertionIndex < indexArray.Length)
            indexArray[insertionIndex..].CopyTo(buffer, insertionIndex + 1);

        return Create(buffer);
    }

    /// <summary>
    /// Inserts the given index if absent; otherwise returns this set unchanged.
    /// </summary>
    /// <param name="index">The index to insert.</param>
    /// <returns>The resulting index set.</returns>
    public SmallIndexSet TryInsert(int index)
    {
        var indexArray = GetInternalIndexArray();

        // Step 1: Binary search to find index
        var indexPosition = TryGetIndexPosition(index);

        if (indexPosition >= 0)
        {
            // Value already exists
            return this;
        }

        // Value not found; compute insertion point
        var insertionIndex = ~indexPosition;

        // Step 2: Allocate new buffer
        var buffer = new int[indexArray.Length + 1];

        // Step 3: Copy prefix
        if (insertionIndex > 0)
            indexArray[..insertionIndex].CopyTo(buffer, 0);

        // Step 4: Insert new index
        buffer[insertionIndex] = index;

        // Step 5: Copy suffix
        if (insertionIndex < indexArray.Length)
            indexArray[insertionIndex..].CopyTo(buffer, insertionIndex + 1);

        return Create(buffer);
    }

    /// <summary>
    /// Removes the given index from the set.
    /// </summary>
    /// <param name="index">The index to remove.</param>
    /// <returns>The set with the index removed.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the index is not present.</exception>
    public SmallIndexSet Remove(int index)
    {
        // Step 1: Binary search to find indexPosition
        var indexPosition = TryGetIndexPosition(index);

        if (indexPosition < 0)
        {
            // Value doesn't exist
            throw new InvalidOperationException();
        }

        // Step 2: Allocate new buffer
        var buffer = new int[Count - 1];

        // Step 3: Copy prefix
        var indexArray = GetInternalIndexArray();
        if (indexPosition > 0)
            indexArray[..indexPosition].CopyTo(buffer, 0);

        // Step 4: Copy suffix
        if (indexPosition < Count - 1)
            indexArray[(indexPosition + 1)..].CopyTo(buffer, indexPosition);

        return Create(buffer);
    }

    /// <summary>
    /// Removes the given index if present; otherwise returns this set unchanged.
    /// </summary>
    /// <param name="index">The index to remove.</param>
    /// <returns>The resulting index set.</returns>
    public SmallIndexSet TryRemove(int index)
    {
        // Step 1: Binary search to find indexPosition
        var indexPosition = TryGetIndexPosition(index);

        if (indexPosition < 0)
        {
            // Value doesn't exist
            return this;
        }

        // Step 2: Allocate new buffer
        var buffer = new int[Count - 1];

        // Step 3: Copy prefix
        var indexArray = GetInternalIndexArray();
        if (indexPosition > 0)
            indexArray[..indexPosition].CopyTo(buffer, 0);

        // Step 4: Copy suffix
        if (indexPosition < Count - 1)
            indexArray[(indexPosition + 1)..].CopyTo(buffer, indexPosition);

        return Create(buffer);
    }


    /// <summary>
    /// Intersects this set with a single index: yields {index2} when present, else the empty set.
    /// </summary>
    /// <param name="index2">The index to intersect with.</param>
    /// <returns>The intersection result.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public SmallIndexSet SetIntersect(int index2)
    {
        Debug.Assert(index2 >= 0);

        return SetContains(index2) ? Create(index2) : EmptySet;
    }

    /// <summary>
    /// Computes the intersection of this set with the given set.
    /// </summary>
    /// <param name="indexSet2">The other set.</param>
    /// <returns>The common indices.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public SmallIndexSet SetIntersect(SmallIndexSet indexSet2)
    {
        return SmallIndexSetUtils.Intersect(this, indexSet2);
    }


    /// <summary>
    /// Adds the given index to this set (union with a singleton set).
    /// </summary>
    /// <param name="index2">The index to add.</param>
    /// <returns>The union result.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public SmallIndexSet SetUnion(int index2)
    {
        Debug.Assert(index2 >= 0);

        return SmallIndexSetUtils.Join(this, index2);
    }

    /// <summary>
    /// Computes the union of this set with the given set.
    /// </summary>
    /// <param name="indexSet2">The other set.</param>
    /// <returns>The union result.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public SmallIndexSet SetUnion(SmallIndexSet indexSet2)
    {
        return SmallIndexSetUtils.Join(this, indexSet2);
    }


    /// <summary>
    /// Computes the symmetric difference with a single index: toggles membership of index2.
    /// </summary>
    /// <param name="index2">The index to toggle.</param>
    /// <returns>The symmetric difference.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public SmallIndexSet SetMerge(int index2)
    {
        Debug.Assert(index2 >= 0);

        return SmallIndexSetUtils.Merge(this, index2);
    }

    /// <summary>
    /// Computes the symmetric difference of this set with the given set.
    /// </summary>
    /// <param name="indexSet2">The other set.</param>
    /// <returns>The symmetric difference.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public SmallIndexSet SetMerge(SmallIndexSet indexSet2)
    {
        return SmallIndexSetUtils.Merge(this, indexSet2);
    }


    /// <summary>
    /// Removes the given index from this set if present.
    /// </summary>
    /// <param name="index2">The index to remove.</param>
    /// <returns>The difference result.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public SmallIndexSet SetDifference(int index2)
    {
        return TryRemove(index2);
    }

    /// <summary>
    /// Computes the difference of this set and the given set (indices of this set absent from indexSet2).
    /// </summary>
    /// <param name="indexSet2">The set to subtract.</param>
    /// <returns>The difference result.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public SmallIndexSet SetDifference(SmallIndexSet indexSet2)
    {
        return SmallIndexSetUtils.Difference(this, indexSet2);
    }


    /// <summary>
    /// Computes the number of adjacent swaps needed to merge this set with the given operand,
    /// i.e. to sort the concatenation of both index sequences.
    /// </summary>
    /// <param name="index2">The single index to merge with.</param>
    /// <returns>The swap count.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int SetCountSwaps(int index2)
    {
        Debug.Assert(index2 >= 0);

        return SmallIndexSetUtils.CountSwaps(this, index2);
    }

    /// <summary>
    /// Computes the number of adjacent swaps needed to merge this set with the given operand,
    /// i.e. to sort the concatenation of both index sequences.
    /// </summary>
    /// <param name="indexSet2">The set to merge with.</param>
    /// <returns>The swap count.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int SetCountSwaps(SmallIndexSet indexSet2)
    {
        return SmallIndexSetUtils.CountSwaps(this, indexSet2);
    }

    /// <summary>
    /// Computes the number of adjacent swaps needed to sort the concatenation of this set
    /// with itself; equals Count*(Count-1)/2.
    /// </summary>
    /// <returns>The swap count.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int SetCountSwapsWithSelf()
    {
        return SmallIndexSetUtils.CountSwapsWithSelf(this);
    }


    /// <summary>
    /// Merges this set with the given operand while counting the adjacent swaps
    /// performed by the merge-sort network.
    /// </summary>
    /// <param name="index2">The single index to merge with.</param>
    /// <returns>The swap count and the merged (symmetric-difference) set.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public (int swapCount, SmallIndexSet mergedIndexSet) SetMergeCountSwaps(int index2)
    {
        Debug.Assert(index2 >= 0);

        return SmallIndexSetUtils.MergeCountSwaps(this, index2);
    }

    /// <summary>
    /// Merges this set with the given operand while counting the adjacent swaps
    /// performed by the merge-sort network.
    /// </summary>
    /// <param name="indexSet2">The set to merge with.</param>
    /// <returns>The swap count and the merged (symmetric-difference) set.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public (int swapCount, SmallIndexSet mergedIndexSet) SetMergeCountSwaps(SmallIndexSet indexSet2)
    {
        return SmallIndexSetUtils.MergeCountSwaps(this, indexSet2);
    }


    /// <summary>
    /// Merges this set with the given operand while counting the adjacent swaps and
    /// additionally tracking the common (intersection) indices.
    /// </summary>
    /// <param name="index2">The single index to merge with.</param>
    /// <returns>The swap count, the merged set, and the common set.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public (int swapCount, SmallIndexSet mergedIndexSet, SmallIndexSet commonIndexSet) SetMergeCountSwapsTrackCommon(int index2)
    {
        Debug.Assert(index2 >= 0);

        return SmallIndexSetUtils.MergeCountSwapsTrackCommon(this, index2);
    }

    /// <summary>
    /// Merges this set with the given operand while counting the adjacent swaps and
    /// additionally tracking the common (intersection) indices.
    /// </summary>
    /// <param name="indexSet2">The set to merge with.</param>
    /// <returns>The swap count, the merged set, and the common set.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public (int swapCount, SmallIndexSet mergedIndexSet, SmallIndexSet commonIndexSet) SetMergeCountSwapsTrackCommon(SmallIndexSet indexSet2)
    {
        return SmallIndexSetUtils.MergeCountSwapsTrackCommon(this, indexSet2);
    }


    /// <summary>
    /// Splits the set into its first index (as a unit set) and the remaining indices.
    /// </summary>
    /// <returns>The unit set and the remaining set.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the set is empty.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public (SmallIndexSet unitIndexSet, SmallIndexSet remainingIndexSet) SplitByFirstIndex()
    {
        if (IsEmptySet)
            throw new InvalidOperationException();

        if (IsUnitSet)
            return (this, EmptySet);

        var firstIndex = FirstIndex;
        var unitIndexSet = Create(firstIndex);
        var remainingIndexSet = Remove(firstIndex);

        return (unitIndexSet, remainingIndexSet);
    }

    /// <summary>
    /// Splits the set into its last index (as a unit set) and the remaining indices.
    /// </summary>
    /// <returns>The unit set and the remaining set.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the set is empty.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public (SmallIndexSet unitIndexSet, SmallIndexSet remainingIndexSet) SplitByLastIndex()
    {
        if (IsEmptySet)
            throw new InvalidOperationException();

        if (IsUnitSet)
            return (this, EmptySet);

        var lastIndex = LastIndex;
        var unitIndexSet = Create(lastIndex);
        var remainingIndexSet = Remove(lastIndex);

        return (unitIndexSet, remainingIndexSet);
    }


    /// <summary>
    /// Returns an enumerator over the indices in ascending order.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerator<int> GetEnumerator()
    {
        return GetIndices().GetEnumerator();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    /// <summary>
    /// Returns a string of the form <c>SmallIndexSet&lt;a, b, c&gt;</c>.
    /// </summary>
    /// <remarks>
    /// This format intentionally differs from <see cref="IndexSet.ToString"/>, which
    /// produces <c>&lt;a, b, c&gt;</c> without a type-name prefix. This is documented
    /// behavior of both types.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override string ToString()
    {
        return GetIndices()
            .Select(i => i.ToString())
            .ConcatenateText(
                ", ",
                "SmallIndexSet<",
                ">"
            );
    }
}