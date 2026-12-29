using TextComposerLib.Text.Linear;
using TextComposerLib.Text.Linear.LineHeader;

namespace TextComposerLib.Tests.Text.Linear;

/// <summary>
/// Validation tests for <see cref="LinearTextComposer"/>: appending, line
/// management, indentation, and line header behavior.
/// </summary>
public class LinearTextComposerTests
{
    private sealed class FixedTextHeader : LtcLineHeader
    {
        private readonly string _text;

        public FixedTextHeader(string text)
        {
            _text = text;
        }

        public override void Reset()
        {
        }

        public override string GetHeaderText()
        {
            return _text;
        }
    }


    [Fact]
    public void Append_Text_GoesToLineBuffer()
    {
        var composer = new LinearTextComposer();

        composer.Append("Hello").Append(" ").Append("World");

        Assert.Equal("Hello World", composer.LineBufferText);
        Assert.Equal(0, composer.StoredLinesCount);
    }

    [Fact]
    public void Append_EmptyText_DoesNothing()
    {
        var composer = new LinearTextComposer();

        composer.Append(string.Empty).Append(string.Empty);

        Assert.Equal(0, composer.LinesCount);
        Assert.Equal(string.Empty, composer.LineBufferText);
    }

    [Fact]
    public void Append_MultiLineText_SplitsIntoLines()
    {
        var composer = new LinearTextComposer();

        composer.Append("a" + Environment.NewLine + "b");

        Assert.Equal(new[] { "a", "b" }, composer.LinesText.ToArray());
        Assert.Equal("b", composer.LineBufferText);
    }

    [Fact]
    public void AppendLine_FlushesBufferIntoLines()
    {
        var composer = new LinearTextComposer();

        composer.Append("a").AppendLine();

        Assert.Equal(1, composer.StoredLinesCount);
        Assert.Equal(string.Empty, composer.LineBufferText);
        Assert.Equal("a" + Environment.NewLine, composer.ToString());
    }

    [Fact]
    public void AppendLine_EmptyBuffer_ProducesPlainEmptyLine()
    {
        //Regression: AppendLine() with an empty pending buffer must produce a plain
        //empty line, not a line filled with line headers and indentation whitespace
        var composer = new LinearTextComposer();
        composer.AddLineHeader(new FixedTextHeader("H"));
        composer.IncreaseIndentation();

        composer.Append("a");
        composer.AppendLine();
        composer.AppendLine();

        Assert.Equal(new[] { "H    a", string.Empty }, composer.LinesText.ToArray());
    }

    [Fact]
    public void AppendLine_EmptyText_ProducesPlainEmptyLine()
    {
        //Regression (same fix): AppendLine(string) with empty text must not
        //emit line headers or indentation
        var composer = new LinearTextComposer();
        composer.AddLineHeader(new FixedTextHeader("H"));
        composer.IncreaseIndentation();

        composer.AppendLine(string.Empty);

        Assert.Equal(new[] { string.Empty }, composer.LinesText.ToArray());
    }

    [Fact]
    public void AppendEmptyLines_AddsFullyEmptyLines()
    {
        var composer = new LinearTextComposer();
        composer.AddLineHeader(new FixedTextHeader("H"));
        composer.IncreaseIndentation();

        composer.Append("a").AppendEmptyLines(2);

        Assert.Equal(new[] { "H    a", string.Empty, string.Empty }, composer.LinesText.ToArray());
        Assert.Equal(3, composer.LinesCount);
    }

    [Fact]
    public void Indentation_Default_IsFourSpaces()
    {
        var composer = new LinearTextComposer();

        composer.IncreaseIndentation().Append("x");

        Assert.Equal("    x", composer.LineBufferText);
        Assert.Equal(1, composer.IndentationLevel);
        Assert.Equal(4, composer.IndentationWidth);
    }

    [Fact]
    public void Indentation_CustomStrings_AreStacked()
    {
        var composer = new LinearTextComposer();

        composer
            .IncreaseIndentation()
            .IncreaseIndentation("--")
            .Append("x");

        Assert.Equal("    --x", composer.LineBufferText);
        Assert.Equal(6, composer.IndentationWidth);

        composer.DecreaseIndentation().AppendAtNewLine().Append("y");

        Assert.Equal("    y", composer.LineBufferText);
    }

    [Fact]
    public void LineHeaders_SeparatorOnlyBetweenHeaders()
    {
        //Regression: the line headers separator used to be appended after the
        //last header too; it must only appear between headers
        var composer = new LinearTextComposer { LineHeadersSeparator = " | " };
        composer.AddLineHeader(new FixedTextHeader("H1"));
        composer.AddLineHeader(new FixedTextHeader("H2"));

        composer.Append("x");

        Assert.Equal("H1 | H2x", composer.LineBufferText);
    }

    [Fact]
    public void LineHeaders_SingleHeader_HasNoSeparator()
    {
        var composer = new LinearTextComposer { LineHeadersSeparator = " | " };
        composer.AddLineHeader(new FixedTextHeader("H"));

        composer.Append("x");

        Assert.Equal("Hx", composer.LineBufferText);
    }

    [Fact]
    public void Trim_RemovesCharactersFromRightOfBuffer()
    {
        var composer = new LinearTextComposer();

        composer.Append("abcdef").Trim(2);

        Assert.Equal("abcd", composer.LineBufferText);
    }

    [Fact]
    public void Clear_RemovesAllText()
    {
        var composer = new LinearTextComposer();
        composer.IncreaseIndentation().AppendLine("a").Append("b");

        composer.Clear();

        Assert.Equal(0, composer.LinesCount);
        Assert.Equal(0, composer.IndentationLevel);
        Assert.Equal(string.Empty, composer.CurrentText);
    }

    [Fact]
    public void ToString_ClearOnReadFalse_KeepsContent()
    {
        var composer = new LinearTextComposer();
        composer.AppendLine("a");

        var first = composer.ToString();
        var second = composer.ToString();

        Assert.Equal(first, second);
        Assert.Equal("a" + Environment.NewLine, first);
    }

    [Fact]
    public void ToString_ClearOnReadTrue_ClearsContent()
    {
        var composer = new LinearTextComposer { ClearOnRead = true };
        composer.AppendLine("a");

        var first = composer.ToString();

        Assert.Equal("a" + Environment.NewLine, first);
        Assert.Equal(string.Empty, composer.ToString());
    }

    [Fact]
    public void ToString_EmptyComposer_ReturnsEmptyString()
    {
        Assert.Equal(string.Empty, new LinearTextComposer().ToString());
    }
}
