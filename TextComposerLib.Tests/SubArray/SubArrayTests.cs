using TextComposerLib.Structures.SubArray;

namespace TextComposerLib.Tests.SubArray;

public class SubArrayTests
{
    [Fact]
    public void GetSubArray_ForwardView_ReturnsAllItemsInOrder()
    {
        var baseArray = new[] { 1, 2, 3, 4, 5 };

        var subArray = baseArray.GetSubArray();

        Assert.Equal(5, subArray.Count);
        Assert.Equal(4, subArray.LastIndex);
        Assert.Equal(new[] { 1, 2, 3, 4, 5 }, subArray.ToArray());
    }

    [Fact]
    public void GetSubArray_ReversedView_ReturnsAllItemsReversed()
    {
        var baseArray = new[] { 1, 2, 3, 4, 5 };

        var subArray = baseArray.GetSubArray(true);

        Assert.True(subArray.IsReversed);
        Assert.Equal(new[] { 5, 4, 3, 2, 1 }, subArray.ToArray());
    }

    [Fact]
    public void GetSubArray_WithLimits_ReturnsSelectedRange()
    {
        var baseArray = new[] { 1, 2, 3, 4, 5 };

        Assert.Equal(new[] { 2, 3, 4 }, baseArray.GetSubArray(1, 3).ToArray());

        //Implicit reversal: first index larger than last index
        Assert.Equal(new[] { 4, 3, 2 }, baseArray.GetSubArray(3, 1).ToArray());

        //Explicit order flag
        Assert.Equal(new[] { 4, 3, 2 }, baseArray.GetSubArray(true, 1, 3).ToArray());
        Assert.Equal(new[] { 2, 3, 4 }, baseArray.GetSubArray(false, 3, 1).ToArray());

        //Single item
        Assert.Equal(new[] { 3 }, baseArray.GetSubArray(false, 2).ToArray());
    }

    [Fact]
    public void Indexer_ReadsAndWritesThroughToBaseArray()
    {
        var baseArray = new[] { 1, 2, 3, 4, 5 };
        var subArray = baseArray.GetSubArray(1, 3);

        Assert.Equal(2, subArray[0]);
        Assert.Equal(4, subArray[2]);

        subArray[1] = 30;
        Assert.Equal(30, baseArray[2]);

        var reversed = baseArray.GetSubArray(3, 1);
        Assert.Equal(4, reversed[0]);
        Assert.Equal(2, reversed[2]);

        reversed[0] = 40;
        Assert.Equal(40, baseArray[3]);

        Assert.Throws<ArgumentOutOfRangeException>(() => subArray[3]);
        Assert.Throws<ArgumentOutOfRangeException>(() => subArray[-1]);
    }

    [Fact]
    public void ResetBaseLimits_RebindsToTheGivenBaseArray()
    {
        //Regression: the method validated against the passed array but never
        //rebound the (previously get-only) BaseArray field
        var baseArray1 = new[] { 1, 2, 3, 4 };
        var baseArray2 = new[] { 10, 20, 30, 40 };

        var subArray = baseArray1.GetSubArray(false, 1, 2);

        Assert.Same(baseArray1, subArray.BaseArray);

        subArray.ResetBaseLimits(baseArray2, false, 0, 3);

        Assert.Same(baseArray2, subArray.BaseArray);
        Assert.Equal(new[] { 10, 20, 30, 40 }, subArray.ToArray());
    }

    [Fact]
    public void ResetBaseLimits_WithNullBaseArray_Throws()
    {
        var baseArray = new[] { 1, 2, 3, 4 };
        var subArray = baseArray.GetSubArray();

        Assert.Throws<ArgumentNullException>(
            () => subArray.ResetBaseLimits(null!, false, 0, 1)
        );
    }

    [Fact]
    public void ResetBaseLimits_WithIndicesOnly_KeepsCurrentBaseArray()
    {
        var baseArray = new[] { 1, 2, 3, 4 };
        var subArray = baseArray.GetSubArray();

        subArray.ResetBaseLimits(1, 2);

        Assert.Same(baseArray, subArray.BaseArray);
        Assert.Equal(new[] { 2, 3 }, subArray.ToArray());
    }

    [Fact]
    public void GetSubArray_OnEmptyArray_ReturnsEmptySubArray()
    {
        //Regression: the old code passed (0, -1) to the validating constructor,
        //which threw for a zero-length base array
        var emptyArray = Array.Empty<int>();

        var subArray = emptyArray.GetSubArray();

        Assert.Equal(0, subArray.Count);
        Assert.Empty(subArray.ToArray());

        var reversedSubArray = emptyArray.GetSubArray(true);

        Assert.Equal(0, reversedSubArray.Count);
        Assert.Empty(reversedSubArray.ToArray());
    }

    [Fact]
    public void SubIndexToBaseIndex_MapsBothOrders()
    {
        var baseArray = new[] { 1, 2, 3, 4, 5 };

        var forward = baseArray.GetSubArray(1, 3);
        Assert.Equal(1, forward.SubIndexToBaseIndex(0));
        Assert.Equal(3, forward.SubIndexToBaseIndex(2));
        Assert.Equal(0, forward.BaseIndexToSubIndex(1));

        var reversed = baseArray.GetSubArray(3, 1);
        Assert.Equal(3, reversed.SubIndexToBaseIndex(0));
        Assert.Equal(1, reversed.SubIndexToBaseIndex(2));
        Assert.Equal(0, reversed.BaseIndexToSubIndex(3));
    }
}
