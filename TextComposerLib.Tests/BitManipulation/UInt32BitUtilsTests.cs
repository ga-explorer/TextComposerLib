using TextComposerLib.Structures.BitManipulation;

namespace TextComposerLib.Tests.BitManipulation;

public class UInt32BitUtilsTests
{
    [Theory]
    [InlineData(1U, 0)]
    [InlineData(2U, 1)]
    [InlineData(3U, 2)]
    [InlineData(4U, 2)]
    [InlineData(5U, 3)]
    [InlineData(8U, 3)]
    [InlineData(9U, 4)]
    [InlineData(0x10000U, 16)]
    [InlineData(0xFFFFFFFFU, 32)]
    public void Log2Ceiling_ReturnsCorrectValues(uint value, int expected)
    {
        //Regression: the old port started the accumulator at 32 instead of 16
        Assert.Equal(expected, UInt32BitUtils.Log2Ceiling(value));
    }

    [Fact]
    public void ReverseBits_ReturnsCorrectValues()
    {
        Assert.Equal(0x80000000U, UInt32BitUtils.ReverseBits(1U));
        Assert.Equal(1U, UInt32BitUtils.ReverseBits(0x80000000U));
        Assert.Equal(0xFFFFFFFFU, UInt32BitUtils.ReverseBits(0xFFFFFFFFU));
        Assert.Equal(0U, UInt32BitUtils.ReverseBits(0U));
    }

    [Fact]
    public void ReverseBits_IsAnInvolution()
    {
        uint[] samples = [1U, 0b1011U, 0x12345678U, 0x7FFFFFFFU, 0xF0F0F0F0U];

        foreach (var value in samples)
            Assert.Equal(value, UInt32BitUtils.ReverseBits(UInt32BitUtils.ReverseBits(value)));
    }

    [Fact]
    public void GrayCode_RoundTrip()
    {
        uint[] samples = [0U, 1U, 2U, 3U, 5U, 255U, 1023U, 0x80000000U, 0xFFFFFFFFU];

        foreach (var value in samples)
            Assert.Equal(value, UInt32BitUtils.GrayCodeToBinary(UInt32BitUtils.BinaryToGrayCode(value)));
    }

    [Fact]
    public void CreateMask_FullWidth_ReturnsAllOnes()
    {
        //Regression: (1U << 32) - 1 previously evaluated to 0
        Assert.Equal(0xFFFFFFFFU, UInt32BitUtils.CreateMask(32));
    }

    [Fact]
    public void CreateMask_TwoPositions_FullWidth_ReturnsAllOnes()
    {
        Assert.Equal(0xFFFFFFFFU, UInt32BitUtils.CreateMask(0, 32));
    }

    [Fact]
    public void CreateMask_EdgesAreCorrect()
    {
        Assert.Equal(0U, UInt32BitUtils.CreateMask(0));
        Assert.Equal(1U, UInt32BitUtils.CreateMask(1));
        Assert.Equal(0x7FFFFFFFU, UInt32BitUtils.CreateMask(31));
        Assert.Equal(0xF0U, UInt32BitUtils.CreateMask(4, 8));
    }

    [Fact]
    public void NextPermutation_Zero_ReturnsZero()
    {
        //Regression: the old code divided by zero for the empty pattern
        Assert.Equal(0U, UInt32BitUtils.NextPermutation(0U));
    }

    [Fact]
    public void OnesPermutations_WithZeroOnes_YieldsSingleEmptyPattern()
    {
        //Regression: the old code crashed with a divide-by-zero on the second iteration
        var patterns = UInt32BitUtils.OnesPermutations(6, 0).ToArray();

        Assert.Single(patterns);
        Assert.Equal(0U, patterns[0]);
    }

    [Fact]
    public void ZerosPermutations_WithZeroZeros_YieldsSingleFullMask()
    {
        //Regression: the old code crashed with a divide-by-zero on the second iteration
        var patterns = UInt32BitUtils.ZerosPermutations(6, 0).ToArray();

        Assert.Single(patterns);
        Assert.Equal(0b111111U, patterns[0]);
    }

    [Fact]
    public void OnesPermutations_YieldsAllCombinations()
    {
        var patterns = UInt32BitUtils.OnesPermutations(6, 3).ToArray();

        Assert.Equal(20, patterns.Length);
        Assert.Equal(20, patterns.Distinct().Count());
        Assert.All(patterns, p => Assert.Equal(3, UInt32BitUtils.CountOnes(p)));
    }

    [Fact]
    public void GetSubPatterns_FullMask_ProducesMoreThanTheTrivialPair()
    {
        //Regression: the old (1U << 32) - 1 count overflowed to 0 so only the
        //zero pattern and the full pattern were produced
        var subPatterns = UInt32BitUtils.GetSubPatterns(0xFFFFFFFFU);

        Assert.Equal(0U, subPatterns.First());

        var taken = subPatterns.Take(1000).ToArray();

        Assert.Equal(1000, taken.Length);
        Assert.Equal(1000, taken.Distinct().Count());
    }

    [Fact]
    public void PickItemsUsingPattern_DoesNotDropLastUsablePosition()
    {
        var items = Enumerable.Range(0, 32).ToArray();

        var picked = items.PickItemsUsingPattern(1U << 31).ToArray();

        Assert.Equal(new[] { 31 }, picked);
    }

    [Fact]
    public void CreateBitMask_FullWidthAndZero_AreCorrect()
    {
        Assert.Equal(0U, UInt32BitUtils.CreateBitMask(0));
        Assert.Equal(1U, UInt32BitUtils.CreateBitMask(1));
        Assert.Equal(0x7FFFFFFFU, UInt32BitUtils.CreateBitMask(31));
        Assert.Equal(0xFFFFFFFFU, UInt32BitUtils.CreateBitMask(32));
        Assert.Equal(0xFFFFFFFFU, UInt32BitUtils.CreateBitMask(64));
    }

    [Fact]
    public void CreateMask_MatchesCreateBitMask()
    {
        foreach (var bitsCount in Enumerable.Range(0, 40))
            Assert.Equal(UInt32BitUtils.CreateBitMask(bitsCount), UInt32BitUtils.CreateMask(bitsCount));
    }

    [Fact]
    public void GetSetBitPositions_MatchesPatternToPositions()
    {
        var patterns = new uint[] { 0U, 1U, 0b1011U, 0x7FFFFFFFU, 0xFFFFFFFFU, 1U << 31 };

        foreach (var pattern in patterns)
            Assert.Equal(
                UInt32BitUtils.PatternToPositions(pattern).ToArray(),
                UInt32BitUtils.GetSetBitPositions(pattern).ToArray()
            );
    }

    [Fact]
    public void PickUsingPattern_MatchesPickItemsUsingPattern()
    {
        var items = new[] { "a", "b", "c", "d" };

        Assert.Equal(
            items.PickItemsUsingPattern(0b1001U).ToArray(),
            items.PickUsingPattern(0b1001U).ToArray()
        );
        Assert.Equal(new[] { "a", "d" }, items.PickUsingPattern(0b1001U).ToArray());
    }
}
