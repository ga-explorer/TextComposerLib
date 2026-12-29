using TextComposerLib.Structures.Combinations;

namespace TextComposerLib.Tests.Combinations;

public class CombinationTests
{
    [Fact]
    public void Constructor_InitializesFirstCombination()
    {
        var combination = new Combination(5, 3);

        Assert.Equal(3, combination.Count);
        Assert.Equal(0L, combination[0]);
        Assert.Equal(1L, combination[1]);
        Assert.Equal(2L, combination[2]);
        Assert.True(combination.IsValid());
    }

    [Fact]
    public void Successor_WalksAllCombinations()
    {
        var combination = new Combination(5, 3);
        var successors = 0;
        var last = combination;

        while (true)
        {
            var next = combination.Successor();
            if (next is null) break;

            last = next;
            successors++;
            combination = next;
        }

        // C(5, 3) - 1 = 9 successors after the first combination.
        Assert.Equal(9, successors);

        // The last combination of 5 items taken 3 is {2, 3, 4}.
        Assert.Equal(2L, last[0]);
        Assert.Equal(3L, last[1]);
        Assert.Equal(4L, last[2]);
    }

    [Fact]
    public void Successor_ZeroSubsetSize_ReturnsNull()
    {
        // Regression: Successor used to index _data[0] and throw for k == 0.
        Assert.Null(new Combination(5, 0).Successor());
        Assert.Null(new Combination(0, 0).Successor());
    }

    [Fact]
    public void Choose_KnownValues()
    {
        Assert.Equal(10L, Combination.Choose(5, 3));
        Assert.Equal(161700L, Combination.Choose(100, 3));
        Assert.Equal(1L, Combination.Choose(7, 7));
        Assert.Equal(0L, Combination.Choose(3, 5));
    }

    [Fact]
    public void Choose_ZeroSubsetSize_ReturnsOne()
    {
        //Regression: Choose(n, 0) used to return n + 1
        Assert.Equal(1L, Combination.Choose(5, 0));
        Assert.Equal(1L, Combination.Choose(100, 0));
        Assert.Equal(1L, Combination.Choose(0, 0));
    }

    [Fact]
    public void UInt64Combination_WalksAllCombinations()
    {
        var combination = new UInt64Combination(5, 3);

        Assert.Equal(3, combination.Count);
        Assert.Equal(5, combination.SetSize);
        Assert.Equal(3, combination.SubsetSize);
        Assert.Equal(0, combination[0]);
        Assert.Equal(1, combination[1]);
        Assert.Equal(2, combination[2]);
        Assert.Equal(10UL, combination.GetBinomialCoefficient(3));

        var successors = 0;
        var last = combination;

        while (true)
        {
            var next = combination.Successor();
            if (next is null) break;

            last = next;
            successors++;
            combination = next;
        }

        Assert.Equal(9, successors);
        Assert.Equal(2, last[0]);
        Assert.Equal(3, last[1]);
        Assert.Equal(4, last[2]);
    }

    [Fact]
    public void UInt64Combination_ZeroSubsetSize_SuccessorReturnsNull()
    {
        // Regression: Successor used to index _dataArray[0] and throw for k == 0.
        Assert.Null(new UInt64Combination(5, 0).Successor());
        Assert.Null(new UInt64Combination(0, 0).Successor());
    }

    [Fact]
    public void UInt64Combination_InvalidArguments_Throw()
    {
        Assert.Throws<InvalidOperationException>(() => new UInt64Combination(65, 3));
        Assert.Throws<InvalidOperationException>(() => new UInt64Combination(5, 6));
        Assert.Throws<InvalidOperationException>(() => new UInt64Combination(-1, 0));
    }
}
