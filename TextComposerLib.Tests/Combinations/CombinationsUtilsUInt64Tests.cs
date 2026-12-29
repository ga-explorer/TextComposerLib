using TextComposerLib.Structures.Combinations;

namespace TextComposerLib.Tests.Combinations;

public class CombinationsUtilsUInt64Tests
{
    [Fact]
    public void IndexToCombinadic_YieldsExpectedDigits()
    {
        // The combinadic of 5 with 3 digits is {0, 2, 4} (yielded largest first).
        Assert.Equal(new[] { 4, 2, 0 }, 5UL.IndexToCombinadic(3));
    }

    [Fact]
    public void IndexToCombinadicPattern_RoundTripsThroughIndex()
    {
        var cases = new[]
        {
            (0UL, 0),
            (0UL, 1),
            (1UL, 1),
            (0UL, 3),
            (5UL, 3),
            (10UL, 2),
            (119UL, 3),  // C(10, 3) - 1
            (200UL, 5),
            (0UL, 64)    // full pattern
        };

        foreach (var (index, digitsCount) in cases)
        {
            var pattern = index.IndexToCombinadicPattern(digitsCount);

            if (index == 0UL && digitsCount == 0)
                Assert.Equal(0UL, pattern);

            if (index == 0UL && digitsCount == 64)
                Assert.Equal(ulong.MaxValue, pattern);

            Assert.Equal(index, pattern.CombinadicPatternToIndex());
        }
    }

    [Fact]
    public void CombinadicPatternToIndex_OutOnesCount()
    {
        var pattern = 5UL.IndexToCombinadicPattern(3); // bits 0, 2, 4

        Assert.Equal(21UL, pattern);

        pattern.CombinadicPatternToIndex(out var onesCount, out var index);

        Assert.Equal(3, onesCount);
        Assert.Equal(5UL, index);
    }

    [Fact]
    public void ComputeBinomialCoefficient_KnownValues()
    {
        Assert.Equal(252UL, 10.ComputeBinomialCoefficient(5));
        Assert.Equal(2333606220UL, 34.ComputeBinomialCoefficient(17));
        Assert.Equal(155117520UL, 30.ComputeBinomialCoefficient(15));
        Assert.Equal(1UL, 5.ComputeBinomialCoefficient(0));
        Assert.Equal(1UL, 5.ComputeBinomialCoefficient(5));
        Assert.Equal(0UL, 5.ComputeBinomialCoefficient(7));
        Assert.Equal(2080UL, 65.ComputeBinomialCoefficient(2)); // beyond cached triangle

        Assert.Throws<ArgumentOutOfRangeException>(() => (-1).ComputeBinomialCoefficient(2));
        Assert.Throws<ArgumentOutOfRangeException>(() => 5.ComputeBinomialCoefficient(-1));
    }

    [Fact]
    public void ComputeBinomialCoefficient_MatchesPascalTriangle()
    {
        var triangle = new PascalTriangleUInt64(40);

        for (var n = 0; n <= 40; n++)
        for (var k = 0; k <= n; k++)
            Assert.Equal(triangle[n, k], n.ComputeBinomialCoefficient(k));
    }

    [Fact]
    public void GetBinomialCoefficient_UsesCachedTriangle()
    {
        Assert.Equal(252UL, 10.GetBinomialCoefficient(5));
        Assert.Equal(252UL, 10u.GetBinomialCoefficient(5u));
        Assert.Equal(0UL, 5.GetBinomialCoefficient(7));
        Assert.Equal(2080UL, 65.GetBinomialCoefficient(2));

        Assert.Throws<ArgumentOutOfRangeException>(() => (-5).GetBinomialCoefficient(1));
    }

    [Fact]
    public void GetMaxBinomialCoefficient_ReturnsMiddleEntry()
    {
        Assert.Equal(252UL, 10.GetMaxBinomialCoefficient());
        Assert.Equal(20UL, 6.GetMaxBinomialCoefficient()); // C(6, 3)
    }

    [Fact]
    public void GetBinomialCoefficients_ReturnsFullSymmetricRow()
    {
        var row = 10.GetBinomialCoefficients();

        Assert.Equal(11, row.Count);
        Assert.Equal(1UL, row[0]);
        Assert.Equal(252UL, row[5]);
        Assert.Equal(1UL, row[10]);
        Assert.Equal(row[3], row[7]);

        var smallRow = 65.GetBinomialCoefficients(); // beyond cached triangle
        Assert.Equal(66, smallRow.Count);
        Assert.Equal(2080UL, smallRow[2]);
    }
}
