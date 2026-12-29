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

    [Fact]
    public void AppendSourceBlock_WithoutLanguage_RendersPlainFencedBlock()
    {
        var composer = new AsciiDocComposer();

        composer.AppendSourceBlock("int x = 1;");

        Assert.Equal(
            "----" + NL + "int x = 1;" + NL + "----" + NL,
            composer.ToString()
        );
    }

    [Fact]
    public void AppendSourceBlock_WithLanguage_RendersSourceAttributeThenFence()
    {
        var composer = new AsciiDocComposer();

        composer.AppendSourceBlock("var x = 1;", "js");

        Assert.Equal(
            "[source,js]" + NL + "----" + NL + "var x = 1;" + NL + "----" + NL,
            composer.ToString()
        );
    }

    [Fact]
    public void AppendSourceBlock_InMiddleOfDocument_StartsOnNewLine()
    {
        var composer = new AsciiDocComposer();

        composer
            .AppendTitle("T")
            .AppendSourceBlock("code", "js");

        Assert.Equal(
            "= T" + NL + "[source,js]" + NL + "----" + NL + "code" + NL + "----" + NL,
            composer.ToString()
        );
    }

    [Fact]
    public void AppendBlockCode_WithLanguage_RendersSourceAttributeThenFence()
    {
        var composer = new AsciiDocComposer();

        composer.AppendBlockCode("SELECT 1;", "sql");

        Assert.Equal(
            "[source,sql]" + NL + "----" + NL + "SELECT 1;" + NL + "----" + NL,
            composer.ToString()
        );
    }

    [Fact]
    public void AppendBlockTitle_RendersDotPrefixLine()
    {
        var composer = new AsciiDocComposer();

        composer.AppendBlockTitle("A titled block");

        Assert.Equal(".A titled block" + NL, composer.ToString());
    }

    [Fact]
    public void AppendNote_RendersNoteLine()
    {
        var composer = new AsciiDocComposer();

        composer.AppendNote("check the config");

        Assert.Equal("NOTE: check the config" + NL, composer.ToString());
    }

    [Fact]
    public void AppendTip_RendersTipLine()
    {
        var composer = new AsciiDocComposer();

        composer.AppendTip("use keyboard shortcuts");

        Assert.Equal("TIP: use keyboard shortcuts" + NL, composer.ToString());
    }

    [Fact]
    public void AppendWarning_RendersWarningLine()
    {
        var composer = new AsciiDocComposer();

        composer.AppendWarning("this API is deprecated");

        Assert.Equal("WARNING: this API is deprecated" + NL, composer.ToString());
    }

    [Fact]
    public void AppendCaution_RendersCautionLine()
    {
        var composer = new AsciiDocComposer();

        composer.AppendCaution("hot surface");

        Assert.Equal("CAUTION: hot surface" + NL, composer.ToString());
    }

    [Fact]
    public void AppendImportant_RendersImportantLine()
    {
        var composer = new AsciiDocComposer();

        composer.AppendImportant("read this first");

        Assert.Equal("IMPORTANT: read this first" + NL, composer.ToString());
    }

    [Fact]
    public void AppendAdmonitionBlock_RendersAttributeAndFencedLines()
    {
        var composer = new AsciiDocComposer();

        composer.AppendAdmonitionBlock("note", "line 1", "line 2");

        Assert.Equal(
            "[NOTE]" + NL + "====" + NL + "line 1" + NL + "line 2" + NL + "====" + NL,
            composer.ToString()
        );
    }

    [Fact]
    public void AppendAdmonitionBlock_NoLines_EmitsNothing()
    {
        var composer = new AsciiDocComposer();

        composer.AppendAdmonitionBlock("note");

        Assert.Equal(string.Empty, composer.ToString());
    }

    [Fact]
    public void AppendBlockquoteLines_RendersUnderscoreFence()
    {
        var composer = new AsciiDocComposer();

        composer.AppendBlockquoteLines("Quote line 1", "Quote line 2");

        Assert.Equal(
            "____" + NL + "Quote line 1" + NL + "Quote line 2" + NL + "____" + NL,
            composer.ToString()
        );
    }

    [Fact]
    public void AppendQuoteAttribution_RendersDoubleDashLine()
    {
        var composer = new AsciiDocComposer();

        composer.AppendQuoteAttribution("Jane Doe");

        Assert.Equal("-- Jane Doe" + NL, composer.ToString());
    }

    [Fact]
    public void AppendExampleBlock_RendersDoubleEqualsFence()
    {
        var composer = new AsciiDocComposer();

        composer.AppendExampleBlock("example line");

        Assert.Equal(
            "====" + NL + "example line" + NL + "====" + NL,
            composer.ToString()
        );
    }

    [Fact]
    public void AppendSidebarBlock_RendersAsteriskFence()
    {
        var composer = new AsciiDocComposer();

        composer.AppendSidebarBlock("sidebar line");

        Assert.Equal(
            "****" + NL + "sidebar line" + NL + "****" + NL,
            composer.ToString()
        );
    }

    [Fact]
    public void AppendOpenBlock_RendersDoubleHyphenFence()
    {
        var composer = new AsciiDocComposer();

        composer.AppendOpenBlock("open line");

        Assert.Equal(
            "--" + NL + "open line" + NL + "--" + NL,
            composer.ToString()
        );
    }

    [Fact]
    public void AppendPassthroughBlock_RendersPlusFence()
    {
        var composer = new AsciiDocComposer();

        composer.AppendPassthroughBlock("passthrough line");

        Assert.Equal(
            "++++" + NL + "passthrough line" + NL + "++++" + NL,
            composer.ToString()
        );
    }

    [Fact]
    public void AppendCommentBlock_RendersSlashFence()
    {
        var composer = new AsciiDocComposer();

        composer.AppendCommentBlock("hidden line");

        Assert.Equal(
            "////" + NL + "hidden line" + NL + "////" + NL,
            composer.ToString()
        );
    }

    [Fact]
    public void DelimitedBlocks_EmptyLines_EmitNothing()
    {
        var composer = new AsciiDocComposer();

        composer
            .AppendBlockquoteLines()
            .AppendExampleBlock(Array.Empty<string>())
            .AppendSidebarBlock()
            .AppendOpenBlock(Array.Empty<string>())
            .AppendPassthroughBlock()
            .AppendCommentBlock(Array.Empty<string>());

        Assert.Equal(string.Empty, composer.ToString());
    }

    [Fact]
    public void AppendNumberedItem_NestedLevel_RendersMultipleDots()
    {
        var composer = new AsciiDocComposer();

        composer
            .AppendNumberedItem("first")
            .AppendNumberedItem("second", 2);

        Assert.Equal(". first" + NL + ".. second" + NL, composer.ToString());
    }

    [Fact]
    public void AppendNumberedItem_LevelIsClamped()
    {
        var composer = new AsciiDocComposer();

        composer.AppendNumberedItem("s", 0);

        Assert.Equal(". s" + NL, composer.ToString());

        composer.ClearText();

        composer.AppendNumberedItem("s", 9);

        Assert.Equal("...... s" + NL, composer.ToString());
    }

    [Fact]
    public void AppendChecklistItem_RendersCheckboxBulletItems()
    {
        var composer = new AsciiDocComposer();

        composer
            .AppendChecklistItem("done task", true)
            .AppendChecklistItem("pending task")
            .AppendChecklistItem("nested task", false, 2);

        Assert.Equal(
            "* [x] done task" + NL + "* [ ] pending task" + NL + "** [ ] nested task" + NL,
            composer.ToString()
        );
    }

    [Fact]
    public void AppendLabeledItem_WithText_RendersLabelAndText()
    {
        var composer = new AsciiDocComposer();

        composer.AppendLabeledItem("CPU", "Intel");

        Assert.Equal("CPU:: Intel" + NL, composer.ToString());
    }

    [Fact]
    public void AppendLabeledItem_EmptyText_RendersLabelOnly()
    {
        var composer = new AsciiDocComposer();

        composer.AppendLabeledItem("CPU", "");

        Assert.Equal("CPU::" + NL, composer.ToString());
    }

    [Fact]
    public void AppendTableStart_WithoutColumnSpec_RendersDelimiterOnly()
    {
        var composer = new AsciiDocComposer();

        composer.AppendTableStart();

        Assert.Equal("|===" + NL, composer.ToString());
    }

    [Fact]
    public void AppendTableStart_WithColumnSpec_RendersColsAttributeAndDelimiter()
    {
        var composer = new AsciiDocComposer();

        composer.AppendTableStart("2,1");

        Assert.Equal("[cols=\"2,1\"]" + NL + "|===" + NL, composer.ToString());
    }

    [Fact]
    public void AppendTableRow_SingleCell_RendersSingleCellRow()
    {
        var composer = new AsciiDocComposer();

        composer.AppendTableRow("only");

        Assert.Equal("| only" + NL, composer.ToString());
    }

    [Fact]
    public void AppendTableRow_ThreeCells_RendersJoinedRow()
    {
        var composer = new AsciiDocComposer();

        composer.AppendTableRow("a", "b", "c");

        Assert.Equal("| a | b | c" + NL, composer.ToString());
    }

    [Fact]
    public void AppendTableRow_NoCells_EmitsNothing()
    {
        var composer = new AsciiDocComposer();

        composer.AppendTableRow();

        Assert.Equal(string.Empty, composer.ToString());
    }

    [Fact]
    public void AppendTableHeaderRow_RendersFirstRowCells()
    {
        var composer = new AsciiDocComposer();

        composer.AppendTableHeaderRow("Name", "Value");

        Assert.Equal("| Name | Value" + NL, composer.ToString());
    }

    [Fact]
    public void AppendTableEnd_RendersDelimiterLine()
    {
        var composer = new AsciiDocComposer();

        composer.AppendTableEnd();

        Assert.Equal("|===" + NL, composer.ToString());
    }

    [Fact]
    public void AppendMonospace_WrapsTextWithBackticks()
    {
        var composer = new AsciiDocComposer();

        composer.Append("key: ").AppendMonospace("value");

        Assert.Equal("key: `value`", composer.ToString());
    }

    [Fact]
    public void AppendHighlight_WrapsTextWithHashMarks()
    {
        var composer = new AsciiDocComposer();

        composer.Append("see ").AppendHighlight("this");

        Assert.Equal("see #this#", composer.ToString());
    }

    [Fact]
    public void AppendSuperscript_WrapsTextWithCarets()
    {
        var composer = new AsciiDocComposer();

        composer.Append("x").AppendSuperscript("2");

        Assert.Equal("x^2^", composer.ToString());
    }

    [Fact]
    public void AppendSubscript_WrapsTextWithTildes()
    {
        var composer = new AsciiDocComposer();

        composer.Append("H").AppendSubscript("2").Append("O");

        Assert.Equal("H~2~O", composer.ToString());
    }

    [Fact]
    public void AppendFootnote_RendersFootnoteMacro()
    {
        var composer = new AsciiDocComposer();

        composer.Append("Claim ").AppendFootnote("the supporting reference");

        Assert.Equal("Claim footnote:[the supporting reference]", composer.ToString());
    }

    [Fact]
    public void AppendLink_RendersLinkMacro()
    {
        var composer = new AsciiDocComposer();

        composer.Append("See ").AppendLink("the docs", "https://example.com/docs");

        Assert.Equal("See link:https://example.com/docs[the docs]", composer.ToString());
    }

    [Fact]
    public void AppendImage_RendersBlockImageLine()
    {
        var composer = new AsciiDocComposer();

        composer.AppendImage("screenshot.png", "Home page");

        Assert.Equal("image::screenshot.png[Home page]" + NL, composer.ToString());
    }

    [Fact]
    public void AppendInlineImage_RendersInlineImageMacro()
    {
        var composer = new AsciiDocComposer();

        composer.Append("See ").AppendInlineImage("icon.png");

        Assert.Equal("See image:icon.png[]", composer.ToString());
    }

    [Fact]
    public void AppendXref_RendersCrossReference()
    {
        var composer = new AsciiDocComposer();

        composer.AppendXref("sec-two", "Section Two");

        Assert.Equal("<<sec-two,Section Two>>", composer.ToString());
    }

    [Fact]
    public void AppendAnchor_WithReftext_RendersIdAndReftext()
    {
        var composer = new AsciiDocComposer();

        composer.AppendAnchor("setup", "Initial Setup");

        Assert.Equal("[[setup,Initial Setup]]" + NL, composer.ToString());
    }

    [Fact]
    public void AppendAnchor_WithoutReftext_RendersIdOnly()
    {
        var composer = new AsciiDocComposer();

        composer.AppendAnchor("setup");

        Assert.Equal("[[setup]]" + NL, composer.ToString());
    }

    [Fact]
    public void AppendLineBreak_AppendsSpacePlusWithoutNewLine()
    {
        var composer = new AsciiDocComposer();

        composer.Append("a").AppendLineBreak();

        Assert.Equal("a +", composer.ToString());
    }

    [Fact]
    public void AppendLineBreak_ProducesHardLineBreakBeforeNextLine()
    {
        var composer = new AsciiDocComposer();

        composer.Append("a");
        composer.AppendLineBreak();
        composer.AppendLine();
        composer.AppendLine("b");

        Assert.Equal(
            "a +" + NL + "b" + NL,
            composer.ToString()
        );
    }

    [Fact]
    public void AppendAttribute_WithValue_RendersNameAndValue()
    {
        var composer = new AsciiDocComposer();

        composer.AppendAttribute("author", "Jane Doe");

        Assert.Equal(":author: Jane Doe" + NL, composer.ToString());
    }

    [Fact]
    public void AppendAttribute_WithEmptyValue_RendersNameOnly()
    {
        var composer = new AsciiDocComposer();

        composer.AppendAttribute("toc", "");

        Assert.Equal(":toc:" + NL, composer.ToString());
    }

    [Fact]
    public void AppendAttributeReference_RendersBracedName()
    {
        var composer = new AsciiDocComposer();

        composer.Append("Version ").AppendAttributeReference("revnumber");

        Assert.Equal("Version {revnumber}", composer.ToString());
    }

    [Fact]
    public void AppendComment_RendersDoubleSlashLine()
    {
        var composer = new AsciiDocComposer();

        composer.AppendComment("a comment");

        Assert.Equal("// a comment" + NL, composer.ToString());
    }

    [Fact]
    public void AppendPageBreak_RendersTripleAngleLine()
    {
        var composer = new AsciiDocComposer();

        composer.AppendPageBreak();

        Assert.Equal("<<<" + NL, composer.ToString());
    }

    [Fact]
    public void FullDocument_ComprehensiveCoverage_RendersExactOutput()
    {
        var composer = new AsciiDocComposer();

        composer
            .AppendTitle("Sample Document")
            .AppendAttribute("author", "Jane Doe")
            .AppendHeading("Overview", 2)
            .Append("This document has ")
            .AppendBold("bold")
            .Append(", ")
            .AppendItalic("italic")
            .Append(" and ")
            .AppendMonospace("mono")
            .AppendLine(" text.")
            .AppendBulletItem("top item")
            .AppendBulletItem("nested item", 2)
            .AppendNumberedItem("sub step", 2)
            .AppendChecklistItem("done task", true)
            .AppendSourceBlock("var x = 1;", "js")
            .AppendNote("Check the variable above.")
            .AppendBlockquoteLines("Quote line 1", "Quote line 2")
            .AppendQuoteAttribution("Jane Doe")
            .AppendTableStart("2,1")
            .AppendTableHeaderRow("Name", "Value")
            .AppendTableRow("a", "1")
            .AppendTableRow("b", "2")
            .AppendTableEnd()
            .AppendPageBreak()
            .AppendComment("end of sample");

        Assert.Equal(
            "= Sample Document" + NL +
            ":author: Jane Doe" + NL +
            "== Overview" + NL +
            "This document has *bold*, _italic_ and `mono` text." + NL +
            "* top item" + NL +
            "** nested item" + NL +
            ".. sub step" + NL +
            "* [x] done task" + NL +
            "[source,js]" + NL +
            "----" + NL +
            "var x = 1;" + NL +
            "----" + NL +
            "NOTE: Check the variable above." + NL +
            "____" + NL +
            "Quote line 1" + NL +
            "Quote line 2" + NL +
            "____" + NL +
            "-- Jane Doe" + NL +
            "[cols=\"2,1\"]" + NL +
            "|===" + NL +
            "| Name | Value" + NL +
            "| a | 1" + NL +
            "| b | 2" + NL +
            "|===" + NL +
            "<<<" + NL +
            "// end of sample" + NL,
            composer.ToString()
        );
    }
}
