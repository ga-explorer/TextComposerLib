using TextComposerLib.Structures.BitManipulation;

namespace TextComposerLib.Tests.BitManipulation;

public class IndexBitSetTests
{
    [Fact]
    public void ExtractRange_WhenSourceShorterThanCount_KeepsAllAvailableBits()
    {
        //Regression: the last block was masked to (count % 64) bits unconditionally,
        //silently dropping valid indices when the remaining source was shorter than count
        var set = IndexBitSet.FromMaskOfSize(128); // indices 0..127

        var extracted = set.ExtractRange(64, 100);

        //ExtractRange re-bases the extracted bits to start at index 0:
        //the 64 available bits (original indices 64..127) become 0..63
        Assert.Equal(64, extracted.Count);
        Assert.Equal(Enumerable.Range(0, 64).ToArray(), extracted.GetIndicesAsArray());
    }

    [Fact]
    public void ExtractRange_WhenSourceLongerThanCount_TruncatesToCount()
    {
        var set = IndexBitSet.FromMaskOfSize(128); // indices 0..127

        var extracted = set.ExtractRange(0, 100);

        Assert.Equal(100, extracted.Count);
        Assert.Equal(Enumerable.Range(0, 100).ToArray(), extracted.GetIndicesAsArray());
    }

    [Fact]
    public void ExtractRange_SingleWord_TruncatesToCount()
    {
        var set = IndexBitSet.FromUInt64Pattern(0b1011UL);

        //Keep positions [1, 2] re-indexed from zero: only position 1 is set
        var extracted = set.ExtractRange(1, 2);

        Assert.Equal(new[] { 0 }, extracted.GetIndicesAsArray());

        //Keep positions [0, 2]: positions 0 and 1 are set, re-indexed to 0 and 1
        Assert.Equal(new[] { 0, 1 }, set.ExtractRange(0, 3).GetIndicesAsArray());
    }

    [Fact]
    public void SetAlgebra_UnionIntersectExcept_WorksCorrectly()
    {
        var a = IndexBitSet.FromIndices(new[] { 1, 3, 5 });
        var b = IndexBitSet.FromIndices(new[] { 3, 5, 7 });

        Assert.Equal(new[] { 1, 3, 5, 7 }, a.Union(b).GetIndicesAsArray());
        Assert.Equal(new[] { 3, 5 }, a.Intersect(b).GetIndicesAsArray());
        Assert.Equal(new[] { 1 }, a.Except(b).GetIndicesAsArray());
        Assert.Equal(new[] { 7 }, b.Except(a).GetIndicesAsArray());
        Assert.True(a.SetEquals(IndexBitSet.FromIndices(new[] { 5, 1, 3 })));
    }

    [Fact]
    public void SetAlgebra_ContainsAndSubsetQueries_WorkCorrectly()
    {
        var a = IndexBitSet.FromIndices(new[] { 1, 3, 5 });
        var b = IndexBitSet.FromIndices(new[] { 1, 3 });
        var c = IndexBitSet.FromIndices(new[] { 1, 7 });

        Assert.True(a.Contains(b));
        Assert.True(b.IsSubsetOf(a));
        Assert.True(b.IsProperSubsetOf(a));
        Assert.False(a.IsProperSupersetOf(a));
        Assert.True(a.Overlaps(c));
        Assert.True(a.ContainsAny(c));
        Assert.False(a.Contains(c));
        Assert.True(a.IsDisjoint(IndexBitSet.FromIndices(new[] { 2, 4 })));
    }

    [Fact]
    public void IsBitSet_And_InsertRemove_WorkCorrectly()
    {
        var set = IndexBitSet.Zero;

        Assert.False(set.IsBitSet(3));

        set = set.TryInsert(3);
        Assert.True(set.IsBitSet(3));

        set = set.TryRemove(3);
        Assert.False(set.IsBitSet(3));
        Assert.True(set.IsEmpty);
    }

    [Fact]
    public void EnumerateSubsets_FiveElementSet_Yields32Subsets()
    {
        var set = IndexBitSet.FromIndices(new[] { 1, 3, 5, 7, 9 });

        var subsets = set.EnumerateSubsets().ToArray();

        Assert.Equal(32, subsets.Length);
        Assert.Equal(32, subsets.Distinct().Count());
        //Descending integer order: the full set comes first, the empty set last
        Assert.Equal(set, subsets[0]);
        Assert.Equal(IndexBitSet.Zero, subsets[^1]);
    }

    [Fact]
    public void EnumerateSubsets_EmptySet_YieldsSingleEmptySubset()
    {
        var subsets = IndexBitSet.Zero.EnumerateSubsets().ToArray();

        Assert.Single(subsets);
        Assert.Equal(IndexBitSet.Zero, subsets[0]);
    }

    [Fact]
    public void EnumerateSubsets_ThirtyTwoElementMultiBlockSet_ProducesManySubsets()
    {
        //Regression: (1 << indices.Length) overflowed to a single subset for >= 32
        //elements; use indices 64..95 so the multi-block path is exercised
        var set = IndexBitSet.FromMaskOfSize(64, 32);

        Assert.Equal(32, set.Count);
        Assert.False(set.IsUInt64);

        var subsets = set.EnumerateSubsets().Take(1000).ToArray();

        Assert.Equal(1000, subsets.Length);
        Assert.Equal(1000, subsets.Distinct().Count());
        //Descending integer order: the full set comes first
        Assert.Equal(set, subsets[0]);
    }

    [Fact]
    public void IndexerAndEnumeration_ReturnSortedIndices()
    {
        var set = IndexBitSet.FromIndices(new[] { 9, 1, 5, 3 });

        Assert.Equal(4, set.Count);
        Assert.Equal(1, set[0]);
        Assert.Equal(5, set[2]);
        Assert.Equal(9, set[3]);
        Assert.Equal(new[] { 1, 3, 5, 9 }, set.ToArray());
    }

    [Fact]
    public void TryCopyBlocksTo_ExposesUnderlyingBlocks_ForSingleAndMultiBlockSets()
    {
        // Blocks is a private field; TryCopyBlocksTo is the public read access path.

        // Single-word set copies its bit pattern as one block.
        var singleWord = IndexBitSet.FromUInt64Pattern(0b1011UL);
        var destination1 = new ulong[1];
        Assert.True(singleWord.TryCopyBlocksTo(destination1));
        Assert.Equal(0b1011UL, destination1[0]);

        // Multi-block set copies all of its blocks.
        var multiBlock = IndexBitSet.FromPosition(100);
        var destination2 = new ulong[2];
        Assert.True(multiBlock.TryCopyBlocksTo(destination2));
        Assert.Equal(0UL, destination2[0]);
        Assert.Equal(1UL << 36, destination2[1]);

        // A too-small destination fails without writing partial state.
        Assert.False(multiBlock.TryCopyBlocksTo(new ulong[1]));

        // The empty set always succeeds and copies nothing.
        Assert.True(IndexBitSet.Zero.TryCopyBlocksTo([]));
    }

    [Fact]
    public void ToUInt64Array_ReturnsNormalizedBlockCopy()
    {
        Assert.Equal(Array.Empty<ulong>(), IndexBitSet.Zero.ToUInt64Array());
        Assert.Equal(new[] { 0b1011UL }, IndexBitSet.FromUInt64Pattern(0b1011UL).ToUInt64Array());

        var multiBlock = IndexBitSet.FromPosition(100);
        Assert.Equal(2, multiBlock.ToUInt64Array().Length);
    }
}
