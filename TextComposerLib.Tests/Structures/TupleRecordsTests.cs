using TextComposerLib.Structures.Tuples;

namespace TextComposerLib.Tests.Structures;

/// <summary>
/// Construction, equality, sorting, and item mapping tests for the
/// Pair/Triplet/Quad/Quint/Hexad tuple records.
/// </summary>
public class TupleRecordsTests
{
    [Fact]
    public void Pair_ConstructionAndEquality()
    {
        var p1 = new Pair<int>(1, 2);
        var p2 = new Pair<int>(1, 2);
        var p3 = new Pair<int>(2, 1);

        Assert.Equal(1, p1.Item1);
        Assert.Equal(2, p1.Item2);
        Assert.Equal(p1, p2);
        Assert.NotEqual(p1, p3);
        Assert.Equal(p1.GetHashCode(), p2.GetHashCode());
    }

    [Fact]
    public void Pair_ImplicitConversionFromValueTuple()
    {
        Pair<int> pair = (10, 20);

        Assert.Equal(new Pair<int>(10, 20), pair);
    }

    [Fact]
    public void Pair_Deconstruct()
    {
        var (a, b) = new Pair<string>("x", "y");

        Assert.Equal("x", a);
        Assert.Equal("y", b);
    }

    [Fact]
    public void Triplet_ConstructionEqualityAndDeconstruct()
    {
        var t = new Triplet<int>(1, 2, 3);

        var (a, b, c) = t;

        Assert.Equal(1, a);
        Assert.Equal(2, b);
        Assert.Equal(3, c);
        Assert.Equal(new Triplet<int>(1, 2, 3), t);
        Assert.NotEqual(new Triplet<int>(3, 2, 1), t);
    }

    [Fact]
    public void Quad_ConstructionEqualityAndDeconstruct()
    {
        var q = new Quad<int>(1, 2, 3, 4);

        var (a, b, c, d) = q;

        Assert.Equal(1, a);
        Assert.Equal(2, b);
        Assert.Equal(3, c);
        Assert.Equal(4, d);
        Assert.Equal(new Quad<int>(1, 2, 3, 4), q);
    }

    [Fact]
    public void Quint_ConstructionEqualityAndDeconstruct()
    {
        var q = new Quint<int>(1, 2, 3, 4, 5);

        var (a, b, c, d, e) = q;

        Assert.Equal(5, e);
        Assert.Equal(new Quint<int>(1, 2, 3, 4, 5), q);
        Assert.NotEqual(new Quint<int>(5, 4, 3, 2, 1), q);
    }

    [Fact]
    public void Hexad_ConstructionEqualityAndDeconstruct()
    {
        var h = new Hexad<int>(1, 2, 3, 4, 5, 6);

        var (a, b, c, d, e, f) = h;

        Assert.Equal(6, f);
        Assert.Equal(new Hexad<int>(1, 2, 3, 4, 5, 6), h);
    }

    [Fact]
    public void SortItems_Pair()
    {
        Assert.Equal(new Pair<int>(1, 2), new Pair<int>(2, 1).SortItems());
    }

    [Fact]
    public void SortItems_Triplet()
    {
        Assert.Equal(
            new Triplet<int>(1, 2, 3),
            new Triplet<int>(3, 1, 2).SortItems()
        );
    }

    [Fact]
    public void SortItems_Quad()
    {
        Assert.Equal(
            new Quad<int>(1, 2, 3, 4),
            new Quad<int>(4, 2, 3, 1).SortItems()
        );
    }

    [Fact]
    public void SortItems_Quint()
    {
        Assert.Equal(
            new Quint<int>(1, 2, 3, 4, 5),
            new Quint<int>(5, 3, 1, 4, 2).SortItems()
        );
    }

    [Fact]
    public void SortItems_Hexad()
    {
        Assert.Equal(
            new Hexad<int>(1, 2, 3, 4, 5, 6),
            new Hexad<int>(6, 5, 4, 3, 2, 1).SortItems()
        );
    }

    [Fact]
    public void SortItems_WithDuplicates()
    {
        Assert.Equal(
            new Triplet<int>(2, 2, 5),
            new Triplet<int>(5, 2, 2).SortItems()
        );
    }

    [Fact]
    public void MapItems_Pair_AppliesMappingToEachItem()
    {
        Assert.Equal(
            new Pair<int>(10, 20),
            new Pair<int>(1, 2).MapItems(x => x * 10)
        );
    }

    [Fact]
    public void MapItems_Pair_IndexedOverloadPassesItemIndexFirst()
    {
        Assert.Equal(
            new Pair<int>(1, 12),
            new Pair<int>(1, 2).MapItems((index, item) => index * 10 + item)
        );
    }

    [Fact]
    public void MapItems_Triplet()
    {
        Assert.Equal(
            new Triplet<int>(2, 3, 4),
            new Triplet<int>(1, 2, 3).MapItems(x => x + 1)
        );
    }

    [Fact]
    public void MapItems_Quad_Regression()
    {
        // The indexed overload must pass the zero-based item index as the first
        // argument and the item as the second argument, for all four items.
        Assert.Equal(
            new Quad<int>(10, 21, 32, 43),
            new Quad<int>(1, 2, 3, 4).MapItems((index, item) => item * 10 + index)
        );

        Assert.Equal(
            new Quad<int>(1, 12, 23, 34),
            new Quad<int>(1, 2, 3, 4).MapItems((index, item) => index * 10 + item)
        );
    }

    [Fact]
    public void MapItems_ChangesItemType()
    {
        Assert.Equal(
            new Pair<string>("1", "2"),
            new Pair<int>(1, 2).MapItems(x => x.ToString())
        );
    }

    [Fact]
    public void IndexPair_Basics()
    {
        var p = new IndexPair(1, 2);

        Assert.Equal(1, p.Item1);
        Assert.Equal(2, p.Item2);
        Assert.False(p.IsSymmetric);
        Assert.True(new IndexPair(3).IsSymmetric);
        Assert.Equal(new IndexPair(2, 1), p.Transpose());
        Assert.Equal(p, new IndexPair(1, 2));
        Assert.True(new IndexPair(1, 5).CompareTo(new IndexPair(2, 0)) < 0);
        Assert.Equal("<1, 2>", p.ToString());
    }

    [Fact]
    public void Int32Pair_And_UInt32Pair_CompareLexicographically()
    {
        Assert.True(new Int32Pair(1, 5).CompareTo(new Int32Pair(2, 0)) < 0);
        Assert.True(new Int32Pair(1, 5).CompareTo(new Int32Pair(1, 6)) < 0);
        Assert.Equal(0, new Int32Pair(1, 5).CompareTo(new Int32Pair(1, 5)));
        Assert.Equal("(1, 5)", new Int32Pair(1, 5).ToString());

        Assert.True(new UInt32Pair(1, 5).CompareTo(new UInt32Pair(2, 0)) < 0);
        Assert.Equal("(1, 5)", new UInt32Pair(1, 5).ToString());
    }
}
