using System.Numerics;
using TextComposerLib.Structures.BitManipulation;

namespace TextComposerLib.Tests.BitManipulation;

public class UInt128BitUtilsTests
{
    [Fact]
    public void NextPermutation_Zero_ReturnsZero()
    {
        //Regression: the old code divided by zero for the empty pattern
        Assert.Equal(UInt128.Zero, UInt128BitUtils.NextPermutation(UInt128.Zero));
    }

    [Fact]
    public void NextPermutation_PatternAbove64Bits_AdvancesCorrectly()
    {
        //Regression: the old code truncated the negation to 64 bits
        var pattern = (UInt128.One << 63) | (UInt128.One << 100);
        var expected = (UInt128.One << 64) | (UInt128.One << 100);

        Assert.Equal(expected, UInt128BitUtils.NextPermutation(pattern));
    }

    [Fact]
    public void OnesPermutations_WithTwoOnesAcrossBit63_YieldsAll2415Combinations()
    {
        //Regression: the 64-bit truncation in NextPermutation corrupted the sequence
        //for patterns with bits at or above position 63
        var patterns =
            UInt128BitUtils.OnesPermutations(70, 2)
                .Take(5000)
                .ToArray();

        Assert.Equal(2415, patterns.Length);
        Assert.Equal(2415, patterns.Distinct().Count());
        Assert.All(patterns, p => Assert.Equal(2, UInt128BitUtils.CountOnes(p)));
        Assert.Equal(69, UInt128BitUtils.LastOneBitPosition(patterns[^1]));
    }

    [Fact]
    public void OnesPermutations_WithZeroOnes_YieldsSingleEmptyPattern()
    {
        //Regression: the old code crashed with a divide-by-zero on the second iteration
        var patterns = UInt128BitUtils.OnesPermutations(6, 0).ToArray();

        Assert.Single(patterns);
        Assert.Equal(UInt128.Zero, patterns[0]);
    }

    [Fact]
    public void ZerosPermutations_WithZeroZeros_YieldsSingleFullMask()
    {
        //Regression: the old code crashed with a divide-by-zero on the second iteration
        var patterns = UInt128BitUtils.ZerosPermutations(6, 0).ToArray();

        Assert.Single(patterns);
        Assert.Equal((UInt128.One << 6) - UInt128.One, patterns[0]);
    }

    [Fact]
    public void GetSetBitPositionsReversed_ReturnsDescendingPositions()
    {
        //Regression: the old loop condition compared against the wrong bound
        var pattern = UInt128BitUtils.PositionsToPattern(new[] { 0, 1, 3, 100 });

        var positions = UInt128BitUtils.GetSetBitPositionsReversed(pattern).ToArray();

        Assert.Equal(new[] { 100, 3, 1, 0 }, positions);
    }

    [Fact]
    public void CreateBitMask_FullWidthAndZero_AreCorrect()
    {
        Assert.Equal(UInt128.Zero, UInt128BitUtils.CreateBitMask(0));
        Assert.Equal(UInt128.One, UInt128BitUtils.CreateBitMask(1));
        Assert.Equal(UInt128.MaxValue, UInt128BitUtils.CreateBitMask(128));
        Assert.Equal(UInt128.MaxValue, UInt128BitUtils.CreateBitMask(256));
    }

    [Fact]
    public void CreateBitMaskUInt128_MatchesCreateBitMask()
    {
        foreach (var bitsCount in new[] { 0, 1, 63, 64, 65, 127, 128 })
            Assert.Equal(UInt128BitUtils.CreateBitMask(bitsCount), bitsCount.CreateBitMaskUInt128());
    }

    [Fact]
    public void PickUsingPattern_MatchesPickItemsUsingPattern()
    {
        var items = new[] { "a", "b", "c", "d" };

        Assert.Equal(
            items.PickItemsUsingPattern((UInt128)0b1001).ToArray(),
            items.PickUsingPattern((UInt128)0b1001).ToArray()
        );
        Assert.Equal(new[] { "a", "d" }, items.PickUsingPattern((UInt128)0b1001).ToArray());
    }
}
