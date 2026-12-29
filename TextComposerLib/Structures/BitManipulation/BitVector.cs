using System.Collections;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace TextComposerLib.Structures.BitManipulation;

/// <summary>
/// A fixed-size vector of boolean values stored as a dense array of 64-bit words.
/// Bit position 0 is the least significant bit of the first word.
/// </summary>
public sealed class BitVector :
    IReadOnlyList<bool>
{
    /// <summary>
    /// Create a bit vector with the given number of 64-bit words, all bits set to true
    /// </summary>
    /// <param name="wordCount">The number of 64-bit words in the vector</param>
    /// <returns>The all-true bit vector</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static BitVector CreateAllTrue(int wordCount)
    {
        return new BitVector(
            Enumerable.Repeat(ulong.MaxValue, wordCount).ToArray()
        );
    }

    /// <summary>
    /// Create a bit vector with the given number of 64-bit words, all bits set to false
    /// </summary>
    /// <param name="wordCount">The number of 64-bit words in the vector</param>
    /// <returns>The all-false bit vector</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static BitVector CreateAllFalse(int wordCount)
    {
        return new BitVector(
            new ulong[wordCount]
        );
    }

    /// <summary>
    /// Create a bit vector from a sequence of boolean values. The first value of the sequence
    /// maps to bit position 0 (the least significant bit of the first word)
    /// </summary>
    /// <param name="booleanList">The sequence of boolean values</param>
    /// <returns>The created bit vector</returns>
    public static BitVector Create(IEnumerable<bool> booleanList)
    {
        var wordArray = new List<ulong>();
        var word = 0UL;

        var i = 0;

        foreach (var booleanValue in booleanList)
        {
            if (booleanValue)
                word |= 1UL << i;

            i++;

            if (i < 64) continue;

            i = 0;
            wordArray.Add(word);
            word = 0UL;
        }

        if (i > 0)
            wordArray.Add(word);

        return new BitVector(wordArray.ToArray());
    }

    /// <summary>
    /// Create a bit vector with random bit contents using the given random generator
    /// </summary>
    /// <param name="wordCount">The number of 64-bit words in the vector</param>
    /// <param name="randomGenerator">The random generator used to fill the words</param>
    /// <returns>The random bit vector</returns>
    public static BitVector CreateRandom(int wordCount, System.Random randomGenerator)
    {
        var wordArray = new ulong[wordCount];

        for (var i = 0; i < wordCount; i++)
            wordArray[i] = (ulong)randomGenerator.NextInt64();

        return new BitVector(wordArray);
    }


    /// <summary>
    /// Compute the bitwise complement of all bits of the given bit vector
    /// </summary>
    /// <param name="v1">The operand bit vector</param>
    /// <returns>A new bit vector holding the complement of the operand</returns>
    public static BitVector operator ~(BitVector v1)
    {
        var wordArray = new ulong[v1.WordCount];

        for (var i = 0; i < v1.WordCount; i++)
            wordArray[i] = ~v1._wordArray[i];

        return new BitVector(wordArray);
    }

    /// <summary>
    /// Compute the bitwise AND of two equally-sized bit vectors
    /// </summary>
    /// <param name="v1">The first operand</param>
    /// <param name="v2">The second operand</param>
    /// <returns>A new bit vector holding the bitwise AND of the operands</returns>
    public static BitVector operator &(BitVector v1, BitVector v2)
    {
        Debug.Assert(
            v1.WordCount == v2.WordCount
        );

        var wordArray = new ulong[v1.WordCount];

        for (var i = 0; i < v1.WordCount; i++)
            wordArray[i] = v1._wordArray[i] & v2._wordArray[i];

        return new BitVector(wordArray);
    }

    /// <summary>
    /// Compute the bitwise OR of two equally-sized bit vectors
    /// </summary>
    /// <param name="v1">The first operand</param>
    /// <param name="v2">The second operand</param>
    /// <returns>A new bit vector holding the bitwise OR of the operands</returns>
    public static BitVector operator |(BitVector v1, BitVector v2)
    {
        Debug.Assert(
            v1.WordCount == v2.WordCount
        );

        var wordArray = new ulong[v1.WordCount];

        for (var i = 0; i < v1.WordCount; i++)
            wordArray[i] = v1._wordArray[i] | v2._wordArray[i];

        return new BitVector(wordArray);
    }

    /// <summary>
    /// Compute the bitwise XOR of two equally-sized bit vectors
    /// </summary>
    /// <param name="v1">The first operand</param>
    /// <param name="v2">The second operand</param>
    /// <returns>A new bit vector holding the bitwise XOR of the operands</returns>
    public static BitVector operator ^(BitVector v1, BitVector v2)
    {
        Debug.Assert(
            v1.WordCount == v2.WordCount
        );

        var wordArray = new ulong[v1.WordCount];

        for (var i = 0; i < v1.WordCount; i++)
            wordArray[i] = v1._wordArray[i] ^ v2._wordArray[i];

        return new BitVector(wordArray);
    }


    private readonly ulong[] _wordArray;


    /// <summary>
    /// True if all bits of this vector are set to true
    /// </summary>
    public bool IsAllTrue
        => _wordArray.All(w => w == ulong.MaxValue);

    /// <summary>
    /// True if all bits of this vector are set to false
    /// </summary>
    public bool IsAllFalse
        => _wordArray.All(w => w == 0UL);

    /// <summary>
    /// The number of bits set to true in this vector
    /// </summary>
    public int TrueCount
        => _wordArray.Sum(BitOperations.PopCount);

    /// <summary>
    /// The number of bits set to false in this vector
    /// </summary>
    public int FalseCount
        => Count - TrueCount;

    /// <summary>
    /// The number of 64-bit words in this vector
    /// </summary>
    public int WordCount
        => _wordArray.Length;

    /// <summary>
    /// The total number of bits in this vector (64 times the word count)
    /// </summary>
    public int Count
        => WordCount << 6;

    /// <summary>
    /// Get or set the boolean value of the bit at the given position. Position 0 is the
    /// least significant bit of the first word; no boundary checks are performed
    /// </summary>
    /// <param name="index">The bit position</param>
    /// <returns>True if the bit at the given position is set</returns>
    public bool this[int index]
    {
        get
        {
            var mask = 1UL << (index & 63);

            return (_wordArray[index >> 6] & mask) != 0;
        }
        set
        {
            var mask = 1UL << (index & 63);

            if (value)
                _wordArray[index >> 6] |= mask;
            else
                _wordArray[index >> 6] &= ~mask;
        }
    }


    /// <summary>
    /// Internal constructor that directly adopts the given word array as the bit storage
    /// </summary>
    /// <param name="wordArray">The array of 64-bit words (adopted, not copied)</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal BitVector(ulong[] wordArray)
    {
        _wordArray = wordArray;
    }


    /// <summary>
    /// Enumerate the positions of all bits set to true in this vector, in increasing order
    /// </summary>
    /// <returns>The set bit positions</returns>
    public IEnumerable<int> GetTruePositions()
    {
        for (var i = 0; i < WordCount; i++)
        {
            var firstPosition = i << 6;

            var positionList =
                _wordArray[i]
                    .GetSetBitPositions()
                    .Select(p => p + firstPosition);

            foreach (var position in positionList)
                yield return position;
        }
    }

    /// <summary>
    /// Enumerate the positions of all bits set to false in this vector, in increasing order
    /// </summary>
    /// <returns>The clear bit positions</returns>
    public IEnumerable<int> GetFalsePositions()
    {
        for (var i = 0; i < WordCount; i++)
        {
            var firstPosition = i << 6;

            var positionList =
                (~_wordArray[i])
                    .GetSetBitPositions()
                    .Select(p => p + firstPosition);

            foreach (var position in positionList)
                yield return position;
        }
    }

    /// <summary>
    /// Create an independent copy of this bit vector
    /// </summary>
    /// <returns>The copied bit vector</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public BitVector GetCopy()
    {
        var wordArray = new ulong[WordCount];

        _wordArray.CopyTo(wordArray, 0);

        return new BitVector(wordArray);
    }
    
    /// <summary>
    /// Set all bits of this vector to the given value
    /// </summary>
    /// <param name="value">The value to assign to all bits</param>
    /// <returns>This same vector</returns>
    public BitVector SetAllBits(bool value)
    {
        var word = value ? ulong.MaxValue : 0UL;

        for (var i = 0; i < WordCount; i++)
            _wordArray[i] = word;

        return this;
    }

    /// <summary>
    /// Invert all bits of this vector in place
    /// </summary>
    /// <returns>This same vector</returns>
    public BitVector InPlaceNot()
    {
        for (var i = 0; i < WordCount; i++)
            _wordArray[i] = ~_wordArray[i];

        return this;
    }

    /// <summary>
    /// Compute the bitwise OR of this vector with a second equally-sized vector in place.
    /// When notFlag is true the second operand is complemented before the operation
    /// </summary>
    /// <param name="v2">The second operand</param>
    /// <param name="notFlag">If true, use the complement of the second operand</param>
    /// <returns>This same vector</returns>
    public BitVector InPlaceOr(BitVector v2, bool notFlag = false)
    {
        if (notFlag)
        {
            for (var i = 0; i < WordCount; i++)
                _wordArray[i] |= ~v2._wordArray[i];
        }
        else
        {
            for (var i = 0; i < WordCount; i++)
                _wordArray[i] |= v2._wordArray[i];
        }

        return this;
    }

    /// <summary>
    /// Compute the bitwise AND of this vector with a second equally-sized vector in place.
    /// When notFlag is true the second operand is complemented before the operation
    /// </summary>
    /// <param name="v2">The second operand</param>
    /// <param name="notFlag">If true, use the complement of the second operand</param>
    /// <returns>This same vector</returns>
    public BitVector InPlaceAnd(BitVector v2, bool notFlag = false)
    {
        if (notFlag)
        {
            for (var i = 0; i < WordCount; i++)
                _wordArray[i] &= ~v2._wordArray[i];
        }
        else
        {
            for (var i = 0; i < WordCount; i++)
                _wordArray[i] &= v2._wordArray[i];
        }

        return this;
    }

    /// <summary>
    /// Compute the bitwise XOR of this vector with a second equally-sized vector in place.
    /// When notFlag is true the second operand is complemented before the operation
    /// </summary>
    /// <param name="v2">The second operand</param>
    /// <param name="notFlag">If true, use the complement of the second operand</param>
    /// <returns>This same vector</returns>
    public BitVector InPlaceXor(BitVector v2, bool notFlag = false)
    {
        if (notFlag)
        {
            for (var i = 0; i < WordCount; i++)
                _wordArray[i] ^= ~v2._wordArray[i];
        }
        else
        {
            for (var i = 0; i < WordCount; i++)
                _wordArray[i] ^= v2._wordArray[i];
        }

        return this;
    }

    /// <summary>
    /// Enumerate the boolean values of all bits of this vector in increasing position order
    /// </summary>
    /// <returns>An enumerator over the bit values</returns>
    public IEnumerator<bool> GetEnumerator()
    {
        foreach (var word in _wordArray)
            for (var i = 0; i < 64; i++)
                yield return (word & 1UL << i) != 0;
    }

    /// <summary>
    /// Enumerate the boolean values of all bits of this vector as non-generic objects
    /// </summary>
    /// <returns>A non-generic enumerator over the bit values</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}