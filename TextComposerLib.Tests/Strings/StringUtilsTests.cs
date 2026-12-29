using TextComposerLib;

namespace TextComposerLib.Tests.Strings;

/// <summary>
/// Validation tests for StringUtils: C# literal encoding/decoding round-trips,
/// line splitting/counting, substring bounds, repeat, file-name sanitizing, and SHA-256 hashing.
/// </summary>
public class StringUtilsTests
{
    [Fact]
    public void ValueToQuotedLiteral_PlainText()
    {
        Assert.Equal("\"hello\"", "hello".ValueToQuotedLiteral());
        Assert.Equal("\"\"", "".ValueToQuotedLiteral());
        Assert.Equal("\"\"", ((string?)null!).ValueToQuotedLiteral());
    }

    [Fact]
    public void ValueToQuotedLiteral_EscapesQuotesAndBackslashes()
    {
        Assert.Equal("\"a\\\"b\"", "a\"b".ValueToQuotedLiteral());
        Assert.Equal("\"a\\\\b\"", "a\\b".ValueToQuotedLiteral());
    }

    [Fact]
    public void ValueToQuotedLiteral_EscapesTabAndCarriageReturn()
    {
        Assert.Equal("\"a\\tb\"", "a\tb".ValueToQuotedLiteral());
        Assert.Equal("\"a\\rb\"", "a\rb".ValueToQuotedLiteral());
    }

    [Fact]
    public void ValueToQuotedLiteral_EscapesNewline()
    {
        // Regression: '\n' must be emitted as the \n escape sequence.
        Assert.Equal("\"a\\nb\"", "a\nb".ValueToQuotedLiteral());
    }

    [Fact]
    public void ValueToQuotedLiteral_DoesNotEscapeQuestionMark()
    {
        // Regression: '?' is a printable character and must not be emitted as \?.
        Assert.Equal("\"a?b\"", "a?b".ValueToQuotedLiteral());
    }

    [Fact]
    public void ValueToQuotedLiteral_NonAsciiUsesHexEscape()
    {
        Assert.Equal("\"caf\\x00e9\"", "café".ValueToQuotedLiteral());
    }

    [Fact]
    public void ValueToQuotedLiteral_ControlCharUsesHexEscape()
    {
        Assert.Equal("\"\\x0001\"", "\x01".ValueToQuotedLiteral());
    }

    [Fact]
    public void ValueToQuotedLiteral_VerbatimDoublesQuotes()
    {
        Assert.Equal("@\"a\"\"b\"", "a\"b".ValueToQuotedLiteral(true));
    }

    [Fact]
    public void ValueToLiteral_NoQuotes()
    {
        Assert.Equal("a\\nb", "a\nb".ValueToLiteral());
        Assert.Equal("", "".ValueToLiteral());
    }

    [Fact]
    public void LiteralToValue_DecodesEscapes()
    {
        Assert.Equal("a\nb", "a\\nb".LiteralToValue());
        Assert.Equal("a\rb", "a\\rb".LiteralToValue());
        Assert.Equal("a\tb", "a\\tb".LiteralToValue());
        Assert.Equal("a\\b", "a\\\\b".LiteralToValue());
        Assert.Equal("a\"b", "a\\\"b".LiteralToValue());
        Assert.Equal("a\0b", "a\\0b".LiteralToValue());
        Assert.Equal("a?b", "a?b".LiteralToValue());
    }

    [Fact]
    public void LiteralToValue_DecodesHexEscape()
    {
        Assert.Equal("\x01", "\\x1".LiteralToValue());
        Assert.Equal("\x01", "\\x01".LiteralToValue());
        Assert.Equal("café", "caf\\x00e9".LiteralToValue());
    }

    [Fact]
    public void LiteralToValue_DecodesUnicodeEscapes()
    {
        Assert.Equal("é", "\\u00e9".LiteralToValue());
        Assert.Equal("é", "\\U000000e9".LiteralToValue());
    }

    [Fact]
    public void LiteralToValue_InvalidEscapeThrows()
    {
        Assert.Throws<ArgumentException>(() => "a\\qb".LiteralToValue());
        Assert.Throws<ArgumentException>(() => "a\\".LiteralToValue());
    }

    [Fact]
    public void QuoteLiteralToValue_RoundTrips()
    {
        var samples = new[]
        {
            "plain text",
            "with \"quotes\" inside",
            "back\\slash",
            "a\nb",
            "a\rb",
            "a\r\nb",
            "a\tb",
            "a?v",
            "café",
            "ctrl\x01char",
            "nul\0char",
            ""
        };

        foreach (var s in samples)
            Assert.Equal(s, s.ValueToQuotedLiteral().QuoteLiteralToValue());
    }

    [Fact]
    public void QuoteLiteralToValue_VerbatimRoundTrip()
    {
        var s = "a\"b\n\tc";
        Assert.Equal(s, s.ValueToQuotedLiteral(true).QuoteLiteralToValue());
    }

    [Fact]
    public void QuoteLiteralToValue_SingleQuotesAndEmpty()
    {
        Assert.Equal("", "\"\"".QuoteLiteralToValue());
        Assert.Equal("", "@\"\"".QuoteLiteralToValue());
        Assert.Equal("x", "'x'".QuoteLiteralToValue());
        Assert.Equal("ab", "\"ab\"".QuoteLiteralToValue());
    }

    [Fact]
    public void QuoteLiteralToValue_InvalidLiteralThrows()
    {
        Assert.Throws<InvalidOperationException>(() => "abc".QuoteLiteralToValue());
        Assert.Throws<InvalidOperationException>(() => "\"".QuoteLiteralToValue());
    }

    [Fact]
    public void LiteralToCharValue_SingleCharLiteral()
    {
        Assert.Equal('\n', "\\n".LiteralToCharValue());
        Assert.Equal('x', "x".LiteralToCharValue());
        Assert.Throws<ArgumentException>(() => "ab".LiteralToCharValue());
    }

    [Fact]
    public void SplitLines_SplitsOnUnixAndWindowsNewlines()
    {
        Assert.Equal(new[] { "a", "b", "c" }, "a\r\nb\nc".SplitLines());
        Assert.Equal(new[] { "line" }, "line".SplitLines());
        Assert.Equal(new[] { "" }, "".SplitLines());
    }

    [Fact]
    public void LinesCount_CountsNewlineCharacters()
    {
        Assert.Equal(1, "".LinesCount());
        Assert.Equal(1, "a".LinesCount());
        Assert.Equal(2, "a\nb".LinesCount());
        Assert.Equal(3, "a\nb\nc".LinesCount());
        Assert.Equal(2, "a\r\nb".LinesCount());
    }

    [Fact]
    public void RemoveEmptyLines_RemovesBlankLines()
    {
        var input = "a" + Environment.NewLine + Environment.NewLine + "b";
        Assert.Equal("a" + Environment.NewLine + "b", input.RemoveEmptyLines());

        var whitespaceInput = "a" + Environment.NewLine + "   " + Environment.NewLine + "b";
        Assert.Equal("a" + Environment.NewLine + "b", whitespaceInput.RemoveEmptyLines());

        Assert.Equal("", (Environment.NewLine + Environment.NewLine).RemoveEmptyLines());
    }

    [Fact]
    public void RemoveRepeatedEmptyLines_CollapsesRuns()
    {
        var nl = Environment.NewLine;
        // "a", "", "", "b", "", "" collapses to "a", "", "b", ""
        var input = "a" + nl + nl + nl + "b" + nl + nl;
        Assert.Equal("a" + nl + nl + "b" + nl, input.RemoveRepeatedEmptyLines());
    }

    [Fact]
    public void TryGetSubstring_RespectsBounds()
    {
        Assert.Equal("ell", "hello".TryGetSubstring(1, 3));
        Assert.Equal("lo", "hello".TryGetSubstring(3, 10));
        Assert.Equal("llo", "hello".TryGetSubstring(2, 100));
        Assert.Equal("", "hello".TryGetSubstring(10, 2));
        Assert.Equal("", "hello".TryGetSubstring(0, 0));
        Assert.Equal("h", "hello".TryGetSubstring(-2, 3));
    }

    [Fact]
    public void Repeat_RepeatsString()
    {
        Assert.Equal("ababab", "ab".Repeat(3));
        Assert.Equal("ab", "ab".Repeat(1));
        Assert.Equal("", "ab".Repeat(0));
        Assert.Equal("", "ab".Repeat(-1));
    }

    [Fact]
    public void ToValidFileName_ReplacesInvalidCharacters()
    {
        // '/' and '\0' are invalid in file names on all supported platforms.
        Assert.Equal("a_b_c", "a/b\0c".ToValidFileName());
        Assert.Equal("abc.txt", "abc.txt".ToValidFileName());
    }

    [Fact]
    public void ToValidPath_ReplacesInvalidCharacters()
    {
        // The path filter combines path-invalid and file-name-invalid characters,
        // so '/' is replaced on every platform.
        Assert.Equal("a_b", "a\0b".ToValidPath());
        Assert.Equal("dir_file", "dir/file".ToValidPath());
    }

    [Fact]
    public void SingleQuote_And_DoubleQuote_WrapText()
    {
        Assert.Equal("'abc'", "abc".SingleQuote());
        Assert.Equal("''", "".SingleQuote());
        Assert.Equal("\"abc\"", "abc".DoubleQuote());
        Assert.Equal("\"\"", "".DoubleQuote());
        Assert.Equal("\"42\"", 42.DoubleQuote());
        Assert.Equal("\"True\"", true.DoubleQuote());
    }

    [Fact]
    public void GetHashSha256_KnownDigest()
    {
        Assert.Equal(
            "BA7816BF8F01CFEA414140DE5DAE2223B00361A396177A9CB410FF61F20015AD",
            "abc".GetHashSha256()
        );
    }

    [Fact]
    public void GetHashSha256_IsStableAndDiscriminating()
    {
        var h1 = "hello".GetHashSha256();
        var h1Again = "hello".GetHashSha256();
        var h2 = "hellp".GetHashSha256();

        Assert.Equal(64, h1.Length);
        Assert.Equal(h1, h1Again);
        Assert.NotEqual(h1, h2);
    }

    [Fact]
    public void GetHashSha256_UsesGivenEncoding()
    {
        // 'é' is a single byte in Latin-1 and two bytes in UTF-8, so the digests differ.
        var latin1 = "café".GetHashSha256(System.Text.Encoding.Latin1);
        var utf8 = "café".GetHashSha256(System.Text.Encoding.UTF8);

        Assert.NotEqual(latin1, utf8);
        Assert.Equal(64, latin1.Length);
    }

    [Fact]
    public void IsSingleLine_And_IsMultiLine()
    {
        Assert.True("abc".IsSingleLine());
        Assert.False("a\nb".IsSingleLine());
        Assert.True("a\nb".IsMultiLine());
        Assert.True("".IsEmptyOrSingleLine());
        Assert.True("abc".IsEmptyOrSingleLine());
        Assert.False("a\nb".IsEmptyOrSingleLine());
        Assert.True(((string?)null).IsNullOrEmpty());
    }
}
