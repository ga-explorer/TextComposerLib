using TextComposerLib.Structures.BitManipulation;

namespace TextComposerLib.Tests.BitManipulation;

public class UInt64BitUtilsTests
{
    [Fact]
    public void GetSetBitPositions_ReturnsAscendingPositions()
    {
        var positions = UInt64BitUtils.GetSetBitPositions(0b1011UL).ToArray();

        Assert.Equal(new[] { 0, 1, 3 }, positions);
    }

    [Fact]
    public void GetSetBitPositionsReversed_ReturnsDescendingPositions()
    {
        //Regression: the old loop condition compared against the wrong bound
        var positions = UInt64BitUtils.GetSetBitPositionsReversed(0b1011UL).ToArray();

        Assert.Equal(new[] { 3, 1, 0 }, positions);
    }

    [Fact]
    public void GetSetBitPositionsReversed_SingleHighestBit_Returns63()
    {
        var positions = UInt64BitUtils.GetSetBitPositionsReversed(1UL << 63).ToArray();

        Assert.Equal(new[] { 63 }, positions);
    }

    [Fact]
    public void NextPermutation_Zero_ReturnsZero()
    {
        //Regression: the old code divided by zero for the empty pattern
        Assert.Equal(0UL, UInt64BitUtils.NextPermutation(0UL));
    }

    [Fact]
    public void NextPermutation_AdvancesCorrectly()
    {
        Assert.Equal(0b01011UL, UInt64BitUtils.NextPermutation(0b00111UL));
        Assert.Equal(0b01101UL, UInt64BitUtils.NextPermutation(0b01011UL));
        Assert.Equal(0b01110UL, UInt64BitUtils.NextPermutation(0b01101UL));
        Assert.Equal(0b10011UL, UInt64BitUtils.NextPermutation(0b01110UL));
    }

    [Fact]
    public void OnesPermutations_WithZeroOnes_YieldsSingleEmptyPattern()
    {
        //Regression: the old code crashed with a divide-by-zero on the second iteration
        var patterns = UInt64BitUtils.OnesPermutations(6, 0).ToArray();

        Assert.Single(patterns);
        Assert.Equal(0UL, patterns[0]);
    }

    [Fact]
    public void ZerosPermutations_WithZeroZeros_YieldsSingleFullMask()
    {
        //Regression: the old code crashed with a divide-by-zero on the second iteration
        var patterns = UInt64BitUtils.ZerosPermutations(6, 0).ToArray();

        Assert.Single(patterns);
        Assert.Equal(0b111111UL, patterns[0]);
    }

    [Fact]
    public void OnesPermutations_YieldsAllC63Combinations()
    {
        var patterns = UInt64BitUtils.OnesPermutations(6, 3).ToArray();

        Assert.Equal(20, patterns.Length);
        Assert.Equal(20, patterns.Distinct().Count());
        Assert.All(patterns, p => Assert.Equal(3, UInt64BitUtils.CountOnes(p)));
    }

    [Fact]
    public void GetSubPatterns_FullMask_ProducesMoreThanTheTrivialPair()
    {
        //Regression: the old (1UL << 64) - 1 count overflowed to 0 so only the
        //zero pattern and the full pattern were produced
        var subPatterns = UInt64BitUtils.GetSubPatterns(ulong.MaxValue);

        Assert.Equal(0UL, subPatterns.First());

        var taken = subPatterns.Take(1000).ToArray();

        Assert.Equal(1000, taken.Length);
        Assert.Equal(1000, taken.Distinct().Count());
    }

    [Fact]
    public void PickItemsUsingPattern_DoesNotDropPosition63()
    {
        var items = Enumerable.Range(0, 64).ToArray();

        var picked = items.PickItemsUsingPattern(1UL << 63).ToArray();

        Assert.Equal(new[] { 63 }, picked);
    }

    [Fact]
    public void CreateBitMask_FullWidthAndZero_AreCorrect()
    {
        Assert.Equal(0UL, UInt64BitUtils.CreateBitMask(0));
        Assert.Equal(1UL, UInt64BitUtils.CreateBitMask(1));
        Assert.Equal((1UL << 63) - 1UL, UInt64BitUtils.CreateBitMask(63));
        Assert.Equal(ulong.MaxValue, UInt64BitUtils.CreateBitMask(64));
        Assert.Equal(ulong.MaxValue, UInt64BitUtils.CreateBitMask(128));
    }

    [Fact]
    public void CreateBitMaskUInt64_MatchesCreateBitMask()
    {
        foreach (var bitsCount in Enumerable.Range(0, 65))
            Assert.Equal(UInt64BitUtils.CreateBitMask(bitsCount), bitsCount.CreateBitMaskUInt64());
    }

    [Fact]
    public void PickUsingPattern_MatchesPickItemsUsingPattern()
    {
        var items = new[] { "a", "b", "c", "d" };

        Assert.Equal(
            items.PickItemsUsingPattern(0b1001UL).ToArray(),
            items.PickUsingPattern(0b1001UL).ToArray()
        );
        Assert.Equal(new[] { "a", "d" }, items.PickUsingPattern(0b1001UL).ToArray());
    }
}
