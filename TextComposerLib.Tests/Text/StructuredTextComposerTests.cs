using TextComposerLib.Text.Structured;

namespace TextComposerLib.Tests.Text.Structured;

/// <summary>
/// Validation tests for the structured text composers: list, stack, queue,
/// sequence, priority queue, and dictionary composers.
/// </summary>
public class StructuredTextComposerTests
{
    [Fact]
    public void ListTextComposer_BasicSeparator()
    {
        var composer = new ListTextComposer(", ").AddRange("a", "b", "c");

        Assert.Equal("a, b, c", composer.Generate());
    }

    [Fact]
    public void ListTextComposer_EmptyList_ProducesEmptyText()
    {
        var composer = new ListTextComposer(", ");

        Assert.Equal(string.Empty, composer.Generate());
    }

    [Fact]
    public void ListTextComposer_ItemAndFinalPrefixSuffix()
    {
        var composer = new ListTextComposer(", ")
        {
            ActiveItemPrefix = "[",
            ActiveItemSuffix = "]",
            FinalPrefix = "(",
            FinalSuffix = ")"
        };

        composer.AddRange("a", "b", "c");

        Assert.Equal("([a], [b], [c])", composer.Generate());
    }

    [Fact]
    public void ListTextComposer_NestedItemPrefixSuffix()
    {
        var composer = new ListTextComposer(", ")
        {
            ActiveItemPrefix = "[",
            ActiveItemSuffix = "]"
        };

        //An item added directly keeps its own prefix/suffix instead of the active ones
        composer.Add("a");
        composer.Add(new StructuredTextItem("<", "b", ">"));

        Assert.Equal("[a], <b>", composer.Generate());
    }

    [Fact]
    public void ListTextComposer_ReverseItems()
    {
        var composer = new ListTextComposer(", ") { ReverseItems = true };

        composer.AddRange("a", "b", "c");

        Assert.Equal("c, b, a", composer.Generate());
    }

    [Fact]
    public void StackTextComposer_LIFOOrder()
    {
        var composer = new StackTextComposer(", ");

        composer.Push("a").Push("b").Push("c");

        Assert.Equal("c, b, a", composer.Generate());
    }

    [Fact]
    public void StackTextComposer_ReverseItems()
    {
        var composer = new StackTextComposer(", ") { ReverseItems = true };

        composer.Push("a").Push("b").Push("c");

        Assert.Equal("a, b, c", composer.Generate());
    }

    [Fact]
    public void QueueTextComposer_FIFOOrder()
    {
        var composer = new QueueTextComposer(", ");

        composer.Enqueue("a").Enqueue("b").Enqueue("c");

        Assert.Equal("a, b, c", composer.Generate());
    }

    [Fact]
    public void QueueTextComposer_ReverseItems()
    {
        var composer = new QueueTextComposer(", ") { ReverseItems = true };

        composer.Enqueue("a").Enqueue("b").Enqueue("c");

        Assert.Equal("c, b, a", composer.Generate());
    }

    [Fact]
    public void SequenceTextComposer_BasicSeparator()
    {
        var composer = new SequenceTextComposer(", ").Append("a", "b", "c");

        Assert.Equal("a, b, c", composer.Generate());
    }

    [Fact]
    public void SequenceTextComposer_EmptySequence_ProducesEmptyText()
    {
        Assert.Equal(string.Empty, new SequenceTextComposer(", ").Generate());
    }

    [Fact]
    public void SequenceTextComposer_ActiveItemPrefixSuffix_AreHonored()
    {
        //Regression: Generate() used to pass raw strings to Concatenate, ignoring
        //the ActiveItemPrefix/ActiveItemSuffix properties
        var composer = new SequenceTextComposer(", ")
        {
            ActiveItemPrefix = "[",
            ActiveItemSuffix = "]",
            FinalPrefix = "(",
            FinalSuffix = ")"
        };

        composer.Append("a", "b", "c");

        Assert.Equal("([a], [b], [c])", composer.Generate());
    }

    [Fact]
    public void SequenceTextComposer_ReverseItems()
    {
        var composer = new SequenceTextComposer(", ") { ReverseItems = true };

        composer.Append("a", "b", "c");

        Assert.Equal("c, b, a", composer.Generate());
    }

    [Fact]
    public void SequenceTextComposer_GenerateStringFunc_HonorsPrefixSuffix()
    {
        var composer = new SequenceTextComposer(", ")
        {
            ActiveItemPrefix = "[",
            ActiveItemSuffix = "]"
        };

        composer.Append("a", "b");

        Assert.Equal("[A], [B]", composer.Generate(item => item.ToUpper()));
    }

    [Fact]
    public void SequenceTextComposer_GenerateItemFunc_ReceivesPrefixedItem()
    {
        var composer = new SequenceTextComposer(", ")
        {
            ActiveItemPrefix = "[",
            ActiveItemSuffix = "]"
        };

        composer.Append("a", "b");

        Assert.Equal("[a], [b]", composer.Generate((Func<TextComposerLib.Text.Structured.StructuredTextItem, string>)(item => item.ToString())));
        Assert.Equal("a, b", composer.Generate((Func<TextComposerLib.Text.Structured.StructuredTextItem, string>)(item => item.Text)));
    }

    [Fact]
    public void PriorityQueueTextComposer_GeneratesInPriorityOrder()
    {
        //Regression: Generate() used to enumerate the raw heap array order
        var composer = new PriorityQueueTextComposer<int>(", ");

        composer
            .Enqueue(3, "c")
            .Enqueue(1, "a")
            .Enqueue(2, "b");

        Assert.Equal("a, b, c", composer.Generate());
    }

    [Fact]
    public void PriorityQueueTextComposer_Generate_DoesNotConsumeTheQueue()
    {
        var composer = new PriorityQueueTextComposer<int>(", ");

        composer
            .Enqueue(3, "c")
            .Enqueue(1, "a")
            .Enqueue(2, "b");

        var first = composer.Generate();
        var second = composer.Generate();

        Assert.Equal("a, b, c", first);
        Assert.Equal("a, b, c", second);
        Assert.Equal(3, composer.Count);
    }

    [Fact]
    public void PriorityQueueTextComposer_ItemFuncOverload_PriorityOrder()
    {
        var composer = new PriorityQueueTextComposer<int>(", ");

        composer
            .Enqueue(30, "c")
            .Enqueue(10, "a")
            .Enqueue(20, "b");

        Assert.Equal("A, B, C", composer.Generate(item => item.Text.ToUpper()));
    }

    [Fact]
    public void PriorityQueueTextComposer_ReverseItems()
    {
        var composer = new PriorityQueueTextComposer<int>(", ") { ReverseItems = true };

        composer
            .Enqueue(3, "c")
            .Enqueue(1, "a")
            .Enqueue(2, "b");

        Assert.Equal("c, b, a", composer.Generate());
    }

    [Fact]
    public void DictionaryTextComposer_BasicGenerate()
    {
        var composer = new DictionaryTextComposer(", ");

        composer.Add("x", "1");
        composer.Add("y", "2");

        Assert.Equal("x1, y2", composer.Generate());
    }

    [Fact]
    public void DictionaryTextComposer_KeyPrefixSuffix()
    {
        var composer = new DictionaryTextComposer(", ")
        {
            KeyPrefix = "[",
            KeySuffix = "]"
        };

        composer.Add("x", "1");
        composer.Add("y", "2");

        Assert.Equal("[x]1, [y]2", composer.Generate());
    }

    [Fact]
    public void DictionaryTextComposer_ItemPrefixSuffixAndFinalAffixes()
    {
        var composer = new DictionaryTextComposer(", ")
        {
            ActiveItemPrefix = "<",
            ActiveItemSuffix = ">",
            FinalPrefix = "{",
            FinalSuffix = "}"
        };

        composer.Add("x", "1");
        composer.Add("y", "2");

        Assert.Equal("{x<1>, y<2>}", composer.Generate());
    }

    [Fact]
    public void DictionaryTextComposer_MissingKey_ReturnsEmptyItem()
    {
        var composer = new DictionaryTextComposer(", ");

        Assert.Equal(string.Empty, composer["missing"].Text);
        Assert.False(composer.ContainsKey("missing"));
    }

    [Fact]
    public void ListComposerCollection_KeyValuePairMembers_AreImplemented()
    {
        //Regression: Contains/CopyTo/Remove(KeyValuePair) used to throw NotImplementedException
        var collection = new ListComposerCollection();
        var list = collection.AddComposer("a", ", ");
        list.Add("x");

        var pair = new KeyValuePair<string, ListTextComposer>("a", list);

        Assert.True(collection.Contains(pair));
        Assert.False(collection.Contains(
            new KeyValuePair<string, ListTextComposer>("a", new ListTextComposer())
        ));

        var array = new KeyValuePair<string, ListTextComposer>[2];
        collection.CopyTo(array, 1);
        Assert.Equal(pair, array[1]);

        Assert.True(collection.Remove(pair));
        Assert.Empty(collection);
    }

    [Fact]
    public void ListComposerCollection_ValueSource_AndToParametersDictionary()
    {
        var collection = new ListComposerCollection();
        var list = collection.AddComposer("a", ", ");
        list.AddRange("x", "y");

        Assert.True(collection.ContainsParameter("a"));
        Assert.True(collection.TryGetParameterValue("a", out var value));
        Assert.Equal("x, y", value);
        Assert.Equal("x, y", collection.GetParameterValue("a"));

        var dict = collection.ToParametersDictionary();
        Assert.Equal("x, y", dict["a"]);
    }

    [Fact]
    public void ListComposerCollection_SetSeparatorAndAffixes_AppliesToAll()
    {
        var collection = new ListComposerCollection("a", "b");
        collection.SetSeparator(", ");
        collection.SetItemPrefix("[");
        collection.SetItemSuffix("]");
        collection.SetFinalPrefix("(");
        collection.SetFinalPostfix(")");

        collection["a"].Add("1");
        collection["b"].Add("2");

        Assert.Equal("([1])", collection["a"].ToString());
        Assert.Equal("([2])", collection["b"].ToString());
    }
}
