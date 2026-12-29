using System.Text.RegularExpressions;
using TextComposerLib;

namespace TextComposerLib.Tests.Strings;

/// <summary>
/// Basic validation tests for StringRegExUtils replace/remove helpers.
/// </summary>
public class StringRegExUtilsTests
{
    [Fact]
    public void RegExReplaceAll_ReplacesEveryMatch()
    {
        Assert.Equal("aXbXcX", "a1b2c3".RegExReplaceAll(@"\d", "X"));
        Assert.Equal("--", "ab".RegExReplaceAll("[ab]", "-"));
    }

    [Fact]
    public void RegExReplaceAll_RespectsOptions()
    {
        Assert.Equal("aBc", "aBc".RegExReplaceAll("b", "X"));
        Assert.Equal("aXc", "aBc".RegExReplaceAll("b", "X", RegexOptions.IgnoreCase));
    }

    [Fact]
    public void RegExReplaceAll_FuncReceivesMatchedText()
    {
        var result = "4 5".RegExReplaceAll(
            @"\d+",
            match => (int.Parse(match) * int.Parse(match)).ToString()
        );

        Assert.Equal("16 25", result);
    }

    [Fact]
    public void RegExRemoveAll_RemovesEveryMatch()
    {
        Assert.Equal("abc", "a1b2c3".RegExRemoveAll(@"\d"));
        Assert.Equal("Hello  World", "Hello,  World!".RegExRemoveAll(@"[^\w ]"));
        Assert.Equal("no change", "no change".RegExRemoveAll(@"\d"));
    }

    [Fact]
    public void RegExReplaceAll_RepeatedCallsWithSamePattern_AreCorrect()
    {
        //Repeated calls hit the compiled-regex cache and must stay correct
        for (var i = 0; i < 20; i++)
        {
            Assert.Equal("aXbXcX", "a1b2c3".RegExReplaceAll(@"\d", "X"));
            Assert.Equal("abc", "a1b2c3".RegExRemoveAll(@"\d"));
        }
    }

    [Fact]
    public void RegExReplaceAll_RepeatedCallsWithNonDefaultOptions_AreCorrect()
    {
        //Same pattern with different options must not collide in the cache
        for (var i = 0; i < 20; i++)
        {
            Assert.Equal("aBc", "aBc".RegExReplaceAll("b", "X"));
            Assert.Equal("aXc", "aBc".RegExReplaceAll("b", "X", RegexOptions.IgnoreCase));

            //Without Singleline the dot does not match the newline; with it, it does
            Assert.Equal("a\nb c", "a\nb c".RegExRemoveAll("a.b"));
            Assert.Equal(" c", "a\nb c".RegExRemoveAll("a.b", RegexOptions.Singleline));
        }
    }

    [Fact]
    public void RegExReplaceAll_FuncOverload_RepeatedCallsAreCorrect()
    {
        for (var i = 0; i < 20; i++)
        {
            var result = "4 5".RegExReplaceAll(
                @"\d+",
                match => (int.Parse(match) * int.Parse(match)).ToString()
            );

            Assert.Equal("16 25", result);
        }
    }
}
