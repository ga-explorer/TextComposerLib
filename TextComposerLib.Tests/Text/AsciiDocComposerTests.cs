using TextComposerLib.Text.AsciiDoc;

namespace TextComposerLib.Tests.Text.AsciiDoc;

/// <summary>
/// Validation tests for <see cref="AsciiDocComposer"/>: exact rendered output of the
/// AsciiDoc markup helper methods.
/// </summary>
public class AsciiDocComposerTests
{
    private static string NL => Environment.NewLine;


    [Fact]
    public void AppendTitle_RendersLevelOneTitle()
    {
        var composer = new AsciiDocComposer();

        composer.AppendTitle("My Document");

        Assert.Equal("= My Document" + NL, composer.ToString());
    }

    [Theory]
    [InlineData(1, "= Section")]
    [InlineData(2, "== Section")]
    [InlineData(3, "=== Section")]
    [InlineData(4, "==== Section")]
    public void AppendHeading_RendersEqualSignsPrefix(int level, string expectedLine)
    {
        var composer = new AsciiDocComposer();

        composer.AppendHeading("Section", level);

        Assert.Equal(expectedLine + NL, composer.ToString());
    }

    [Fact]
    public void AppendHeading_LevelIsClamped()
    {
        var composer = new AsciiDocComposer();

        composer.AppendHeading("S", 0);

        Assert.Equal("= S" + NL, composer.ToString());

        composer.ClearText();

        composer.AppendHeading("S", 9);

        Assert.Equal("====== S" + NL, composer.ToString());
    }

    [Fact]
    public void AppendBlockCode_RendersFencedBlock()
    {
        var composer = new AsciiDocComposer();

        composer.AppendBlockCode("int x = 1;");

        Assert.Equal(
            "----" + NL + "int x = 1;" + NL + "----" + NL,
            composer.ToString()
        );
    }

    [Fact]
    public void AppendBlockCode_FollowingTextStartsOnNewLine()
    {
        //Unlike the old Markdown block-code bug, the closing fence ends with a
        //new line so text appended afterwards does not continue the fence line
        var composer = new AsciiDocComposer();

        composer
            .AppendBlockCode("code")
            .Append("after");

        Assert.Equal(
            "----" + NL + "code" + NL + "----" + NL + "after",
            composer.ToString()
        );
    }

    [Fact]
    public void AppendBlockCode_InMiddleOfDocument_StartsOnNewLine()
    {
        var composer = new AsciiDocComposer();

        composer
            .AppendTitle("T")
            .AppendBlockCode("code");

        Assert.Equal(
            "= T" + NL + "----" + NL + "code" + NL + "----" + NL,
            composer.ToString()
        );
    }

    [Fact]
    public void AppendBulletItem_RendersAsteriskItem()
    {
        var composer = new AsciiDocComposer();

        composer.AppendBulletItem("first");
        composer.AppendBulletItem("second");

        Assert.Equal("* first" + NL + "* second" + NL, composer.ToString());
    }

    [Fact]
    public void AppendBulletItem_NestedLevel_RendersMultipleAsterisks()
    {
        var composer = new AsciiDocComposer();

        composer
            .AppendBulletItem("top")
            .AppendBulletItem("nested", 2);

        Assert.Equal("* top" + NL + "** nested" + NL, composer.ToString());
    }

    [Fact]
    public void AppendNumberedItem_RendersDotItem()
    {
        var composer = new AsciiDocComposer();

        composer
            .AppendNumberedItem("first")
            .AppendNumberedItem("second");

        Assert.Equal(". first" + NL + ". second" + NL, composer.ToString());
    }

    [Fact]
    public void AppendBold_WrapsTextWithAsterisks()
    {
        var composer = new AsciiDocComposer();

        composer.Append("value: ").AppendBold("important");

        Assert.Equal("value: *important*", composer.ToString());
    }

    [Fact]
    public void AppendItalic_WrapsTextWithUnderscores()
    {
        var composer = new AsciiDocComposer();

        composer.Append("value: ").AppendItalic("careful");

        Assert.Equal("value: _careful_", composer.ToString());
    }

    [Fact]
    public void AppendBoldAndItalic_EmptyText_DoesNothing()
    {
        var composer = new AsciiDocComposer();

        composer.AppendBold(string.Empty).AppendItalic(string.Empty);

        Assert.Equal(string.Empty, composer.ToString());
    }

    [Fact]
    public void AppendHorizontalRule_RendersThreeQuotes()
    {
        var composer = new AsciiDocComposer();

        composer.AppendHorizontalRule();

        Assert.Equal("'''" + NL, composer.ToString());
    }

    [Fact]
    public void CombinedDocument_RendersExactOutput()
    {
        var composer = new AsciiDocComposer();

        composer
            .AppendTitle("Doc")
            .AppendHeading("Intro", 2)
            .AppendBulletItem("point one")
            .AppendNumberedItem("step one")
            .AppendBlockCode("var x = 1;")
            .AppendHorizontalRule();

        Assert.Equal(
            "= Doc" + NL +
            "== Intro" + NL +
            "* point one" + NL +
            ". step one" + NL +
            "----" + NL +
            "var x = 1;" + NL +
            "----" + NL +
            "'''" + NL,
            composer.ToString()
        );
    }
}
