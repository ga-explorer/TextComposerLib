using TextComposerLib.Text.Tree;

namespace TextComposerLib.Tests.Text.Tree;

/// <summary>
/// Validation tests for <see cref="TreeTextComposer"/>: child creation through
/// AddChild/GetOrAddChild/GetOrAddPath and the read-only dictionary surface with
/// dot-separated path keys.
/// </summary>
public class TreeTextComposerTests
{
    [Fact]
    public void DefaultInstance_IsEmptyRoot()
    {
        var tree = new TreeTextComposer();

        Assert.True(tree.IsRoot);
        Assert.True(tree.IsLeaf);
        Assert.Equal(0, tree.Count);
        Assert.Empty(tree.Keys);
        Assert.Empty(tree.Values);
    }

    [Fact]
    public void ContainsKey_OnEmptyTree_ReturnsFalse()
    {
        var tree = new TreeTextComposer();

        Assert.False(tree.ContainsChild("a"));
        Assert.False(tree.ContainsKey("a"));
        Assert.False(tree.ContainsKey("a.b.c"));
    }

    [Fact]
    public void TryGetValue_OnEmptyTree_ReturnsFalse()
    {
        var tree = new TreeTextComposer();

        var found = tree.TryGetValue("a.b", out var value);

        Assert.False(found);
        Assert.Null(value);
    }

    [Fact]
    public void TryGetChild_OnEmptyTree_ReturnsFalse()
    {
        var tree = new TreeTextComposer();

        Assert.False(tree.TryGetChild("a", out var value));
        Assert.Null(value);
    }

    [Fact]
    public void Indexer_OnEmptyTree_ThrowsKeyNotFound()
    {
        var tree = new TreeTextComposer();

        Assert.Throws<KeyNotFoundException>(() => tree["a"]);
        Assert.Throws<KeyNotFoundException>(() => tree["a.b.c"]);
    }

    [Fact]
    public void SingleSegmentKey_BehavesLikeDirectChildLookup()
    {
        //A single-segment key must be looked up as one child, not character by character
        var tree = new TreeTextComposer();

        Assert.False(tree.ContainsKey("abc"));
        Assert.False(tree.TryGetValue("abc", out _));
        Assert.Throws<KeyNotFoundException>(() => tree["abc"]);
    }


    [Fact]
    public void AddChild_CreatesChildNode()
    {
        var root = new TreeTextComposer();

        var child = root.AddChild("a");

        Assert.Same(child, root["a"]);
        Assert.Same(root, child.ParentNode);
        Assert.True(root.IsRoot);
        Assert.False(root.IsLeaf);
        Assert.False(child.IsRoot);
        Assert.True(child.IsLeaf);
        Assert.Equal(1, root.Count);
        Assert.Equal(0, child.Count);
        Assert.True(root.ContainsChild("a"));
        Assert.True(root.ContainsKey("a"));
    }

    [Fact]
    public void AddChild_DuplicateName_Throws()
    {
        var root = new TreeTextComposer();

        root.AddChild("a");

        Assert.Throws<ArgumentException>(() => root.AddChild("a"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void AddChild_NullOrEmptyName_Throws(string? childName)
    {
        var root = new TreeTextComposer();

        Assert.Throws<ArgumentException>(() => root.AddChild(childName!));
    }

    [Fact]
    public void GetOrAddChild_ReturnsExistingChild()
    {
        var root = new TreeTextComposer();

        var child1 = root.AddChild("a");
        var child2 = root.GetOrAddChild("a");

        Assert.Same(child1, child2);
        Assert.Equal(1, root.Count);
    }

    [Fact]
    public void GetOrAddChild_CreatesMissingChild()
    {
        var root = new TreeTextComposer();

        var child = root.GetOrAddChild("a");

        Assert.Same(child, root["a"]);
        Assert.Equal(1, root.Count);
    }

    [Fact]
    public void GetOrAddPath_CreatesIntermediateNodes()
    {
        var root = new TreeTextComposer();

        var node = root.GetOrAddPath("x.y.z");

        Assert.Same(node, root["x.y.z"]);
        Assert.True(root.ContainsKey("x"));
        Assert.True(root.ContainsKey("x.y"));
        Assert.True(root.ContainsKey("x.y.z"));
        Assert.True(root["x"].ContainsKey("y"));
        Assert.True(root["x.y"].ContainsKey("z"));
        Assert.True(node.IsLeaf);
    }

    [Fact]
    public void ThreeLevelTree_PathLookups()
    {
        var root = new TreeTextComposer();

        var a = root.AddChild("a");
        var b = a.AddChild("b");
        var c = b.AddChild("c");

        //Dotted-path lookups
        Assert.Same(a, root["a"]);
        Assert.Same(b, root["a.b"]);
        Assert.Same(c, root["a.b.c"]);

        //ContainsKey with paths
        Assert.True(root.ContainsKey("a"));
        Assert.True(root.ContainsKey("a.b"));
        Assert.True(root.ContainsKey("a.b.c"));
        Assert.False(root.ContainsKey("a.x"));
        Assert.False(root.ContainsKey("a.b.c.d"));
        Assert.False(root.ContainsKey("z"));

        //TryGetValue with paths
        Assert.True(root.TryGetValue("a.b.c", out var found));
        Assert.Same(c, found);

        Assert.False(root.TryGetValue("a.b.x", out var missing));
        Assert.Null(missing);

        Assert.False(root.TryGetValue("z.z.z", out var missing2));
        Assert.Null(missing2);

        //Missing paths throw a meaningful exception
        var ex = Assert.Throws<KeyNotFoundException>(() => root["a.z"]);
        Assert.Contains("z", ex.Message);
        Assert.Throws<KeyNotFoundException>(() => root["a.b.c.d"]);
    }

    [Fact]
    public void KeysAndValues_EnumerateDirectChildren()
    {
        var root = new TreeTextComposer();

        var a = root.AddChild("a");
        var b = root.AddChild("b");

        Assert.Equal(new[] { "a", "b" }, root.Keys);
        Assert.Equal(new[] { a, b }, root.Values);
        Assert.Equal(2, root.Count);

        //The dictionary surface enumerates direct children only
        var pairs = root.ToList();
        Assert.Equal(2, pairs.Count);
        Assert.Equal("a", pairs[0].Key);
        Assert.Same(a, pairs[0].Value);
        Assert.Equal("b", pairs[1].Key);
        Assert.Same(b, pairs[1].Value);

        //The child's dictionary contains its own children, not the parent's
        a.AddChild("child");
        Assert.Equal(1, a.Count);
        Assert.Equal(new[] { "child" }, a.Keys);
    }

    [Fact]
    public void PathSegments_AreTrimmed()
    {
        var root = new TreeTextComposer();

        root.AddChild("a").AddChild("b");

        Assert.True(root.ContainsKey(" a . b "));
        Assert.True(root.TryGetValue(" a . b ", out var found));
        Assert.NotNull(found);
    }
}
