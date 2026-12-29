using TextComposerLib.Text.Markdown;

namespace TextComposerLib.Tests.Text;

/// <summary>
/// Validation tests for <see cref="MarkdownComposer"/>: exact-output checks for the
/// list-item, task-item, blockquote, footnote, hard line break, and escaping append methods.
/// </summary>
public class MarkdownComposerTests
{
    [Fact]
    public void AppendBulletItem_RendersBulletItemsWithNesting()
    {
        var composer = new MarkdownComposer();

        composer.AppendBulletItem("First item");
        composer.AppendBulletItem("Nested item", 2);

        Assert.Equal(
            "- First item" + Environment.NewLine + "  - Nested item" + Environment.NewLine,
            composer.ToString()
        );
    }

    [Fact]
    public void AppendOrderedItem_RendersOrderedItemsWithNumberAndNesting()
    {
        var composer = new MarkdownComposer();

        composer.AppendOrderedItem("First item");
        composer.AppendOrderedItem("Second item", 2);
        composer.AppendOrderedItem("Nested item", 1, 2);

        Assert.Equal(
            "1. First item" + Environment.NewLine +
            "2. Second item" + Environment.NewLine +
            "   1. Nested item" + Environment.NewLine,
            composer.ToString()
        );
    }

    [Fact]
    public void AppendTaskItem_RendersDoneAndPendingTasks()
    {
        var composer = new MarkdownComposer();

        composer.AppendTaskItem("Done task", true);
        composer.AppendTaskItem("Pending task");

        Assert.Equal(
            "- [x] Done task" + Environment.NewLine + "- [ ] Pending task" + Environment.NewLine,
            composer.ToString()
        );
    }

    [Fact]
    public void AppendBlockquoteLines_RendersEachLineWithQuotePrefix()
    {
        var composer = new MarkdownComposer();

        composer.AppendBlockquoteLines("First line.", "", "Second line.");

        Assert.Equal(
            "> First line." + Environment.NewLine +
            ">" + Environment.NewLine +
            "> Second line." + Environment.NewLine,
            composer.ToString()
        );
    }

    [Fact]
    public void AppendBlockquoteLines_EmptyOrNullArray_IsNoOp()
    {
        var composer = new MarkdownComposer();

        composer.AppendBlockquoteLines();
        composer.AppendBlockquoteLines(null!);

        Assert.Equal(string.Empty, composer.ToString());
    }

    [Fact]
    public void AppendBlockquote_SingleLine_IsUnchanged()
    {
        var composer = new MarkdownComposer();

        composer.AppendBlockquote("quoted text");

        Assert.Equal("> quoted text" + Environment.NewLine, composer.ToString());
    }

    [Fact]
    public void AppendNestedBlockquote_Level2_RendersDoublePrefix()
    {
        var composer = new MarkdownComposer();

        composer.AppendNestedBlockquote("quoted text", 2);

        Assert.Equal(">> quoted text" + Environment.NewLine, composer.ToString());
    }

    [Fact]
    public void AppendLineBreak_AppendsTwoTrailingSpacesWithoutNewLine()
    {
        var composer = new MarkdownComposer();

        composer.Append("a");
        composer.AppendLineBreak();

        Assert.Equal("a  ", composer.ToString());
    }

    [Fact]
    public void AppendLineBreak_ProducesHardLineBreakBeforeNextLine()
    {
        var composer = new MarkdownComposer();

        composer.Append("a");
        composer.AppendLineBreak();
        composer.AppendLine();
        composer.AppendLine("b");

        Assert.Equal(
            "a  " + Environment.NewLine + "b" + Environment.NewLine,
            composer.ToString()
        );
    }

    [Fact]
    public void AppendFootnoteReference_AppendsReferenceInline()
    {
        var composer = new MarkdownComposer();

        composer.Append("See");
        composer.AppendFootnoteReference("1");

        Assert.Equal("See[^1]", composer.ToString());
    }

    [Fact]
    public void AppendFootnote_AppendsDefinitionAsFullLine()
    {
        var composer = new MarkdownComposer();

        composer.AppendFootnote("1", "The footnote text.");

        Assert.Equal(
            "[^1]: The footnote text." + Environment.NewLine,
            composer.ToString()
        );
    }

    [Fact]
    public void AppendEscaped_EscapesMarkdownSpecialCharacters()
    {
        var composer = new MarkdownComposer();

        composer.AppendEscaped("a_b *c* |d|");

        Assert.Equal("a\\_b \\*c\\* \\|d\\|", composer.ToString());
    }

    [Fact]
    public void AppendFullDocument_RendersExpectedMarkdown()
    {
        var composer = new MarkdownComposer();

        composer.AppendHeader("Sample Document", 1);

        composer.Append("This is ");
        composer.AppendEmphasis("important");
        composer.Append(" text with ");
        composer.AppendInlineCode("inline code");
        composer.AppendLine(".");

        composer.AppendLine();

        composer.AppendBulletItem("First item");
        composer.AppendBulletItem("Nested item", 2);
        composer.AppendTaskItem("Done task", true);
        composer.AppendTaskItem("Pending task");

        composer.AppendLine();

        composer.AppendBlockCode("var x = 1;", "csharp");

        composer.AppendLineAtNewLine();

        composer.AppendBlockquoteLines("Quoted line one.", "", "Quoted line two.");

        composer.AppendLine();

        var table = new[,] { { "Name", "Value" }, { "alpha", "1" }, { "beta", "2" } }.ToMarkdownTable();
        composer.Append(table.ToString());

        composer.AppendLine();

        composer.Append("A footnote reference");
        composer.AppendFootnoteReference("1");
        composer.AppendLine(".");

        composer.AppendFootnote("1", "The footnote definition text.");

        var expected = string.Join(Environment.NewLine, new[]
        {
            "# Sample Document",
            "This is _important_ text with `inline code`.",
            "",
            "- First item",
            "  - Nested item",
            "- [x] Done task",
            "- [ ] Pending task",
            "",
            "```csharp",
            "var x = 1;",
            "```",
            "",
            "> Quoted line one.",
            ">",
            "> Quoted line two.",
            "",
            "|     |     |",
            "|:---:|:---:|",
            "|Name |Value|",
            "|alpha|1    |",
            "|beta |2    |",
            "",
            "A footnote reference[^1].",
            "[^1]: The footnote definition text."
        }) + Environment.NewLine;

        Assert.Equal(expected, composer.ToString());
    }
}
