using System.Xml.Linq;
using TextComposerLib.Settings;

namespace TextComposerLib.Tests.Settings;

/// <summary>
/// Validation tests for <see cref="SettingsComposer"/>: parent-chain value
/// resolution, chain queries, updates, and XML round-trips.
/// </summary>
public class SettingsComposerTests : IDisposable
{
    private readonly string _tempDir =
        Path.Combine(Path.GetTempPath(), "tcl-tests-" + Guid.NewGuid().ToString("N"));

    private string TempFile(string name)
    {
        Directory.CreateDirectory(_tempDir);
        return Path.Combine(_tempDir, name);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
            Directory.Delete(_tempDir, true);
    }

    [Fact]
    public void Indexer_GetAndSet_OnTopLevelComposer()
    {
        var s = new SettingsComposer();

        s["key"] = "value";

        Assert.Equal("value", s["key"]);
        Assert.True(s.ContainsKey("key"));
        Assert.Single(s);
    }

    [Fact]
    public void Indexer_SetNullValue_StoresEmptyString()
    {
        var s = new SettingsComposer();

        //The setter coalesces null values to the empty string
        s["key"] = null!;

        Assert.Equal(string.Empty, s["key"]);
    }

    [Fact]
    public void Indexer_MissingKey_ReturnsEmptyString()
    {
        var s = new SettingsComposer();

        Assert.Equal(string.Empty, s["missing"]);
    }

    [Fact]
    public void ChildComposer_InheritsParentValuesForRead()
    {
        var parent = new SettingsComposer();
        parent["shared"] = "parent-value";
        parent["parent-only"] = "p";

        var child = new SettingsComposer(parent);
        child["child-only"] = "c";

        Assert.Equal("parent-value", child["shared"]);
        Assert.Equal("p", child["parent-only"]);
        Assert.Equal("c", child["child-only"]);
        //Reading from the parent must not see the child's item
        Assert.Equal(string.Empty, parent["child-only"]);
    }

    [Fact]
    public void ChildComposer_SetOverridesParentForItselfOnly()
    {
        var parent = new SettingsComposer();
        parent["shared"] = "parent-value";

        var child = new SettingsComposer(parent);
        child["shared"] = "child-value";

        Assert.Equal("child-value", child["shared"]);
        Assert.Equal("parent-value", parent["shared"]);
    }

    [Fact]
    public void TryGetValue_SearchesOnlyOwnItems()
    {
        var parent = new SettingsComposer();
        parent["k"] = "v";

        var child = new SettingsComposer(parent);

        Assert.False(child.TryGetValue("k", out _));
        Assert.True(child.TryGetValueFromChain("k", out var value));
        Assert.Equal("v", value);
    }

    [Fact]
    public void ChainContainsKey_SearchesWholeChain()
    {
        var parent = new SettingsComposer();
        parent["k"] = "v";

        var child = new SettingsComposer(parent);

        Assert.True(child.ChainContainsKey("k"));
        Assert.True(parent.ChainContainsKey("k"));
        //The parent's chain does not include the child's items
        Assert.False(parent.ChainContainsKey("missing"));
    }

    [Fact]
    public void ReadAllSettings_ChildOverridesParent()
    {
        var parent = new SettingsComposer();
        parent["a"] = "parent-a";
        parent["b"] = "parent-b";

        var child = new SettingsComposer(parent);
        child["b"] = "child-b";
        child["c"] = "child-c";

        var all = child.ReadAllSettings();

        Assert.Equal(3, all.Count);
        Assert.Equal("parent-a", all["a"]);
        Assert.Equal("child-b", all["b"]);
        Assert.Equal("child-c", all["c"]);
    }

    [Fact]
    public void ReadAllKeys_ReturnsDistinctKeys()
    {
        var parent = new SettingsComposer();
        parent["a"] = "1";

        var child = new SettingsComposer(parent);
        child["a"] = "2";
        child["b"] = "3";

        Assert.Equal(new[] { "a", "b" }, child.ReadAllKeys().OrderBy(k => k).ToArray());
    }

    [Fact]
    public void UpdateFrom_Dictionary_CopiesItems()
    {
        var s = new SettingsComposer();
        s["old"] = "original";

        s.UpdateFrom(new Dictionary<string, string>
        {
            ["old"] = "updated",
            ["new"] = "added"
        });

        Assert.Equal("updated", s["old"]);
        Assert.Equal("added", s["new"]);
    }

    [Fact]
    public void UpdateFrom_XDocument_RoundTripsToXDocument()
    {
        var original = new SettingsComposer();
        original["first"] = "1";
        original["second"] = "two";

        var xdoc = original.ToXDocument();

        var restored = new SettingsComposer();
        restored.UpdateFrom(xdoc);

        Assert.Equal("1", restored["first"]);
        Assert.Equal("two", restored["second"]);
    }

    [Fact]
    public void UpdateFromFile_RoundTripsWithToFile()
    {
        var original = new SettingsComposer();
        original["alpha"] = "1";
        original["beta"] = "2";

        var file = TempFile("settings.xml");
        original.FilePath = file;
        Assert.Equal(string.Empty, original.ToFile());

        var restored = new SettingsComposer { FilePath = file };
        Assert.Equal(string.Empty, restored.UpdateFromFile());

        Assert.Equal("1", restored["alpha"]);
        Assert.Equal("2", restored["beta"]);
    }

    [Fact]
    public void ChainToFile_IncludesParentItems()
    {
        var parent = new SettingsComposer();
        parent["p"] = "from-parent";

        var child = new SettingsComposer(parent);
        child["c"] = "from-child";

        var file = TempFile("chain.xml");
        Assert.Equal(string.Empty, child.ChainToFile(file));

        var restored = new SettingsComposer { FilePath = file };
        restored.UpdateFromFile();

        Assert.Equal("from-parent", restored["p"]);
        Assert.Equal("from-child", restored["c"]);
    }

    [Fact]
    public void ToXElement_ProducesSettingsElement()
    {
        var s = new SettingsComposer();
        s["k"] = "v";

        var element = s.ToXElement();

        Assert.NotNull(element);
        Assert.Equal("v", s["k"]);
    }

    [Fact]
    public void Remove_DeletesOwnItemOnly()
    {
        var parent = new SettingsComposer();
        parent["k"] = "v";

        var child = new SettingsComposer(parent);
        child["k"] = "child-v";

        Assert.True(child.Remove("k"));
        //After removing its own override the child sees the parent's value again
        Assert.Equal("v", child["k"]);
    }

    [Fact]
    public void FindComposer_LocatesOwnerOfKey()
    {
        var parent = new SettingsComposer();
        parent["p"] = "v";

        var child = new SettingsComposer(parent);
        child["c"] = "v";

        Assert.Same(parent, child.FindComposer("p"));
        Assert.Same(child, child.FindComposer("c"));
        Assert.Null(child.FindComposer("missing"));
    }

    [Fact]
    public void ClearItems_RemovesOnlyOwnItems()
    {
        var parent = new SettingsComposer();
        parent["p"] = "v";

        var child = new SettingsComposer(parent);
        child["c"] = "v";
        child.ClearItems();

        Assert.Empty(child);
        Assert.Equal("v", child["p"]);
        Assert.Single(parent);
    }
}
