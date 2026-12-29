using TextComposerLib.Text;
using TextComposerLib.Text.AsciiDoc;
using TextComposerLib.Text.Columns;
using TextComposerLib.Text.Linear;
using TextComposerLib.Text.Markdown;
using TextComposerLib.Text.Parametric;
using TextComposerLib.Text.Structured;

namespace TextComposerLib.Tests.Text;

/// <summary>
/// Validation tests for the common <see cref="ITextComposer"/> interface: calling
/// GenerateText through the interface is non-destructive and ClearText resets the
/// composer, for every implementing composer.
/// </summary>
public class ITextComposerTests
{
    [Fact]
    public void LinearTextComposer_GenerateTextIsNonDestructive()
    {
        var linear = new LinearTextComposer();

        linear.Append("line 1").AppendLine().Append("line 2");

        ITextComposer composer = linear;

        var text1 = composer.GenerateText();
        var text2 = composer.GenerateText();

        Assert.Equal("line 1" + Environment.NewLine + "line 2", text1);
        Assert.Equal(text1, text2);
    }

    [Fact]
    public void LinearTextComposer_GenerateTextDoesNotClearEvenWithClearOnRead()
    {
        //ToString() honors ClearOnRead and clears the composer; GenerateText()
        //through the interface must never clear it
        var linear = new LinearTextComposer { ClearOnRead = true };

        linear.Append("text");

        ITextComposer composer = linear;

        Assert.Equal("text", composer.GenerateText());
        Assert.Equal("text", composer.GenerateText());

        composer.ClearText();

        Assert.Equal(string.Empty, composer.GenerateText());
    }

    [Fact]
    public void LinearTextComposer_ClearText_EmptiesTheComposer()
    {
        var linear = new LinearTextComposer();

        linear.Append("some text");

        ITextComposer composer = linear;

        composer.ClearText();

        Assert.Equal(string.Empty, composer.GenerateText());
    }

    [Fact]
    public void MarkdownComposer_InheritsInterfaceFromLinearComposer()
    {
        var markdown = new MarkdownComposer();

        markdown.AppendHeader("Title", 1).Append("body");

        ITextComposer composer = markdown;

        var text1 = composer.GenerateText();
        var text2 = composer.GenerateText();

        Assert.Equal("# Title" + Environment.NewLine + "body", text1);
        Assert.Equal(text1, text2);

        composer.ClearText();

        Assert.Equal(string.Empty, composer.GenerateText());
    }

    [Fact]
    public void AsciiDocComposer_InheritsInterfaceFromLinearComposer()
    {
        var asciiDoc = new AsciiDocComposer();

        asciiDoc.AppendTitle("Doc");

        ITextComposer composer = asciiDoc;

        var text1 = composer.GenerateText();
        var text2 = composer.GenerateText();

        Assert.Equal("= Doc" + Environment.NewLine, text1);
        Assert.Equal(text1, text2);

        composer.ClearText();

        Assert.Equal(string.Empty, composer.GenerateText());
    }

    [Fact]
    public void ListTextComposer_ThroughInterface()
    {
        ITextComposer composer = new ListTextComposer(", ") { "a", "b", "c" };

        var text1 = composer.GenerateText();
        var text2 = composer.GenerateText();

        Assert.Equal("a, b, c", text1);
        Assert.Equal(text1, text2);

        composer.ClearText();

        Assert.Equal(string.Empty, composer.GenerateText());
    }

    [Fact]
    public void StackTextComposer_ThroughInterface()
    {
        ITextComposer composer = new StackTextComposer(", ");
        ((StackTextComposer)composer).Push("a").Push("b");

        var text1 = composer.GenerateText();
        var text2 = composer.GenerateText();

        //A stack enumerates last-in-first-out
        Assert.Equal("b, a", text1);
        Assert.Equal(text1, text2);

        composer.ClearText();

        Assert.Equal(string.Empty, composer.GenerateText());
    }

    [Fact]
    public void QueueTextComposer_ThroughInterface()
    {
        ITextComposer composer = new QueueTextComposer(", ");
        ((QueueTextComposer)composer).Enqueue("a").Enqueue("b");

        var text1 = composer.GenerateText();
        var text2 = composer.GenerateText();

        Assert.Equal("a, b", text1);
        Assert.Equal(text1, text2);

        composer.ClearText();

        Assert.Equal(string.Empty, composer.GenerateText());
    }

    [Fact]
    public void PriorityQueueTextComposer_ThroughInterface()
    {
        ITextComposer composer = new PriorityQueueTextComposer<int>(", ");
        ((PriorityQueueTextComposer<int>)composer).Enqueue(1, "a").Enqueue(0, "b");

        var text1 = composer.GenerateText();
        var text2 = composer.GenerateText();

        //Items are rendered in priority order without consuming the queue
        Assert.Equal("b, a", text1);
        Assert.Equal(text1, text2);

        composer.ClearText();

        Assert.Equal(string.Empty, composer.GenerateText());
    }

    [Fact]
    public void DictionaryTextComposer_ThroughInterface()
    {
        ITextComposer composer = new DictionaryTextComposer(", ");
        ((DictionaryTextComposer)composer).Add("x", "1");
        ((DictionaryTextComposer)composer).Add("y", "2");

        var text1 = composer.GenerateText();
        var text2 = composer.GenerateText();

        Assert.Equal("x1, y2", text1);
        Assert.Equal(text1, text2);

        composer.ClearText();

        Assert.Equal(string.Empty, composer.GenerateText());
    }

    [Fact]
    public void SequenceTextComposer_ThroughInterface()
    {
        ITextComposer composer = new SequenceTextComposer(", ");
        ((SequenceTextComposer)composer).Append("a", "b");

        var text1 = composer.GenerateText();
        var text2 = composer.GenerateText();

        Assert.Equal("a, b", text1);
        Assert.Equal(text1, text2);

        composer.ClearText();

        Assert.Equal(string.Empty, composer.GenerateText());
    }

    [Fact]
    public void TextColumnsComposer_ThroughInterface()
    {
        ITextComposer composer = new TextColumnsComposer(1);
        ((TextColumnsComposer)composer)[0, 0] = "x";

        var text1 = composer.GenerateText();
        var text2 = composer.GenerateText();

        Assert.Equal("x", text1);
        Assert.Equal(text1, text2);

        composer.ClearText();

        Assert.Equal(string.Empty, composer.GenerateText());
    }

    [Fact]
    public void ParametricTextComposer_ThroughInterface()
    {
        ITextComposer composer = new ParametricTextComposer("Hello #name#!");
        ((ParametricTextComposer)composer)["name"] = "world";

        var text1 = composer.GenerateText();
        var text2 = composer.GenerateText();

        Assert.Equal("Hello world!", text1);
        Assert.Equal(text1, text2);

        composer.ClearText();

        //ClearText clears the parameter bindings but keeps the template text;
        //generation then substitutes empty strings for the unbound parameters
        Assert.Equal("Hello !", composer.GenerateText());
    }
}
