using TextComposerLib.Text.Linear;

namespace TextComposerLib.Text.Markdown;

/// <summary>
/// A linear text composer with fluent helpers for appending Markdown markup elements
/// (headers, emphasis, links, code blocks, rules, etc.) to the composed document
/// </summary>
public class MarkdownComposer :
    LinearTextComposer
{
    /// <summary>
    /// Append a Markdown ATX header of the given level at a new line
    /// </summary>
    /// <param name="text">The header text</param>
    /// <param name="level">The header level in the 1..6 range</param>
    /// <returns>This composer</returns>
    public MarkdownComposer AppendHeader(string text, int level = 1)
    {
        AppendAtNewLine(text.ToMarkdownHeader(level));

        return this;
    }

    /// <summary>
    /// Append a Markdown setext (underlined) header at a new line
    /// </summary>
    /// <param name="text">The header text</param>
    /// <param name="level">The header level (1 or 2)</param>
    /// <returns>This composer</returns>
    public MarkdownComposer AppendUnderlinedHeader(string text, int level = 1)
    {
        AppendAtNewLine(text.ToMarkdownUnderlinedHeader(level));

        return this;
    }

    /// <summary>
    /// Append the given text wrapped with Markdown emphasis markers ('_' or '*')
    /// </summary>
    /// <param name="text">The text to emphasize</param>
    /// <param name="asterisks">Use '*' instead of '_' as the marker</param>
    /// <returns>This composer</returns>
    public MarkdownComposer AppendEmphasis(string text, bool asterisks = false)
    {
        Append(text.ToMarkdownEmphasis(asterisks));

        return this;
    }

    /// <summary>
    /// Append the given text wrapped with Markdown strong emphasis markers ('__' or '**')
    /// </summary>
    /// <param name="text">The text to strongly emphasize</param>
    /// <param name="asterisks">Use '**' instead of '__' as the marker</param>
    /// <returns>This composer</returns>
    public MarkdownComposer AppendStrongEmphasis(string text, bool asterisks = false)
    {
        Append(text.ToMarkdownStrongEmphasis(asterisks));

        return this;
    }

    /// <summary>
    /// Append the given text wrapped with Markdown strikethrough markers
    /// </summary>
    /// <param name="text">The text to strike through</param>
    /// <returns>This composer</returns>
    public MarkdownComposer AppendStrikethrough(string text)
    {
        Append(text.ToMarkdownStrikethrough());

        return this;
    }

    /// <summary>
    /// Append a Markdown inline link like [text](url "title")
    /// </summary>
    /// <param name="text">The link text</param>
    /// <param name="url">The link URL</param>
    /// <param name="title">An optional link title</param>
    /// <returns>This composer</returns>
    public MarkdownComposer AppendInlineLink(string text, string url, string title = "")
    {
        Append(text.ToMarkdownInlineLink(url, title));

        return this;
    }

    /// <summary>
    /// Append a Markdown inline image like ![text](url "title")
    /// </summary>
    /// <param name="text">The image alt text</param>
    /// <param name="url">The image URL</param>
    /// <param name="title">An optional image title</param>
    /// <returns>This composer</returns>
    public MarkdownComposer AppendInlineImage(string text, string url, string title = "")
    {
        Append(text.ToMarkdownInlineImage(url, title));

        return this;
    }

    /// <summary>
    /// Append a Markdown reference link like [text][refText]
    /// </summary>
    /// <param name="text">The link text</param>
    /// <param name="refText">The link reference label</param>
    /// <returns>This composer</returns>
    public MarkdownComposer AppendReferenceLink(string text, string refText)
    {
        Append(text.ToMarkdownReferenceLink(refText));

        return this;
    }

    /// <summary>
    /// Append a Markdown numeric reference link like [text][1]
    /// </summary>
    /// <param name="text">The link text</param>
    /// <param name="refNumber">The link reference number</param>
    /// <returns>This composer</returns>
    public MarkdownComposer AppendReferenceLink(string text, int refNumber)
    {
        Append(text.ToMarkdownReferenceLink(refNumber));

        return this;
    }

    /// <summary>
    /// Append a Markdown reference image like ![text][refText]
    /// </summary>
    /// <param name="text">The image alt text</param>
    /// <param name="refText">The image reference label</param>
    /// <returns>This composer</returns>
    public MarkdownComposer AppendReferenceImage(string text, string refText)
    {
        Append(text.ToMarkdownReferenceImage(refText));

        return this;
    }

    /// <summary>
    /// Append a Markdown numeric reference image like ![text][1]
    /// </summary>
    /// <param name="text">The image alt text</param>
    /// <param name="refNumber">The image reference number</param>
    /// <returns>This composer</returns>
    public MarkdownComposer AppendReferenceImage(string text, int refNumber)
    {
        Append(text.ToMarkdownReferenceImage(refNumber));

        return this;
    }

    /// <summary>
    /// Append a Markdown reference shortcut link like [refText]
    /// </summary>
    /// <param name="refText">The link reference label</param>
    /// <returns>This composer</returns>
    public MarkdownComposer AppendReferenceLink(string refText)
    {
        Append(refText.ToMarkdownReferenceLink());

        return this;
    }

    /// <summary>
    /// Append a Markdown auto-link wrapping the URL in angle brackets like &lt;url&gt;
    /// </summary>
    /// <param name="url">The URL to append</param>
    /// <returns>This composer</returns>
    public MarkdownComposer AppendUrl(string url)
    {
        Append(url.ToMarkdownUrl());

        return this;
    }

    /// <summary>
    /// Append a Markdown link reference definition like [refText]: url "title" as a full line at a new line
    /// </summary>
    /// <param name="refText">The reference label</param>
    /// <param name="url">The referenced URL</param>
    /// <param name="title">An optional reference title</param>
    /// <returns>This composer</returns>
    public MarkdownComposer AppendReference(string refText, string url, string title = "")
    {
        AppendLineAtNewLine(refText.ToMarkdownReference(url));

        return this;
    }

    /// <summary>
    /// Append the given text wrapped with Markdown inline code backticks
    /// </summary>
    /// <param name="codeText">The code text</param>
    /// <param name="addSpaces">Pad the code with spaces inside the backticks</param>
    /// <returns>This composer</returns>
    public MarkdownComposer AppendInlineCode(string codeText, bool addSpaces = false)
    {
        Append(codeText.ToMarkdownInlineCode(addSpaces));

        return this;
    }

    /// <summary>
    /// Append a Markdown fenced code block with an optional language name
    /// </summary>
    /// <param name="codeText">The code text</param>
    /// <param name="langName">An optional language name for syntax highlighting</param>
    /// <returns>This composer</returns>
    public MarkdownComposer AppendBlockCode(string codeText, string langName = "")
    {
        Append(codeText.ToMarkdownBlockCode(langName));

        return this;
    }

    /// <summary>
    /// Append a Markdown blockquote line prefixed with "> "
    /// </summary>
    /// <param name="text">The quoted text</param>
    /// <returns>This composer</returns>
    public MarkdownComposer AppendBlockquote(string text)
    {
        Append(text.ToMarkdownBlockquote());

        return this;
    }

    /// <summary>
    /// Append a multi-line Markdown blockquote as full lines at a new line: each line is
    /// prefixed with "&gt; " and empty lines render as just "&gt;"
    /// </summary>
    /// <param name="lines">The quoted text lines</param>
    /// <returns>This composer</returns>
    public MarkdownComposer AppendBlockquoteLines(params string[] lines)
    {
        if (lines is null || lines.Length == 0) return this;

        foreach (var line in lines)
            AppendLineAtNewLine(string.IsNullOrEmpty(line) ? ">" : "> " + line);

        return this;
    }

    /// <summary>
    /// Append a nested Markdown blockquote line with the given nesting level, like "&gt;&gt; text" at level 2
    /// </summary>
    /// <param name="text">The quoted text</param>
    /// <param name="level">The nesting level of the blockquote in the 1..6 range</param>
    /// <returns>This composer</returns>
    public MarkdownComposer AppendNestedBlockquote(string text, int level = 1)
    {
        Append(text.ToMarkdownBlockquote(level));

        return this;
    }

    /// <summary>
    /// Append a Markdown horizontal rule of '-' characters as a full line at a new line
    /// </summary>
    /// <param name="n">The number of rule characters (values below 3 are raised to 3)</param>
    /// <returns>This composer</returns>
    public MarkdownComposer AppendHorizontalRule(int n = 3)
    {
        AppendLineAtNewLine(MarkdownUtils.ToMarkdownHorizontalRule(n));

        return this;
    }

    /// <summary>
    /// Append a Markdown horizontal rule of '-' characters as a full line at a new line
    /// </summary>
    /// <param name="n">The number of rule characters (values below 3 are raised to 3)</param>
    /// <returns>This composer</returns>
    public MarkdownComposer AppendHorizontalRule_Hyphens(int n = 3)
    {
        AppendLineAtNewLine(MarkdownUtils.ToMarkdownHorizontalRule_Hyphens(n));

        return this;
    }

    /// <summary>
    /// Append a Markdown horizontal rule of '*' characters as a full line at a new line
    /// </summary>
    /// <param name="n">The number of rule characters (values below 3 are raised to 3)</param>
    /// <returns>This composer</returns>
    public MarkdownComposer AppendHorizontalRule_Asterisks(int n = 3)
    {
        AppendLineAtNewLine(MarkdownUtils.ToMarkdownHorizontalRule_Asterisks(n));

        return this;
    }

    /// <summary>
    /// Append a Markdown horizontal rule of '_' characters as a full line at a new line
    /// </summary>
    /// <param name="n">The number of rule characters (values below 3 are raised to 3)</param>
    /// <returns>This composer</returns>
    public MarkdownComposer AppendHorizontalRule_Underscores(int n = 3)
    {
        AppendLineAtNewLine(MarkdownUtils.ToMarkdownHorizontalRule_Underscores(n));

        return this;
    }

    /// <summary>
    /// Append a Markdown bullet list item at a new line, with nesting level support
    /// </summary>
    /// <param name="text">The item text</param>
    /// <param name="level">The nesting level of the item in the 1..6 range</param>
    /// <returns>This composer</returns>
    public MarkdownComposer AppendBulletItem(string text, int level = 1)
    {
        AppendLineAtNewLine(text.ToMarkdownBulletItem(level));

        return this;
    }

    /// <summary>
    /// Append a Markdown ordered list item at a new line, with numbering and nesting level support
    /// </summary>
    /// <param name="text">The item text</param>
    /// <param name="number">The item number rendered before the dot</param>
    /// <param name="level">The nesting level of the item in the 1..6 range</param>
    /// <returns>This composer</returns>
    public MarkdownComposer AppendOrderedItem(string text, int number = 1, int level = 1)
    {
        AppendLineAtNewLine(text.ToMarkdownOrderedItem(number, level));

        return this;
    }

    /// <summary>
    /// Append a GFM task list item at a new line, with completion state and nesting level support
    /// </summary>
    /// <param name="text">The item text</param>
    /// <param name="isCompleted">Render the checked "[x]" marker instead of the unchecked "[ ]" marker</param>
    /// <param name="level">The nesting level of the item in the 1..6 range</param>
    /// <returns>This composer</returns>
    public MarkdownComposer AppendTaskItem(string text, bool isCompleted = false, int level = 1)
    {
        AppendLineAtNewLine(text.ToMarkdownTaskItem(isCompleted, level));

        return this;
    }

    /// <summary>
    /// Append a Markdown hard line break marker (two trailing spaces) at the end of the
    /// current line WITHOUT a new line; the caller adds the new line
    /// </summary>
    /// <returns>This composer</returns>
    public MarkdownComposer AppendLineBreak()
    {
        Append(MarkdownUtils.ToMarkdownLineBreak());

        return this;
    }

    /// <summary>
    /// Append a Markdown footnote reference like [^label]
    /// </summary>
    /// <param name="label">The footnote label</param>
    /// <returns>This composer</returns>
    public MarkdownComposer AppendFootnoteReference(string label)
    {
        Append(label.ToMarkdownFootnoteReference());

        return this;
    }

    /// <summary>
    /// Append a Markdown footnote definition like [^label]: text as a full line at a new line
    /// </summary>
    /// <param name="label">The footnote label</param>
    /// <param name="text">The footnote text</param>
    /// <returns>This composer</returns>
    public MarkdownComposer AppendFootnote(string label, string text)
    {
        AppendLineAtNewLine(label.ToMarkdownFootnote(text));

        return this;
    }

    /// <summary>
    /// Append the given text with its Markdown special characters backslash-escaped so it renders literally
    /// </summary>
    /// <param name="text">The text to escape and append</param>
    /// <returns>This composer</returns>
    public MarkdownComposer AppendEscaped(string text)
    {
        Append(text.ToMarkdownEscaped());

        return this;
    }
}