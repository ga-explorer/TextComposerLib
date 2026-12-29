using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using TextComposerLib.Structures.BitManipulation;

namespace TextComposerLib.Structures.Combinations;

/// <summary>
/// Utilities for combinadic encoding and decoding over 64-bit integers, backed by a
/// cached <see cref="PascalTriangleUInt64"/> for binomial-coefficient lookups.
/// </summary>
public static class CombinationsUtilsUInt64
{
    private static PascalTriangleUInt64 PascalTriangle { get; }
        = new PascalTriangleUInt64(64);

    /// <summary>
    /// Computes the greatest common divisor of two unsigned 64-bit integers
    /// (Euclid's algorithm). Used to keep binomial coefficient computation
    /// free of intermediate overflow.
    /// </summary>
    private static ulong Gcd(ulong a, ulong b)
    {
        while (b != 0)
        {
            var t = a % b;
            a = b;
            b = t;
        }

        return a;
    }


    /// <summary>The maximum set size supported by the cached Pascal triangle (64).</summary>
    public static int MaxSetSize 
        => PascalTriangle.RowsCount - 1;


    /// <summary>
    /// Returns the largest row index n with C(n, columnIndex) &lt;= value.
    /// </summary>
    /// <param name="value">The value to bound.</param>
    /// <param name="columnIndex">The binomial column index k.</param>
    /// <returns>The maximal row index.</returns>
    public static int GetMaximalRowIndex(ulong value, int columnIndex)
    {
        for (var rowIndex = columnIndex; rowIndex <= MaxSetSize; rowIndex++)
        {
            if (PascalTriangle[rowIndex, columnIndex] > value)
                return rowIndex - 1;
        }

        return MaxSetSize;
    }

    /// <summary>
    /// Decodes a combinadic index into its digits, yielded in decreasing order of significance.
    /// </summary>
    /// <param name="index">The combinadic index; must be &lt; C(64, digitsCount).</param>
    /// <param name="digitsCount">The number of digits; must be in [0, 64].</param>
    /// <returns>The combinadic digits as index positions.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when digitsCount is out of range or index is too large.
    /// </exception>
    public static IEnumerable<int> IndexToCombinadic(this ulong index, int digitsCount)
    {
        if (digitsCount < 0 || digitsCount > MaxSetSize)
            throw new InvalidOperationException();

        if (index >= GetBinomialCoefficient(MaxSetSize, digitsCount))
            throw new InvalidOperationException();
        
        if (digitsCount == 0 && index == 0)
            yield break;

        if (digitsCount == MaxSetSize && index == 0)
        {
            for (var i = 0; i < MaxSetSize; i++)
                yield return i;

            yield break;
        }


        //var combinadicArray = new int[digitsCount];

        while (digitsCount > 0)
        {
            var n = GetMaximalRowIndex(index, digitsCount);

            index -= GetBinomialCoefficient(n, digitsCount);

            digitsCount--;

            yield return n;
            //combinadicArray[digitsCount] = n;
        }

        //return combinadicArray;
    }

    /// <summary>
    /// Decodes a combinadic index into a 64-bit bit pattern with exactly digitsCount set bits.
    /// </summary>
    /// <param name="index">The combinadic index; must be &lt; C(64, digitsCount).</param>
    /// <param name="digitsCount">The number of set bits; must be in [0, 64].</param>
    /// <returns>The combinadic bit pattern.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when digitsCount is out of range or index is too large.
    /// </exception>
    public static ulong IndexToCombinadicPattern(this ulong index, int digitsCount)
    {
        if (digitsCount < 0 || digitsCount > MaxSetSize)
            throw new InvalidOperationException();

        if (index >= GetBinomialCoefficient(MaxSetSize, digitsCount))
            throw new InvalidOperationException();


        if (digitsCount == 0 && index == 0)
            return 0UL;

        if (digitsCount == MaxSetSize && index == 0)
            return ulong.MaxValue;


        var combinadicPattern = 0UL;

        while (digitsCount > 0)
        {
            var n = GetMaximalRowIndex(index, digitsCount);

            index -= GetBinomialCoefficient(n, digitsCount);

            digitsCount--;

            combinadicPattern |= 1ul << n;
        }

        return combinadicPattern;
    }
    
    /// <summary>
    /// Encodes a combinadic bit pattern back into its combinadic index
    /// (the inverse of <see cref="IndexToCombinadicPattern"/>).
    /// </summary>
    /// <param name="combinadicPattern">The bit pattern; each set bit is a combinadic digit.</param>
    /// <returns>The combinadic index.</returns>
    public static ulong CombinadicPatternToIndex(this ulong combinadicPattern)
    {
        var index = 0UL;
        var onesCount = 0;
        var n = 0;

        while (combinadicPattern > 0)
        {
            if ((combinadicPattern & 1UL) != 0)
            {
                onesCount++;

                index += GetBinomialCoefficient(n, onesCount);
            }

            n++;
            combinadicPattern >>= 1;
        }

        return index;
    }
        
    /// <summary>
    /// Encodes a combinadic bit pattern into its combinadic index, additionally
    /// reporting the number of set bits.
    /// </summary>
    /// <param name="combinadicPattern">The bit pattern; each set bit is a combinadic digit.</param>
    /// <param name="onesCount">Receives the number of set bits (the digit count).</param>
    /// <param name="index">Receives the combinadic index.</param>
    public static void CombinadicPatternToIndex(this ulong combinadicPattern, out int onesCount, out ulong index)
    {
        index = 0UL;
        onesCount = 0;

        var n = 0;
        while (combinadicPattern > 0)
        {
            if ((combinadicPattern & 1UL) != 0)
            {
                onesCount++;

                index += GetBinomialCoefficient(n, onesCount);
            }

            n++;
            combinadicPattern >>= 1;
        }
    }

    /// <summary>
    /// Compute the binomial coefficient C(n, k) where n is the set size and k is the subset size
    /// https://www.developertyrone.com/blog/generating-the-mth-lexicographical-element-of-a-mathematical-combination/
    /// </summary>
    /// <param name="setSize"></param>
    /// <param name="subsetSize"></param>
    /// <returns></returns>
    public static ulong ComputeBinomialCoefficient(this int setSize, int subsetSize)
    {
        if (setSize < 0)
            throw new ArgumentOutOfRangeException(nameof(setSize));

        if (subsetSize < 0)
            throw new ArgumentOutOfRangeException(nameof(subsetSize));

        if (setSize < subsetSize)
            return 0;

        if (subsetSize == 0 || setSize == subsetSize)
            return 1;

        ulong delta, iMax;

        if (subsetSize < setSize - subsetSize) // ex: Choose(100,3)
        {
            delta = (ulong)(setSize - subsetSize);
            iMax = (ulong)subsetSize;
        }
        else         // ex: Choose(100,97)
        {
            delta = (ulong)subsetSize;
            iMax = (ulong)(setSize - subsetSize);
        }

        var ans = delta + 1;

        for (var i = 2ul; i <= iMax; ++i)
        {
            //Overflow-safe multiplicative step: ans * (delta + i) / i.
            //The naive product overflows ulong transiently even when the final
            //coefficient is representable (e.g. C(65, 32)); dividing out the
            //gcd of ans and i first keeps the intermediate product equal to the
            //running binomial value, which never exceeds the final result.
            var m = delta + i;

            var g = Gcd(ans, i);
            ans /= g;
            var iLeft = i / g;

            //The remaining factor of i necessarily divides (delta + i) because
            //the step result is always an integer
            if (iLeft > 1)
            {
                g = Gcd(m, iLeft);
                m /= g;
                iLeft /= g;
            }

            checked { ans = ans * m / iLeft; }
        }

        return ans;
    }

    /// <summary>
    /// Compute the binomial coefficient C(n, 2) where n is the set size using the simple relation:
    /// C(n, 2) = n * (n - 1) / 2
    /// </summary>
    /// <param name="setSize"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ulong ComputeTake2BinomialCoefficient(int setSize)
    {
        if (setSize < 0)
            throw new ArgumentOutOfRangeException(nameof(setSize));

        if (setSize < 2)
            return 0;

        var n = (ulong) setSize;
        return (n * (n - 1UL)) >> 1;
    }

    /// <summary>
    /// Computes the binomial coefficient C(setSize, subsetSize), using the cached
    /// Pascal triangle when setSize &lt;= 64.
    /// </summary>
    /// <param name="setSize">The set size.</param>
    /// <param name="subsetSize">The subset size.</param>
    /// <returns>C(setSize, subsetSize); 0 when subsetSize &gt; setSize.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ulong GetBinomialCoefficient(this uint setSize, uint subsetSize)
    {
        if (setSize < subsetSize) return 0UL;

        return setSize > MaxSetSize 
            ? ComputeBinomialCoefficient((int) setSize, (int) subsetSize) 
            : PascalTriangle[(int) setSize, (int) subsetSize];
    }

    /// <summary>
    /// Computes the binomial coefficient C(setSize, subsetSize), using the cached
    /// Pascal triangle when setSize &lt;= 64.
    /// </summary>
    /// <param name="setSize">The set size; must be non-negative.</param>
    /// <param name="subsetSize">The subset size; must be non-negative.</param>
    /// <returns>C(setSize, subsetSize); 0 when subsetSize &gt; setSize.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when setSize or subsetSize is negative.
    /// </exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ulong GetBinomialCoefficient(this int setSize, int subsetSize)
    {
        if (setSize < 0 || subsetSize < 0)
            throw new ArgumentOutOfRangeException();

        if (setSize < subsetSize) return 0UL;

        return setSize > MaxSetSize 
            ? ComputeBinomialCoefficient(setSize, subsetSize) 
            : PascalTriangle[setSize, subsetSize];
    }

    /// <summary>
    /// Returns the largest binomial coefficient in row setSize of Pascal's triangle
    /// (the middle entry).
    /// </summary>
    /// <param name="setSize">The set size; must be non-negative.</param>
    /// <returns>The maximal coefficient of the row.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when setSize is negative.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ulong GetMaxBinomialCoefficient(this int setSize)
    {
        if (setSize < 0)
            throw new ArgumentOutOfRangeException();

        var subsetSize = setSize.IsEven()
            ? setSize / 2
            : (setSize - 1) / 2;

        return setSize > MaxSetSize 
            ? ComputeBinomialCoefficient(setSize, subsetSize) 
            : PascalTriangle[setSize, subsetSize];
    }
        
    /// <summary>
    /// Returns the full row of binomial coefficients C(setSize, k) for k = 0..setSize,
    /// exploiting the symmetry of Pascal's triangle.
    /// </summary>
    /// <param name="setSize">The set size; must be non-negative.</param>
    /// <returns>An array of length setSize + 1 with the row coefficients.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when setSize is negative.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IReadOnlyList<ulong> GetBinomialCoefficients(this int setSize)
    {
        if (setSize < 0)
            throw new ArgumentOutOfRangeException();

        var halfRow = 
            setSize <= MaxSetSize
                ? PascalTriangle.GetRow(setSize)
                : (setSize / 2 + 1).GetRange().Select(subsetSize => ComputeBinomialCoefficient(setSize, subsetSize)).ToImmutableArray();
            
        var fullRow = new ulong[setSize + 1];

        for (var k = 0; k < halfRow.Count; k++)
        {
            var c = halfRow[k];

            fullRow[k] = c;
            fullRow[setSize - k] = c;
        }

        return fullRow;
    }
}