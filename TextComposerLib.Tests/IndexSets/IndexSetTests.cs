using TextComposerLib.Structures.IndexSets;
using TextComposerLib.Structures.Tuples;

namespace TextComposerLib.Tests.IndexSets;

public class IndexSetTests
{
    [Fact]
    public void CreateFromUInt64Pattern_RoundTrips()
    {
        ulong[] patterns = [0UL, 1UL, 5UL, (1UL << 63) | 3UL, ulong.MaxValue];

        foreach (var pattern in patterns)
        {
            var expected = pattern;
            var set = IndexSet.CreateFromUInt64Pattern(pattern);

            if (expected == 0UL)
            {
                Assert.True(set.IsEmptySet);
                Assert.Equal(0UL, set.ToUInt64());
            }
            else
            {
                Assert.Equal(expected, set.ToUInt64());
            }
        }
    }

    [Fact]
    public void Create_FromIndices_SortsAndDeDuplicates()
    {
        var set = IndexSet.Create(5, 1, 3, 1, 5);

        Assert.Equal(new[] { 1, 3, 5 }, set.GetIndices());
        Assert.Equal(3, set.Count);
    }

    [Fact]
    public void SetAlgebra_ProducesExpectedResults()
    {
        var a = IndexSet.Create(1, 3, 5);
        var b = IndexSet.Create(3, 4);

        Assert.Equal(IndexSet.Create(1, 3, 4, 5), a.SetUnion(b));
        Assert.Equal(IndexSet.Create(3), a.SetIntersect(b));
        Assert.Equal(IndexSet.Create(1, 5), a.SetDifference(b));
        Assert.Equal(IndexSet.Create(1, 4, 5), a.SetMerge(b));

        // Operator forms
        Assert.Equal(IndexSet.Create(1, 3, 4, 5), a | b);
        Assert.Equal(IndexSet.Create(3), a & b);
        Assert.Equal(IndexSet.Create(1, 5), a - b);
        Assert.Equal(IndexSet.Create(1, 4, 5), a ^ b);
    }

    [Fact]
    public void SetContains_SingleIndex()
    {
        var set = IndexSet.Create(1, 2);

        Assert.True(set.SetContains(1));
        Assert.True(set.SetContains(2));
        Assert.False(set.SetContains(0));
        Assert.False(set.SetContains(5));
    }

    [Fact]
    public void SetContains_EmptySet_IsContainedInEverySet()
    {
        var set = IndexSet.Create(1, 2);

        Assert.True(set.SetContains(IndexSet.EmptySet));
        Assert.True(set.SetIsSupersetOf(IndexSet.EmptySet));
        Assert.False(IndexSet.EmptySet.SetContains(set));
        Assert.True(IndexSet.EmptySet.SetContains(IndexSet.EmptySet));
    }

    [Fact]
    public void GetSubsets_FiveElementSet_Has32Subsets()
    {
        var set = IndexSet.CreateDense(5);

        Assert.Equal(32, set.GetSubsets().Count());
        Assert.Equal(32, set.GetSubsets().Distinct().Count());
    }

    [Fact]
    public void GetSubsets_ThirtyTwoIndexBlockSet_EnumeratesAllSubsets()
    {
        // Regression: the block-array path used an int counter (1 << 32 == 1),
        // yielding only a single subset for sets with >= 32 indices.
        var set = IndexSet.CreateDense(64, 32);

        Assert.False(set.IsUInt64Set);
        Assert.Equal(32, set.Count);

        var subsets = set.GetSubsets();

        Assert.Equal(1000, subsets.Take(1000).Count());
        Assert.Equal(set, set.GetSubsets().First());
    }

    [Fact]
    public void Combinadic_EncodeDecode_RoundTrips()
    {
        var cases = new[]
        {
            (0, 1),
            (0, 3),
            (1, 3),
            (5, 3),
            (9, 3),
            (119, 3), // C(10, 3) - 1
            (200, 5)
        };

        foreach (var (index, digits) in cases)
        {
            var set = IndexSet.EncodeUInt64AsCombinadic(index, digits);

            Assert.Equal(digits, set.Count);
            Assert.Equal((ulong)index, set.DecodeCombinadicToUInt64());
        }
    }

    [Fact]
    public void ShiftIndices_ShiftsAllIndices()
    {
        var set = IndexSet.Create(1, 3);

        Assert.Equal(IndexSet.Create(3, 5), set.ShiftIndices(2));
        Assert.Equal(IndexSet.Create(2, 4), set << 1);
        Assert.Equal(IndexSet.Create(0, 2), set >> 1);
        Assert.Equal(set, set.ShiftIndices(0));
    }

    [Fact]
    public void ShiftIndices_NegativeResult_Throws()
    {
        var set = IndexSet.Create(1, 3);

        Assert.Throws<InvalidOperationException>(() => set.ShiftIndices(-2));
        Assert.Throws<InvalidOperationException>(() => set >> 2);
    }

    [Fact]
    public void SwapCounts_And_EGpSign_SpotChecks()
    {
        // e_{12} * e_{23} = e_{13}: zero swaps, positive sign.
        var a = IndexSet.Pair(1, 2);
        var b = IndexSet.Pair(2, 3);

        Assert.Equal(0, a.SetCountSwaps(b));
        Assert.Equal(IntegerSign.Positive, a.EGpSign(b));

        var (sign, blade) = a.EGp(b);
        Assert.Equal(IntegerSign.Positive, sign);
        Assert.Equal(IndexSet.Pair(1, 3), blade);

        // e_2 * e_1 = -e_1 e_2: one swap, negative sign.
        var c = IndexSet.Unit(2);
        var d = IndexSet.Unit(1);

        Assert.Equal(1, c.SetCountSwaps(d));
        Assert.Equal(IntegerSign.Negative, c.EGpSign(d));

        // Swaps with self: k*(k-1)/2
        Assert.Equal(3, IndexSet.CreateDense(3).SetCountSwapsWithSelf());
        Assert.Equal(0, IndexSet.EmptySet.SetCountSwapsWithSelf());
    }

    [Fact]
    public void EmptySet_Members_ReturnSafeDefaults()
    {
        var empty = IndexSet.EmptySet;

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
        Assert.Equal(0UL, empty.DecodeCombinadicToUInt64());
    }
}
