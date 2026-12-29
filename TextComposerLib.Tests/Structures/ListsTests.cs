using TextComposerLib.Structures.Extensions;
using TextComposerLib.Structures.Lists;

namespace TextComposerLib.Tests.Structures;

/// <summary>
/// Tests for the list structures: KeyValueList, BijectiveList, SparseList,
/// and 2D-array read-only views.
/// </summary>
public class ListsTests
{
    [Fact]
    public void KeyValueList_AddRemoveGet_Regression()
    {
        var list = new KeyValueList<string, int>();

        list.Append("a", 1);
        list.Append("b", 2);
        list.Append("c", 3);

        Assert.Equal(3, list.Count);
        Assert.Equal(2, list.GetValueByKey("b"));
        Assert.Equal(0, list.GetIndexByKey("a"));
        Assert.True(list.ContainsKey("c"));

        Assert.True(list.RemoveByKey("a"));
        Assert.False(list.ContainsKey("a"));

        // The remaining keys must have been re-indexed after the removal:
        // (b, 2) moves to index 0 and (c, 3) to index 1
        Assert.Equal(0, list.GetIndexByKey("b"));
        Assert.Equal(2, list.GetValueByKey("b"));
        Assert.Equal(3, list.GetValueByKey("c"));
        Assert.Equal(2, list.Count);

        // Removing a position one past the end must fail.
        Assert.False(list.RemoveByIndex(list.Count));
        Assert.False(list.RemoveByIndex(-1));
    }

    [Fact]
    public void KeyValueList_IndexerAndEnumeration()
    {
        var list = new KeyValueList<string, int>();

        list.Append("x", 10);
        list.Append("y", 20);

        list[1] = 25;

        Assert.Equal(10, list[0]);
        Assert.Equal(25, list[1]);
        Assert.Equal(new[] { 10, 25 }, list);
        Assert.Equal(new[] { "x", "y" }, list.Keys);
    }

    [Fact]
    public void KeyValueList_TryGetAndRemoveByIndex()
    {
        var list = new KeyValueList<string, int>();
        list.Append("a", 1);
        list.Append("b", 2);

        Assert.True(list.TryGetIndex("b", out var index));
        Assert.Equal(1, index);

        Assert.True(list.TryGetValue("a", out var value));
        Assert.Equal(1, value);

        Assert.False(list.TryGetValue("zz", out var missing));
        Assert.Equal(0, missing);

        Assert.True(list.RemoveByIndex(0));
        Assert.Equal(1, list.Count);
        Assert.Equal("b", list.GetKeyByIndex(0));
        Assert.False(list.RemoveByIndex(1));
    }

    [Fact]
    public void BijectiveList_RoundTrip()
    {
        var values = new[] { "one", "two", "three" };
        var list = new BijectiveList<string, string>(values, v => v);

        Assert.Equal(3, list.Count);
        Assert.Equal("two", list.GetValueByIndex(1));
        Assert.Equal(2, list.GetIndexByValue("three"));
        Assert.Equal("three", list.GetValueByKey("three"));
        Assert.Equal("one", list.GetKeyByIndex(0));
        Assert.True(list.ContainsValue("two"));
        Assert.False(list.ContainsValue("four"));
        Assert.Equal(values, list);
    }

    [Fact]
    public void BijectiveList_TryGetMethods()
    {
        var list = new BijectiveList<string, string>(
            new[] { "one", "two" },
            v => v
        );

        var (foundIndex, index) = list.TryGetIndexByKey("two");
        Assert.True(foundIndex);
        Assert.Equal(1, index);

        var (foundMissing, missingIndex) = list.TryGetIndexByKey("zz");
        Assert.False(foundMissing);
        Assert.Equal(-1, missingIndex);

        var (foundValue, value) = list.TryGetValueByIndex(0);
        Assert.True(foundValue);
        Assert.Equal("one", value);
    }

    [Fact]
    public void BijectiveList_DuplicateKeyThrows()
    {
        Assert.Throws<ArgumentException>(() =>
        {
            var list = new BijectiveList<string, int>(
                new[] { 1, 2, 3 },
                _ => "same-key"
            );
            return list.Count;
        });
    }

    [Fact]
    public void SparseList_FillsGapsWithDefaultValue()
    {
        var list = new SparseList<int>(0);

        list[1] = 5;
        list[3] = 7;

        Assert.Equal(4, list.Count);
        Assert.Equal(2, list.SparseCount);
        Assert.Equal(1, list.FirstIndex);
        Assert.Equal(3, list.LastIndex);
        Assert.Equal(new[] { 0, 5, 0, 7 }, list);
        Assert.Equal(0, list[0]);
        Assert.Equal(7, list[3]);
    }

    [Fact]
    public void SparseList_SettingDefaultValueRemovesEntry()
    {
        var list = new SparseList<int>(0);

        list[1] = 5;
        list[3] = 7;
        list[1] = 0;

        Assert.Equal(1, list.SparseCount);
        Assert.Equal(4, list.Count);
        Assert.Equal(new[] { 0, 0, 0, 7 }, list);
    }

    [Fact]
    public void SparseList_AddAppendsAtCount()
    {
        var list = new SparseList<int>(0);

        list[3] = 7;
        list.Add(9);

        Assert.Equal(5, list.Count);
        Assert.Equal(new[] { 0, 0, 0, 7, 9 }, list);
    }

    [Fact]
    public void SparseList_NegativeIndexThrows()
    {
        var list = new SparseList<int>(0);

        Assert.Throws<IndexOutOfRangeException>(() => list[-1]);
        Assert.Throws<IndexOutOfRangeException>(() => list[-1] = 5);
    }

    [Fact]
    public void SparseList_StringDefaultValue()
    {
        var list = new SparseList<string>("#");

        list[0] = "a";
        list[2] = "c";

        Assert.Equal("#", list[1]);
        Assert.Equal(new[] { "a", "#", "c" }, list);
    }

    [Fact]
    public void Array2DViews_RowAndColumnViews()
    {
        // 2 rows x 3 columns
        var array = new[,] { { 1, 2, 3 }, { 4, 5, 6 } };

        var row1 = array.ViewRow(1);
        Assert.Equal(3, row1.Count);
        Assert.Equal(new[] { 4, 5, 6 }, row1);

        var col0 = array.ViewColumn(0);
        Assert.Equal(2, col0.Count);
        Assert.Equal(new[] { 1, 4 }, col0);

        var col2 = array.ViewColumn(2);
        Assert.Equal(new[] { 3, 6 }, col2);
    }

    [Fact]
    public void Array2DViews_DiagonalAndFullTraversal()
    {
        var array = new[,] { { 1, 2, 3 }, { 4, 5, 6 } };

        Assert.Equal(new[] { 1, 5 }, array.ViewDiagonal());

        Assert.Equal(6, array.ViewFullRowMajor().Count);
        Assert.Equal(new[] { 1, 2, 3, 4, 5, 6 }, array.ViewFullRowMajor());
        Assert.Equal(new[] { 1, 4, 2, 5, 3, 6 }, array.ViewFullColumnMajor());
    }

    [Fact]
    public void Array2DViews_IndexerBounds()
    {
        var array = new[,] { { 1, 2 }, { 3, 4 } };

        var row = array.ViewRow(0);
        Assert.Equal(1, row[0]);
        Assert.Throws<IndexOutOfRangeException>(() => row[2]);
    }

    [Fact]
    public void ItemAsReadOnlyList_And_ItemsPairAsReadOnlyList()
    {
        var single = new ItemAsReadOnlyList<int>(7);
        Assert.Equal(1, single.Count);
        Assert.Equal(7, single[0]);
        Assert.Equal(new[] { 7 }, single);

        var pair = new ItemsPairAsReadOnlyList<int>(1, 2);
        Assert.Equal(2, pair.Count);
        Assert.Equal(new[] { 1, 2 }, pair);
    }
}
