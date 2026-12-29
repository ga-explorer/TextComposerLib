using TextComposerLib.Structures.BitManipulation;

namespace TextComposerLib.Tests.BitManipulation;

public class Int32BitUtilsTests
{
    [Fact]
    public void CountOnes_ReturnsCorrectValues()
    {
        Assert.Equal(0, Int32BitUtils.CountOnes(0));
        Assert.Equal(1, Int32BitUtils.CountOnes(1));
        Assert.Equal(3, Int32BitUtils.CountOnes(0b1011));
        Assert.Equal(31, Int32BitUtils.CountOnes(0x7FFFFFFF));
    }

    [Fact]
    public void CountOnes_NegativeOne_HasExactly32Bits()
    {
        //Regression: the old (ulong) cast sign-extended and returned 64
        Assert.Equal(32, Int32BitUtils.CountOnes(-1));
    }

    [Fact]
    public void FirstOneBitPosition_ReturnsCorrectValues()
    {
        Assert.Equal(-1, Int32BitUtils.FirstOneBitPosition(0));
        Assert.Equal(0, Int32BitUtils.FirstOneBitPosition(1));
        Assert.Equal(30, Int32BitUtils.FirstOneBitPosition(0x40000000));
        Assert.Equal(1, Int32BitUtils.FirstOneBitPosition(0b1010));
    }

    [Fact]
    public void LastOneBitPosition_ReturnsCorrectValues()
    {
        Assert.Equal(-1, Int32BitUtils.LastOneBitPosition(0));
        Assert.Equal(0, Int32BitUtils.LastOneBitPosition(1));
        Assert.Equal(30, Int32BitUtils.LastOneBitPosition(0x40000000));
        Assert.Equal(3, Int32BitUtils.LastOneBitPosition(0b1011));
        Assert.Equal(31, Int32BitUtils.LastOneBitPosition(-1));
    }

    [Fact]
    public void CreateMask_EdgesAreCorrect()
    {
        Assert.Equal(0, Int32BitUtils.CreateMask(0));
        Assert.Equal(1, Int32BitUtils.CreateMask(1));
        Assert.Equal(0x7FFFFFFF, Int32BitUtils.CreateMask(31));
        //Regression: full width previously returned 0
        Assert.Equal(-1, Int32BitUtils.CreateMask(32));
    }

    [Fact]
    public void CreateMask_TwoPositions_EdgesAreCorrect()
    {
        Assert.Equal(0, Int32BitUtils.CreateMask(0, 0));
        Assert.Equal(0xF0, Int32BitUtils.CreateMask(4, 8));
        Assert.Equal(0x7FFFFFFF, Int32BitUtils.CreateMask(0, 31));
        //Regression: full width previously returned 0
        Assert.Equal(-1, Int32BitUtils.CreateMask(0, 32));
    }

    [Fact]
    public void PatternToPositions_And_PositionsToPattern_RoundTrip()
    {
        const int pattern = 0b101101;

        var positions = Int32BitUtils.PatternToPositions(pattern).ToArray();

        Assert.Equal(new[] { 0, 2, 3, 5 }, positions);
        Assert.Equal(pattern, Int32BitUtils.PositionsToPattern(positions));
    }

    [Fact]
    public void NextPermutation_Zero_ReturnsZero()
    {
        //Regression: the old code divided by zero for the empty pattern
        Assert.Equal(0, Int32BitUtils.NextPermutation(0));
    }

    [Fact]
    public void NextPermutation_AdvancesCorrectly()
    {
        Assert.Equal(0b01011, Int32BitUtils.NextPermutation(0b00111));
        Assert.Equal(0b01101, Int32BitUtils.NextPermutation(0b01011));
        Assert.Equal(0b01110, Int32BitUtils.NextPermutation(0b01101));
        Assert.Equal(0b10011, Int32BitUtils.NextPermutation(0b01110));
    }

    [Fact]
    public void OnesPermutations_WithZeroOnes_YieldsSingleEmptyPattern()
    {
        //Regression: the old code crashed with a divide-by-zero on the second iteration
        var patterns = Int32BitUtils.OnesPermutations(6, 0).ToArray();

        Assert.Single(patterns);
        Assert.Equal(0, patterns[0]);
    }

    [Fact]
    public void ZerosPermutations_WithZeroZeros_YieldsSingleFullMask()
    {
        //Regression: the old code crashed with a divide-by-zero on the second iteration
        var patterns = Int32BitUtils.ZerosPermutations(6, 0).ToArray();

        Assert.Single(patterns);
        Assert.Equal(0b111111, patterns[0]);
    }

    [Fact]
    public void OnesPermutations_YieldsAllCombinations()
    {
        var patterns = Int32BitUtils.OnesPermutations(6, 3).ToArray();

        Assert.Equal(20, patterns.Length);
        Assert.Equal(20, patterns.Distinct().Count());
        Assert.All(patterns, p => Assert.Equal(3, Int32BitUtils.CountOnes(p)));
    }

    [Fact]
    public void PickUsingPattern_DoesNotDropLastUsablePosition()
    {
        var items = Enumerable.Range(0, 31).ToArray();

        var picked = items.PickUsingPattern(1 << 30).ToArray();

        Assert.Equal(new[] { 30 }, picked);
    }

    [Fact]
    public void CreateBitMask_FullWidthAndZero_AreCorrect()
    {
        Assert.Equal(0, Int32BitUtils.CreateBitMask(0));
        Assert.Equal(1, Int32BitUtils.CreateBitMask(1));
        Assert.Equal(0x7FFFFFFF, Int32BitUtils.CreateBitMask(31));
        Assert.Equal(-1, Int32BitUtils.CreateBitMask(32));
        Assert.Equal(-1, Int32BitUtils.CreateBitMask(64));
    }

    [Fact]
    public void CreateMask_MatchesCreateBitMask()
    {
        foreach (var bitsCount in Enumerable.Range(0, 40))
            Assert.Equal(Int32BitUtils.CreateBitMask(bitsCount), Int32BitUtils.CreateMask(bitsCount));
    }

    [Fact]
    public void GetSetBitPositions_MatchesPatternToPositions()
    {
        var patterns = new[] { 0, 1, 0b1011, 0x7FFFFFFF, -1, 1 << 30 };

        foreach (var pattern in patterns)
            Assert.Equal(
                Int32BitUtils.PatternToPositions(pattern).ToArray(),
                Int32BitUtils.GetSetBitPositions(pattern).ToArray()
            );
    }

    [Fact]
    public void PickItemsUsingPattern_MatchesPickUsingPattern()
    {
        var items = new[] { "a", "b", "c", "d" };

        Assert.Equal(
            items.PickUsingPattern(0b1001).ToArray(),
            items.PickItemsUsingPattern(0b1001).ToArray()
        );
        Assert.Equal(new[] { "a", "d" }, items.PickItemsUsingPattern(0b1001).ToArray());
    }
}
