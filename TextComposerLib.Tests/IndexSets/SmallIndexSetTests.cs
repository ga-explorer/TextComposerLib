using TextComposerLib.Structures.IndexSets;

namespace TextComposerLib.Tests.IndexSets;

public class SmallIndexSetTests
{
    [Fact]
    public void Create_UnsortedIndices_Throws()
    {
        // Fixed-arity overload (existing behavior)
        Assert.Throws<InvalidOperationException>(() => SmallIndexSet.Create(5, 3));

        // params array overload (regression: previously corrupted the set)
        Assert.Throws<InvalidOperationException>(() => SmallIndexSet.Create(new[] { 5, 3 }));
        Assert.Throws<InvalidOperationException>(() => SmallIndexSet.Create(new[] { 1, 3, 2 }));

        // Span overload (regression)
        Assert.Throws<InvalidOperationException>(() => SmallIndexSet.Create(new[] { 5, 3 }.AsSpan()));

        // ReadOnlySpan overload (regression)
        Assert.Throws<InvalidOperationException>(() => SmallIndexSet.Create(new ReadOnlySpan<int>(new[] { 5, 3 })));

        // Equal (non-strict) entries are rejected as well
        Assert.Throws<InvalidOperationException>(() => SmallIndexSet.Create(new[] { 2, 2 }));
    }

    [Fact]
    public void Create_NegativeIndex_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => SmallIndexSet.Create(-1));
        Assert.Throws<InvalidOperationException>(() => SmallIndexSet.Create(new[] { -1, 3 }));
        Assert.Throws<InvalidOperationException>(() => SmallIndexSet.Create(new[] { -1, 3 }.AsSpan()));
        Assert.Throws<InvalidOperationException>(() => SmallIndexSet.Create(new ReadOnlySpan<int>(new[] { -1, 3 })));
    }

    [Fact]
    public void Create_SortedIndices_Works()
    {
        var set = SmallIndexSet.Create(3, 5);

        Assert.Equal(2, set.Count);
        Assert.Equal(3, set.FirstIndex);
        Assert.Equal(5, set.LastIndex);

        var arraySet = SmallIndexSet.Create(new[] { 1, 3, 5 });
        Assert.Equal(SmallIndexSet.Create(1, 3, 5), arraySet);
        Assert.Equal(new[] { 1, 3, 5 }, arraySet.GetIndices());

        var emptySet = SmallIndexSet.Create(Array.Empty<int>());
        Assert.True(emptySet.IsEmptySet);
    }

    [Fact]
    public void SetContains_EmptySet_IsContainedInEverySet()
    {
        // Regression: SmallIndexSetUtils.Contains used to return false for the empty set.
        var set = SmallIndexSet.Create(1, 2);

        Assert.True(set.SetContains(SmallIndexSet.EmptySet));
        Assert.True(set.SetIsSupersetOf(SmallIndexSet.EmptySet));
        Assert.True(SmallIndexSet.EmptySet.SetContains(SmallIndexSet.EmptySet));
        Assert.False(SmallIndexSet.EmptySet.SetContains(set));
    }

    [Fact]
    public void EmptySet_Members_ReturnSafeDefaults()
    {
        var empty = SmallIndexSet.EmptySet;

        Assert.True(empty.IsEmptySet);
        Assert.Equal(0, empty.Count);
        Assert.Equal(0, empty.FirstIndex);
        Assert.Equal(0, empty.LastIndex);
        Assert.Equal(0, empty.IndexRange.Item1);
        Assert.Equal(0, empty.IndexRange.Item2);
        Assert.Equal(0, empty.ToInt32());
        Assert.Equal(0u, empty.ToUInt32());
        Assert.Equal(0L, empty.ToInt64());
        Assert.Equal(0UL, empty.ToUInt64());
        Assert.False(empty.IsDenseSet);
        Assert.True(empty.IsSparseSet);

        Assert.Equal(0, empty.FirstIndexPair.Item1);
        Assert.Equal(0, empty.FirstIndexPair.Item2);
        Assert.Equal(0, empty.FirstIndexTriplet.Item3);
        Assert.Equal(0, empty.FirstIndexQuad.Item4);
        Assert.Equal(0, empty.FirstIndexQuint.Item5);
        Assert.Equal(0, empty.FirstIndexHexad.Item6);

        var (found, pattern) = empty.TryGetUInt64();
        Assert.True(found);
        Assert.Equal(0UL, pattern);
    }

    [Fact]
    public void ParameterlessConstructor_YieldsEmptySet()
    {
        // Regression: the parameterless ctor used to trip a Debug.Assert on a
        // static empty-set counter.
        var set = new SmallIndexSet();

        Assert.True(set.IsEmptySet);
        Assert.Equal(SmallIndexSet.EmptySet, set);
    }

    [Fact]
    public void FirstIndexTuple_Members_FillMissingPositions()
    {
        var set = SmallIndexSet.Create(7, 9);

        Assert.Equal(7, set.FirstIndexPair.Item1);
        Assert.Equal(9, set.FirstIndexPair.Item2);
        Assert.Equal(7, set.FirstIndexTriplet.Item1);
        Assert.Equal(9, set.FirstIndexTriplet.Item2);
        Assert.Equal(0, set.FirstIndexTriplet.Item3);
        Assert.Equal(0, set.FirstIndexQuad.Item4);
        Assert.Equal(0, set.FirstIndexQuint.Item5);
        Assert.Equal(0, set.FirstIndexHexad.Item6);
    }

    [Fact]
    public void ShiftIndices_ValidatesRange()
    {
        // Regression: negative offsets used to silently create negative indices.
        Assert.Throws<InvalidOperationException>(() => SmallIndexSet.Create(1, 2).ShiftIndices(-2));
        Assert.Throws<InvalidOperationException>(() => SmallIndexSet.Create(1, 2) >> 2);

        // A shift that would overflow int also throws.
        Assert.Throws<InvalidOperationException>(() => SmallIndexSet.Create(1).ShiftIndices(int.MaxValue));

        // Valid shifts work.
        Assert.Equal(SmallIndexSet.Create(0, 1), SmallIndexSet.Create(1, 2).ShiftIndices(-1));
        Assert.Equal(SmallIndexSet.Create(6, 8), SmallIndexSet.Create(1, 3).ShiftIndices(5));

        // The empty set is returned unchanged.
        Assert.Equal(SmallIndexSet.EmptySet, SmallIndexSet.EmptySet.ShiftIndices(-100));
    }

    [Fact]
    public void GetSubsets_Counts()
    {
        var set = SmallIndexSet.CreateDense(3);

        Assert.Equal(8, set.GetSubsets().Count());
        Assert.Equal(1, set.GetSubsets(0).Count());
        Assert.Equal(3, set.GetSubsets(1).Count());
        Assert.Equal(3, set.GetSubsets(2).Count());
        Assert.Equal(1, set.GetSubsets(3).Count());
        Assert.Equal(0, set.GetSubsets(4).Count());
        Assert.Equal(3, set.GetUnitSubsets().Count());
        Assert.Equal(6, set.GetSubsetsOfSizeInRange(1, 2).Count());
    }

    [Fact]
    public void CountSwaps_SpotChecks()
    {
        Assert.Equal(3, SmallIndexSet.Create(1, 2, 3).SetCountSwapsWithSelf());
        Assert.Equal(0, SmallIndexSet.EmptySet.SetCountSwapsWithSelf());

        // Merging {1, 3} with {2}: one adjacent swap.
        Assert.Equal(1, SmallIndexSet.Create(1, 3).SetCountSwaps(2));
        Assert.Equal(1, SmallIndexSet.Create(1, 3).SetCountSwaps(SmallIndexSet.Create(2)));

        // {1, 2} with {3}: already ordered, no swaps.
        Assert.Equal(0, SmallIndexSet.Create(1, 2).SetCountSwaps(SmallIndexSet.Create(3)));
    }

    [Fact]
    public void SetMergeCountSwaps_CombinesResults()
    {
        var (swapCount, mergedSet) = SmallIndexSet.Create(1, 3).SetMergeCountSwaps(SmallIndexSet.Create(2));

        Assert.Equal(1, swapCount);
        Assert.Equal(SmallIndexSet.Create(1, 2, 3), mergedSet);

        var (_, mergedSet2, commonSet) =
            SmallIndexSet.Create(1, 3, 5).SetMergeCountSwapsTrackCommon(SmallIndexSet.Create(3, 4));

        Assert.Equal(SmallIndexSet.Create(1, 4, 5), mergedSet2);
        Assert.Equal(SmallIndexSet.Create(3), commonSet);
    }

    [Fact]
    public void SetOperations_MatchIndexSet_Results()
    {
        var sa = SmallIndexSet.Create(1, 3, 5);
        var sb = SmallIndexSet.Create(3, 4);

        var ia = IndexSet.Create(sa.ToArray());
        var ib = IndexSet.Create(sb.ToArray());

        Assert.Equal(ia.SetUnion(ib).GetIndices(), sa.SetUnion(sb).GetIndices());
        Assert.Equal(ia.SetIntersect(ib).GetIndices(), sa.SetIntersect(sb).GetIndices());
        Assert.Equal(ia.SetDifference(ib).GetIndices(), sa.SetDifference(sb).GetIndices());
        Assert.Equal(ia.SetMerge(ib).GetIndices(), sa.SetMerge(sb).GetIndices());

        Assert.Equal(ia.SetContains(ib), sa.SetContains(sb));
        Assert.Equal(ia.SetIsSubsetOf(ib), sa.SetIsSubsetOf(sb));
        Assert.Equal(ia.SetIsSupersetOf(ib), sa.SetIsSupersetOf(sb));
        Assert.Equal(ia.SetOverlaps(ib), sa.SetOverlaps(sb));

        Assert.Equal(ia.SetCountSwaps(ib), sa.SetCountSwaps(sb));
    }

    [Fact]
    public void Combinadic_EncodeDecode_RoundTrips()
    {
        var cases = new[] { (0, 1), (1, 3), (5, 3), (9, 3), (119, 3) };

        foreach (var (index, digits) in cases)
        {
            var set = SmallIndexSet.EncodeUInt64AsCombinadic(index, digits);

            Assert.Equal(digits, set.Count);
            Assert.Equal((ulong)index, set.DecodeCombinadicToUInt64());
        }
    }

    [Fact]
    public void GetHashCode_EqualSets_ProduceEqualHashCodes()
    {
        // Sets created through different paths must agree.
        var set1 = SmallIndexSet.Create(1, 3);
        var set2 = SmallIndexSet.Create(new[] { 1, 3 });
        var set3 = SmallIndexSet.CreateFromUInt64Pattern(0b1010);
        var set4 = (SmallIndexSet)IndexSet.Create(1, 3);

        Assert.Equal(set1, set2);
        Assert.Equal(set1.GetHashCode(), set2.GetHashCode());
        Assert.Equal(set1.GetHashCode(), set3.GetHashCode());
        Assert.Equal(set1.GetHashCode(), set4.GetHashCode());
    }

    [Fact]
    public void GetHashCode_DistinctPairs_ProduceMostlyDistinctHashes()
    {
        // Regression: the old XOR-based hash made {0, 3} and {1, 2} collide (both hash to 3).
        Assert.Equal(
            SmallIndexSet.Create(0, 3).GetHashCode(),
            SmallIndexSet.Create(0, 3).GetHashCode());

        var hashes = new HashSet<int>();

        for (var i = 0; i < 10; i++)
            for (var j = i + 1; j < 10; j++)
                hashes.Add(SmallIndexSet.Create(i, j).GetHashCode());

        // 45 distinct 2-element subsets of {0..9} should yield at least 40 distinct hashes.
        Assert.True(hashes.Count >= 40, $"Only {hashes.Count} distinct hash codes for 45 distinct sets.");
    }
}
