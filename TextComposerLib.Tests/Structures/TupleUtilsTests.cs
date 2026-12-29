using TextComposerLib.Structures.Tuples;

namespace TextComposerLib.Tests.Structures;

/// <summary>
/// Tests for TupleUtils: pair chains/sequences, item access, conversion,
/// folding, and Min/Max helpers.
/// </summary>
public class TupleUtilsTests
{
    [Fact]
    public void GetPairsChain_Regression()
    {
        // {0,1,2,3} must chain into (0,1), (1,2), (2,3)
        var pairs = new[] { 0, 1, 2, 3 }.GetPairsChain();

        Assert.Equal(
            new[] { new Pair<int>(0, 1), new Pair<int>(1, 2), new Pair<int>(2, 3) },
            pairs
        );
    }

    [Fact]
    public void GetPairsChain_ShortInputs()
    {
        Assert.Empty(Array.Empty<int>().GetPairsChain());
        Assert.Empty(new[] { 0 }.GetPairsChain());
        Assert.Equal(
            new[] { new Pair<int>(0, 1) },
            new[] { 0, 1 }.GetPairsChain()
        );
    }

    [Fact]
    public void GetPairsSequence_Regression()
    {
        // {0,1,2,3} must pair into (0,1), (2,3)
        var pairs = new[] { 0, 1, 2, 3 }.GetPairsSequence();

        Assert.Equal(
            new[] { new Pair<int>(0, 1), new Pair<int>(2, 3) },
            pairs
        );
    }

    [Fact]
    public void GetPairsSequence_OddInputPairsLastItemWithDefault()
    {
        var pairs = new[] { 0, 1, 2 }.GetPairsSequence();

        Assert.Equal(
            new[] { new Pair<int>(0, 1), new Pair<int>(2, 0) },
            pairs
        );
    }

    [Fact]
    public void GetItem_And_GetItems_And_GetItemArray()
    {
        var quad = new Quad<int>(10, 20, 30, 40);

        Assert.Equal(20, quad.GetItem(1));
        Assert.Equal(new[] { 10, 20, 30, 40 }, quad.GetItems());
        Assert.Equal(new[] { 10, 20, 30, 40 }, quad.GetItemArray());
        Assert.Throws<IndexOutOfRangeException>(() => quad.GetItem(4));
    }

    [Fact]
    public void ToText_FormatsItems()
    {
        Assert.Equal("(1, 2)", new Pair<int>(1, 2).ToText());
        Assert.Equal("(1, 2, 3)", new Triplet<int>(1, 2, 3).ToText());
        Assert.Equal("(1, 2, 3, 4)", new Quad<int>(1, 2, 3, 4).ToText());
    }

    [Fact]
    public void ToPair_And_ToTuple_Conversions()
    {
        IPair<int> pair = new Pair<int>(1, 2);

        Assert.Equal(new Tuple<int, int>(1, 2), pair.ToTuple());
        Assert.Same(pair, pair.ToPair());
        Assert.Equal(new Pair<int>(1, 2), new Tuple<int, int>(1, 2).ToPair());
    }

    [Fact]
    public void Min_And_Max()
    {
        Assert.Equal(2, new Pair<int>(5, 2).Min());
        Assert.Equal(5, new Pair<int>(5, 2).Max());

        Assert.Equal(1, new Triplet<int>(3, 1, 2).Min());
        Assert.Equal(3, new Triplet<int>(3, 1, 2).Max());

        Assert.Equal(2, new Quad<int>(4, 9, 2, 7).Min());
        Assert.Equal(9, new Quad<int>(4, 9, 2, 7).Max());
    }

    [Fact]
    public void ReverseItems_And_SwapItems()
    {
        Assert.Equal(new Pair<int>(2, 1), new Pair<int>(1, 2).SwapItems());
        Assert.Equal(new Triplet<int>(3, 2, 1), new Triplet<int>(1, 2, 3).ReverseItems());
        Assert.Equal(new Quad<int>(4, 3, 2, 1), new Quad<int>(1, 2, 3, 4).ReverseItems());
    }

    [Fact]
    public void Fold_And_Scan_And_Reduce()
    {
        var pair = new Pair<int>(2, 3);

        Assert.Equal(5, pair.ReduceItems((a, b) => a + b));
        Assert.Equal(7, pair.LeftFoldItems(2, (acc, x) => acc + x));
        Assert.Equal(8, pair.RightFoldItems(3, (x, acc) => x + acc));
        Assert.Equal(new[] { 1, 3, 6 }, new Pair<int>(2, 3).LeftScanItems(1, (acc, x) => acc + x));
    }

    [Fact]
    public void Mod_IsAlwaysNonNegativeForPositiveDivisor()
    {
        Assert.Equal(2, 5.Mod(3));
        Assert.Equal(1, (-5).Mod(3));
        Assert.Equal(0, 6.Mod(3));
        Assert.Equal(1, 5L.Mod(2L));
        Assert.Equal(1, (-5L).Mod(2L));
    }

    [Fact]
    public void GetItemPair_FromList()
    {
        var list = new[] { 10, 20, 30, 40 };

        Assert.Equal(new Pair<int>(20, 30), list.GetItemPair(1));
        Assert.Equal(new Triplet<int>(10, 20, 30), list.GetItemTriplet(0));
        Assert.Equal(new Quad<int>(10, 20, 30, 40), list.GetItemQuad(0));
    }
}
