using TextComposerLib.Structures.IndexSets;

namespace TextComposerLib.Tests.IndexSets;

public class IndexSetSmallIndexSetInteropTests
{
    [Fact]
    public void NarrowingConversion_RoundTrips_PreservingContents()
    {
        var sets = new[]
        {
            IndexSet.EmptySet,
            IndexSet.Create(0),
            IndexSet.Create(3),
            IndexSet.Create(1, 4),
            IndexSet.Create(1, 4, 7),
            IndexSet.Create(0, 2, 4, 6),
            IndexSet.Create(0, 1, 2, 3, 4),
            IndexSet.Create(10, 20, 30, 40, 50, 60),
            IndexSet.Create(0, 1, 2, 3, 4, 5, 6),
            // Boundary cases for the per-index packing fields:
            // 2 indices accept any int index; 3 indices accept indices < 2^21.
            IndexSet.Create(0, int.MaxValue),
            IndexSet.Create(0, 1, (1 << 21) - 1)
        };

        foreach (var set in sets)
        {
            var smallSet = (SmallIndexSet)set;
            var roundTripped = (IndexSet)smallSet;

            Assert.Equal(set, roundTripped);
            Assert.Equal(set.GetIndices().ToArray(), roundTripped.GetIndices().ToArray());
        }
    }

    [Fact]
    public void WideningConversion_ProducesEquivalentIndexSet()
    {
        var smallSets = new[]
        {
            SmallIndexSet.EmptySet,
            SmallIndexSet.Create(5),
            SmallIndexSet.Create(2, 7),
            SmallIndexSet.Create(1, 3, 5, 7),
            SmallIndexSet.Create(0, 1, 2, 3, 4, 5, 6)
        };

        foreach (var smallSet in smallSets)
        {
            var set = (IndexSet)smallSet;

            Assert.Equal(smallSet.Count, set.Count);
            Assert.Equal(smallSet.GetIndices().ToArray(), set.GetIndices().ToArray());
        }
    }

    [Fact]
    public void NarrowingConversion_EmptySet_RoundTrips()
    {
        var empty = (SmallIndexSet)IndexSet.EmptySet;

        Assert.True(empty.IsEmptySet);
        Assert.Equal(IndexSet.EmptySet, (IndexSet)empty);
    }

    [Fact]
    public void NarrowingConversion_MoreThanSevenIndices_Throws()
    {
        var set = IndexSet.Create(0, 1, 2, 3, 4, 5, 6, 7);

        Assert.Throws<InvalidOperationException>(() => (SmallIndexSet)set);
    }

    [Fact]
    public void NarrowingConversion_IndexBeyondPackingLimit_Throws()
    {
        // 3 indices are packed into 21-bit fields: index 2^21 does not fit.
        var set3 = IndexSet.Create(0, 1, 1 << 21);
        Assert.Throws<InvalidOperationException>(() => (SmallIndexSet)set3);

        // 7 indices are packed into 9-bit fields: index 512 does not fit.
        var set7 = IndexSet.Create(0, 1, 2, 3, 4, 5, 512);
        Assert.Throws<InvalidOperationException>(() => (SmallIndexSet)set7);
    }

    [Fact]
    public void NarrowingConversion_LargeIndicesForSmallCounts_Work()
    {
        // One- and two-index sets accept any non-negative int index.
        var single = (SmallIndexSet)IndexSet.Create(int.MaxValue);
        Assert.Equal(int.MaxValue, single.LastIndex);

        var pair = (SmallIndexSet)IndexSet.Create(1_000_000_000, 2_000_000_000);
        Assert.Equal(new[] { 1_000_000_000, 2_000_000_000 }, pair.GetIndices().ToArray());
    }
}
