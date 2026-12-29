using TextComposerLib.Text.Literals;

namespace TextComposerLib.Tests.Text.Literals;

/// <summary>
/// Validation tests for the HTML entity literals in <see cref="HtmlLiterals"/>.
/// Regression: several entity strings were corrupted (an invisible zero-width
/// non-joiner inside UpperAlpha, and misspelled entity names).
/// </summary>
public class HtmlLiteralsTests
{
    [Fact]
    public void UpperGreekLetters_HaveValidEntityStrings()
    {
        Assert.Equal("&Alpha;", HtmlLiterals.UpperAlpha);
        Assert.Equal("&Beta;", HtmlLiterals.UpperBeta);
        Assert.Equal("&Gamma;", HtmlLiterals.UpperGeomma);
        Assert.Equal("&Delta;", HtmlLiterals.UpperDelta);
        Assert.Equal("&Epsilon;", HtmlLiterals.UpperEpsilon);
        Assert.Equal("&Omega;", HtmlLiterals.UpperOmega);
    }

    [Fact]
    public void LowerGreekLetters_HaveValidEntityStrings()
    {
        Assert.Equal("&alpha;", HtmlLiterals.LowerAlpha);
        Assert.Equal("&beta;", HtmlLiterals.LowerBeta);
        Assert.Equal("&gamma;", HtmlLiterals.LowerGeomma);
        Assert.Equal("&delta;", HtmlLiterals.LowerDelta);
        Assert.Equal("&epsilon;", HtmlLiterals.LowerEpsilon);
        Assert.Equal("&omega;", HtmlLiterals.LowerOmega);
    }

    [Fact]
    public void MathOperators_HaveValidEntityStrings()
    {
        Assert.Equal("&minus;", HtmlLiterals.MathMinusSign);
    }

    [Fact]
    public void EntityStrings_ContainOnlyAsciiCharacters()
    {
        //Guards against invisible characters like the zero-width non-joiner
        //that was previously embedded in UpperAlpha
        Assert.All(HtmlLiterals.UpperAlpha, c => Assert.True(c < 128));
        Assert.All(HtmlLiterals.UpperGeomma, c => Assert.True(c < 128));
        Assert.All(HtmlLiterals.LowerAlpha, c => Assert.True(c < 128));
        Assert.All(HtmlLiterals.LowerEpsilon, c => Assert.True(c < 128));
    }
}
