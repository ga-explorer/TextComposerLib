using TextComposerLib.Structures.Extensions;

namespace TextComposerLib.Tests.Structures;

/// <summary>
/// Tests for ListExtensions, CollectionExtensions, StackExtensions,
/// and KeyValuePairExtensions.
/// </summary>
public class ListAndCollectionExtensionsTests
{
    [Fact]
    public void SortWithSwapCount_ReversedListNeedsNChoose2Swaps()
    {
        var list = new List<int> { 5, 4, 3, 2, 1 };

        var swaps = list.SortWithSwapCount();

        Assert.Equal(5 * 4 / 2, swaps);
        Assert.Equal(new List<int> { 1, 2, 3, 4, 5 }, list);
    }

    [Fact]
    public void SortWithSwapCount_AlreadySortedNeedsNoSwaps()
    {
        var list = new List<int> { 1, 2, 3 };

        Assert.Equal(0, list.SortWithSwapCount());
        Assert.Equal(new List<int> { 1, 2, 3 }, list);
    }

    [Fact]
    public void SortWithSwapCount_SingleElementAndEmpty()
    {
        var single = new List<int> { 1 };
        Assert.Equal(0, single.SortWithSwapCount());

        var empty = new List<int>();
        Assert.Equal(0, empty.SortWithSwapCount());
    }

    [Fact]
    public void SortWithSwapCount_MixedInput()
    {
        var list = new List<int> { 2, 1, 3 };

        // One adjacent inversion (2, 1) requires exactly one swap.
        Assert.Equal(1, list.SortWithSwapCount());
        Assert.Equal(new List<int> { 1, 2, 3 }, list);
    }

    [Fact]
    public void AddDistinct_And_AddIfNotNull_And_RemoveBySwap()
    {
        var list = new List<int>();

        list.AddDistinct(1);
        list.AddDistinct(1);
        list.AddDistinct(2);
        Assert.Equal(new List<int> { 1, 2 }, list);

        var strings = new List<string?>();
        strings.AddIfNotNull(null);
        strings.AddIfNotNull("a");
        Assert.Equal(new List<string?> { "a" }, strings);

        var swapList = new List<int> { 1, 2, 3 };
        Assert.True(swapList.RemoveBySwap(1));
        Assert.Equal(2, swapList.Count);
        //RemoveBySwap overwrites the removed slot with the last element
        //(order is intentionally not preserved)
        Assert.DoesNotContain(1, swapList);
        Assert.Contains(2, swapList);
        Assert.Contains(3, swapList);
        Assert.False(swapList.RemoveBySwap(99));
    }

    [Fact]
    public void SubList_And_Sample_And_GetItems()
    {
        var list = new List<int> { 10, 20, 30, 40, 50 };

        Assert.Equal(new[] { 30, 40, 50 }, list.SubList(2));
        Assert.Equal(new[] { 20, 30 }, list.SubList(1, 2));
        Assert.Empty(list.SubList(9));

        Assert.Equal(new[] { 10, 30, 50 }, list.Sample(2));
        Assert.Equal(new[] { 20, 40 }, list.Sample(1, 2));

        Assert.Equal(new[] { 20, 30, 40 }, list.GetItems(1, 3));
        Assert.Equal(new[] { 20, 30 }, list.GetItemsBetween(1, 2));
    }

    [Fact]
    public void SwapItems_And_SetItemPosition()
    {
        var list = new List<int> { 1, 2, 3, 4 };

        list.SwapItems(0, 3);
        Assert.Equal(new List<int> { 4, 2, 3, 1 }, list);

        list.SetItemFirst(3);
        Assert.Equal(new List<int> { 1, 4, 2, 3 }, list);

        list.SetItemLast(0);
        Assert.Equal(new List<int> { 4, 2, 3, 1 }, list);

        list.SetItemIndex(0, 2);
        Assert.Equal(new List<int> { 2, 3, 4, 1 }, list);
    }

    [Fact]
    public void GetFirstItem_GetLastItem_GetAndRemoveItemAt()
    {
        var list = new List<string> { "a", "b", "c" };

        Assert.Equal("a", list.GetFirstItem());
        Assert.Equal("c", list.GetLastItem());

        Assert.Equal("b", list.GetAndRemoveItemAt(1));
        Assert.Equal(new List<string> { "a", "c" }, list);
    }

    [Fact]
    public void Collection_Register_AddsOnlyMissingValues()
    {
        var list = new List<string>();

        list.Register("a");
        list.Register("a");
        list.Register("b");

        Assert.Equal(new List<string> { "a", "b" }, list);
    }

    [Fact]
    public void Collection_GetOrAdd()
    {
        var dict = new Dictionary<string, int>();
        var factoryCalls = 0;

        Assert.Equal(5, dict.GetOrAdd("k", _ =>
        {
            factoryCalls++;
            return 5;
        }));
        Assert.Equal(1, factoryCalls);

        // The stored value is returned without invoking the factory again.
        Assert.Equal(5, dict.GetOrAdd("k", _ =>
        {
            factoryCalls++;
            return 6;
        }));
        Assert.Equal(1, factoryCalls);

        Assert.Equal(7, dict.GetOrAdd("j", 7));
        Assert.Equal(7, dict.GetOrAdd("j", 8));
    }

    [Fact]
    public void Collection_AddOrUpdate_UsesFactoryForExistingKeys()
    {
        var dict = new Dictionary<string, int>();

        Assert.Equal(1, dict.AddOrUpdate("k", 1, (key, old) => old + 10));
        Assert.Equal(11, dict.AddOrUpdate("k", 1, (key, old) => old + 10));
        Assert.Equal(11, dict["k"]);
    }

    [Fact]
    public void Collection_Remove_ReturnsRemovalCount()
    {
        var list = new List<int> { 1, 2, 3, 4 };

        Assert.Equal(2, list.Remove(new[] { 2, 4, 99 }));
        Assert.Equal(new List<int> { 1, 3 }, list);
    }

    [Fact]
    public void Collection_SetOrRemove_And_EnsureDefault()
    {
        var dict = new Dictionary<string, int>();

        dict.SetOrRemove("a", 1);
        Assert.Equal(1, dict["a"]);

        // Setting the default value removes the entry.
        dict.SetOrRemove("a", 0);
        Assert.False(dict.ContainsKey("a"));

        dict.EnsureDefault("b", 5);
        Assert.Equal(5, dict["b"]);

        // EnsureDefault does not overwrite an existing value.
        dict.EnsureDefault("b", 9);
        Assert.Equal(5, dict["b"]);
    }

    [Fact]
    public void Collection_IsSorted()
    {
        Assert.True(new List<int> { 1, 2, 2, 3 }.IsSortedAscending());
        Assert.False(new List<int> { 1, 3, 2 }.IsSortedAscending());
        Assert.True(new List<int> { 3, 2, 1 }.IsSortedDescending());
        Assert.False(new List<int> { 3, 1, 2 }.IsSortedDescending());
        Assert.True(new List<int>().IsSortedAscending());
    }

    [Fact]
    public void Stack_PushRange()
    {
        var stack = new Stack<int>();

        stack.Push(new[] { 1, 2, 3 });

        Assert.Equal(3, stack.Count);
        Assert.Equal(3, stack.Pop());
        Assert.Equal(2, stack.Pop());
        Assert.Equal(1, stack.Pop());
    }

    [Fact]
    public void KeyValuePair_Conversions()
    {
        var pair = new KeyValuePair<int, string>(1, "one");

        Assert.Equal(new Tuple<int, string>(1, "one"), pair.ToTuple());
        Assert.Equal(pair, new Tuple<int, string>(1, "one").ToKeyValuePair());

        var pairs = new[] { pair, new KeyValuePair<int, string>(2, "two") };
        var dict = TextComposerLib.Structures.Extensions.KeyValuePairExtensions.ToDictionary(pairs);

        Assert.Equal(2, dict.Count);
        Assert.Equal("two", dict[2]);
    }
}
