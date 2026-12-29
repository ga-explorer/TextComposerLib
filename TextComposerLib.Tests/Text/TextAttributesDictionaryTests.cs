using System.Globalization;
using TextComposerLib.Text.Attributes;

namespace TextComposerLib.Tests.Text.Attributes;

/// <summary>
/// Validation tests for <see cref="TextAttributesDictionary"/>.
/// </summary>
public class TextAttributesDictionaryTests
{
    [Fact]
    public void SetNumberValue_UsesInvariantCulture()
    {
        //Regression: the number value used to be formatted with the current
        //culture, producing '1,5' on comma-decimal cultures like de-DE
        var originalCulture = CultureInfo.CurrentCulture;

        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("de-DE");

            var attributes = new TextAttributesDictionary();

            attributes.SetNumberValue("x", 1.5);

            Assert.Equal("1.5", attributes["x"]);
            Assert.Equal("x: 1.5", attributes.AttributesText);
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }

    [Fact]
    public void SetNumberValue_CompareWithCurrentCultureFormatting()
    {
        var originalCulture = CultureInfo.CurrentCulture;

        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("de-DE");

            //Prove the thread culture is a comma-decimal culture in this test
            Assert.Equal("1,5", 1.5.ToString("G"));

            var attributes = new TextAttributesDictionary();
            attributes.SetNumberValue("x", 1.5);

            Assert.Equal("1.5", attributes["x"]);
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }

    [Fact]
    public void SetTextValue_And_AttributesText()
    {
        var attributes = new TextAttributesDictionary();

        attributes.SetTextValue("a", "1");
        attributes.SetTextValue("b", "2");

        Assert.Equal("a: 1" + "," + Environment.NewLine + "b: 2", attributes.AttributesText);
    }

    [Fact]
    public void HiddenDefaultAttributes_AreExcludedFromAttributes()
    {
        var attributes = new TextAttributesDictionary();

        attributes.SetTextValue("a", "v", "v"); //value equals its default: hidden
        attributes.SetTextValue("b", "w");

        Assert.Equal("b: w", attributes.AttributesText);
        Assert.Contains("a: v", attributes.AllAttributesText);
        Assert.True(attributes.ContainsNonDefaultAttributes);
    }

    [Fact]
    public void Indexer_MissingKey_ReturnsEmptyString()
    {
        var attributes = new TextAttributesDictionary();

        Assert.Equal(string.Empty, attributes["missing"]);
        Assert.False(attributes.ContainsKey("missing"));
        Assert.False(attributes.TryGetValue("missing", out var value));
        Assert.Equal(string.Empty, value);
    }

    [Fact]
    public void RemoveAttribute_And_Clear()
    {
        var attributes = new TextAttributesDictionary();

        attributes.SetTextValue("a", "1");
        attributes.SetTextValue("b", "2");

        attributes.RemoveAttribute("a");

        Assert.Single(attributes);

        attributes.Clear();

        Assert.Equal(0, attributes.Count);
        Assert.Equal(string.Empty, attributes.AttributesText);
    }
}
