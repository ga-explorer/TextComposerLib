using System.Diagnostics;
using System.Text;
using TextComposerLib.Text.Markdown.Tables;

namespace TextComposerLib.Text.Markdown;

/// <summary>
/// Extension methods that convert strings and collections into Markdown markup
/// elements like headers, emphasis, links, code blocks, and tables
/// </summary>
public static class MarkdownUtils
{
    /// <summary>
    /// The characters backslash-escaped by <see cref="ToMarkdownEscaped"/>: the backslash
    /// itself followed by the Markdown special characters
    /// </summary>
    private const string MarkdownEscapedChars = "\\`*_{}[]()#+-.!|<>";


    /// <summary>
    /// Convert the given text into a Markdown ATX header line. The level is clamped to the 1..6 range; for example "Title" at level 2 produces "## Title" followed by a new line.
    /// </summary>
    /// <param name="text">The header text</param>
    /// <param name="level">The header level in the 1..6 range</param>
    /// <returns>The Markdown header line ending with a new line</returns>
    public static string ToMarkdownHeader(this string text, int level = 1)
    {
        if (string.IsNullOrEmpty(text)) return "# ";

        if (level < 1)
            level = 1;
        else if (level > 6)
            level = 6;

        return new StringBuilder(text.Length + level)
            .Append("".PadLeft(level, '#'))
            .Append(' ')
            .AppendLine(text)
            .ToString();
    }

    /// <summary>
    /// Convert the given text into a Markdown setext (underlined) header. Level 1 underlines the text with '=' characters and level 2 with '-' characters.
    /// </summary>
    /// <param name="text">The header text</param>
    /// <param name="level">The header level (1 or 2)</param>
    /// <returns>The underlined header text ending with a new line, or an empty string for empty input</returns>
    public static string ToMarkdownUnderlinedHeader(this string text, int level = 1)
    {
        if (string.IsNullOrEmpty(text)) return "";

        if (level < 1)
            level = 1;
        else if (level > 2)
            level = 2;

        return new StringBuilder(text.Length * 2 + 1)
            .AppendLine(text)
            .AppendLine("".PadLeft(text.Length, level == 1 ? '=' : '-'))
            .ToString();
    }

    /// <summary>
    /// Wrap the given text with Markdown emphasis markers ('_' by default, or '*' when asterisks is true). For example "text" becomes "_text_".
    /// </summary>
    /// <param name="text">The text to emphasize</param>
    /// <param name="asterisks">Use '*' instead of '_' as the marker</param>
    /// <returns>The emphasized text, or an empty string for empty input</returns>
    public static string ToMarkdownEmphasis(this string text, bool asterisks = false)
    {
        if (string.IsNullOrEmpty(text)) return "";

        var c = asterisks ? '*' : '_';

        return new StringBuilder(text.Length + 2)
            .Append(c)
            .Append(text)
            .Append(c)
            .ToString();
    }

    /// <summary>
    /// Wrap the given text with Markdown strong emphasis markers ('__' by default, or '**' when asterisks is true). For example "text" becomes "__text__".
    /// </summary>
    /// <param name="text">The text to strongly emphasize</param>
    /// <param name="asterisks">Use '**' instead of '__' as the marker</param>
    /// <returns>The strongly emphasized text, or an empty string for empty input</returns>
    public static string ToMarkdownStrongEmphasis(this string text, bool asterisks = false)
    {
        if (string.IsNullOrEmpty(text)) return "";

        var c = asterisks ? '*' : '_';

        return new StringBuilder(text.Length + 4)
            .Append(c)
            .Append(c)
            .Append(text)
            .Append(c)
            .Append(c)
            .ToString();
    }

    /// <summary>
    /// Wrap the given text with Markdown strikethrough markers. For example "text" becomes "~~text~~".
    /// </summary>
    /// <param name="text">The text to strike through</param>
    /// <returns>The struck-through text, or an empty string for empty input</returns>
    public static string ToMarkdownStrikethrough(this string text)
    {
        if (string.IsNullOrEmpty(text)) return "";

        const char c = '~';

        return new StringBuilder(text.Length + 4)
            .Append(c)
            .Append(c)
            .Append(text)
            .Append(c)
            .Append(c)
            .ToString();
    }

    /// <summary>
    /// Create a Markdown inline link like [text](url "title").
    /// </summary>
    /// <param name="text">The link text</param>
    /// <param name="url">The link URL</param>
    /// <param name="title">An optional link title</param>
    /// <returns>The inline link text, or an empty string for empty text or URL</returns>
    public static string ToMarkdownInlineLink(this string text, string url, string title = "")
    {
        if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(url)) return "";

        var s = new StringBuilder();

        s.Append('[')
            .Append(text)
            .Append(']')
            .Append('(')
            .Append(url);

        if (!string.IsNullOrEmpty(title))
            s.Append(' ').Append(title.DoubleQuote());

        s.Append(')');

        return s.ToString();
    }

    /// <summary>
    /// Create a Markdown inline image like ![text](url "title").
    /// </summary>
    /// <param name="text">The image alt text</param>
    /// <param name="url">The image URL</param>
    /// <param name="title">An optional image title</param>
    /// <returns>The inline image text, or an empty string for empty text or URL</returns>
    public static string ToMarkdownInlineImage(this string text, string url, string title = "")
    {
        if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(url)) return "";

        var s = new StringBuilder();

        s.Append('!')
            .Append('[')
            .Append(text)
            .Append(']')
            .Append('(')
            .Append(url);

        if (!string.IsNullOrEmpty(title))
            s.Append(' ').Append(title.DoubleQuote());

        s.Append(')');

        return s.ToString();
    }

    /// <summary>
    /// Create a Markdown reference link like [text][refText].
    /// </summary>
    /// <param name="text">The link text</param>
    /// <param name="refText">The link reference label</param>
    /// <returns>The reference link text, or an empty string for empty input</returns>
    public static string ToMarkdownReferenceLink(this string text, string refText)
    {
        if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(refText)) return "";

        return new StringBuilder()
            .Append('[')
            .Append(text)
            .Append(']')
            .Append('[')
            .Append(refText)
            .Append(']')
            .ToString();
    }

    /// <summary>
    /// Create a Markdown numeric reference link like [text][1].
    /// </summary>
    /// <param name="text">The link text</param>
    /// <param name="refNumber">The link reference number</param>
    /// <returns>The reference link text, or an empty string for empty input</returns>
    public static string ToMarkdownReferenceLink(this string text, int refNumber)
    {
        if (string.IsNullOrEmpty(text)) return "";

        return new StringBuilder()
            .Append('[')
            .Append(text)
            .Append(']')
            .Append('[')
            .Append(refNumber)
            .Append(']')
            .ToString();
    }

    /// <summary>
    /// Create a Markdown reference shortcut link like [refText].
    /// </summary>
    /// <param name="refText">The link reference label</param>
    /// <returns>The reference shortcut link text, or an empty string for empty input</returns>
    public static string ToMarkdownReferenceLink(this string refText)
    {
        if (string.IsNullOrEmpty(refText)) return "";

        return new StringBuilder()
            .Append('[')
            .Append(refText)
            .Append(']')
            .ToString();
    }

    /// <summary>
    /// Create a Markdown reference image like ![text][refText].
    /// </summary>
    /// <param name="text">The image alt text</param>
    /// <param name="refText">The image reference label</param>
    /// <returns>The reference image text, or an empty string for empty input</returns>
    public static string ToMarkdownReferenceImage(this string text, string refText)
    {
        if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(refText)) return "";

        return new StringBuilder()
            .Append('!')
            .Append('[')
            .Append(text)
            .Append(']')
            .Append('[')
            .Append(refText)
            .Append(']')
            .ToString();
    }

    /// <summary>
    /// Create a Markdown numeric reference image like ![text][1].
    /// </summary>
    /// <param name="text">The image alt text</param>
    /// <param name="refNumber">The image reference number</param>
    /// <returns>The reference image text, or an empty string for empty input</returns>
    public static string ToMarkdownReferenceImage(this string text, int refNumber)
    {
        if (string.IsNullOrEmpty(text)) return "";

        return new StringBuilder()
            .Append('!')
            .Append('[')
            .Append(text)
            .Append(']')
            .Append('[')
            .Append(refNumber)
            .Append(']')
            .ToString();
    }

    /// <summary>
    /// Create a Markdown auto-link wrapping the URL in angle brackets like &lt;url&gt;.
    /// </summary>
    /// <param name="url">The URL to wrap</param>
    /// <returns>The wrapped URL, or an empty string for empty input</returns>
    public static string ToMarkdownUrl(this string url)
    {
        if (string.IsNullOrEmpty(url)) return "";

        return new StringBuilder()
            .Append('<')
            .Append(url)
            .Append('>')
            .ToString();
    }

    /// <summary>
    /// Create a Markdown link reference definition like [refText]: url "title".
    /// </summary>
    /// <param name="refText">The reference label</param>
    /// <param name="url">The referenced URL</param>
    /// <param name="title">An optional reference title</param>
    /// <returns>The reference definition text, or an empty string for empty input</returns>
    public static string ToMarkdownReference(this string refText, string url, string title = "")
    {
        if (string.IsNullOrEmpty(refText) || string.IsNullOrEmpty(url)) return "";

        var s = new StringBuilder();

        s.Append('[')
            .Append(refText)
            .Append(']')
            .Append(':')
            .Append(' ')
            .Append(url);

        if (!string.IsNullOrEmpty(title))
            s.Append(' ').Append(title.DoubleQuote());

        return s.ToString();
    }

    /// <summary>
    /// Wrap the given text with Markdown inline code backticks, optionally padded with spaces like ` code `.
    /// </summary>
    /// <param name="codeText">The code text</param>
    /// <param name="addSpaces">Pad the code with spaces inside the backticks</param>
    /// <returns>The inline code text, or an empty string for empty input</returns>
    public static string ToMarkdownInlineCode(this string codeText, bool addSpaces = false)
    {
        if (string.IsNullOrEmpty(codeText)) return "";

        return new StringBuilder(codeText.Length + 2)
            .Append(addSpaces ? " `" : "`")
            .Append(codeText)
            .Append(addSpaces ? "` " : "`")
            .ToString();
    }

    /// <summary>
    /// Create a Markdown fenced code block like ```lang ... ```. The code text is placed on its own line between the fences.
    /// </summary>
    /// <param name="codeText">The code text</param>
    /// <param name="langName">An optional language name for syntax highlighting</param>
    /// <returns>The fenced code block, or an empty string for empty input</returns>
    public static string ToMarkdownBlockCode(this string codeText, string langName = "")
    {
        if (string.IsNullOrEmpty(codeText)) return "";

        return new StringBuilder()
            .Append("```")
            .AppendLine(langName)
            .AppendLine(codeText)
            .Append("```")
            .ToString();
    }

    /// <summary>
    /// Create a Markdown blockquote line prefixed with "> ". The level is clamped to the 1..6 range; for example "text" at level 2 produces ">> text" followed by a new line.
    /// </summary>
    /// <param name="text">The quoted text</param>
    /// <param name="level">The nesting level of the blockquote in the 1..6 range</param>
    /// <returns>The blockquote line ending with a new line</returns>
    public static string ToMarkdownBlockquote(this string text, int level = 1)
    {
        if (level < 1)
            level = 1;
        else if (level > 6)
            level = 6;

        if (string.IsNullOrEmpty(text)) return "".PadLeft(level, '>') + " ";

        return new StringBuilder()
            .Append("".PadLeft(level, '>'))
            .Append(' ')
            .AppendLine(text)
            .ToString();
    }

    /// <summary>
    /// Backslash-escape the Markdown special characters of the given text so arbitrary text renders literally. The backslash is escaped first, then each of ` * _ { } [ ] ( ) # + - . ! | &lt; &gt;.
    /// </summary>
    /// <param name="text">The text to escape</param>
    /// <returns>The escaped text, or an empty string for null input</returns>
    public static string ToMarkdownEscaped(this string text)
    {
        if (string.IsNullOrEmpty(text)) return text ?? string.Empty;

        var s = new StringBuilder(text.Length + 8);

        foreach (var c in text)
        {
            //The backslash is handled first like any other special character;
            //no escaped output character is itself special, so a single pass suffices
            if (MarkdownEscapedChars.Contains(c))
                s.Append('\\');

            s.Append(c);
        }

        return s.ToString();
    }

    /// <summary>
    /// Convert the given text into a Markdown bullet list item like "- text". The level is clamped to the 1..6 range and nested levels are indented 2 spaces per level beyond 1.
    /// </summary>
    /// <param name="text">The item text</param>
    /// <param name="level">The nesting level of the item in the 1..6 range</param>
    /// <returns>The Markdown bullet list item</returns>
    public static string ToMarkdownBulletItem(this string text, int level = 1)
    {
        if (level < 1)
            level = 1;
        else if (level > 6)
            level = 6;

        var itemText = text ?? string.Empty;

        return new StringBuilder(itemText.Length + 14)
            .Append("".PadLeft(2 * (level - 1), ' '))
            .Append("- ")
            .Append(itemText)
            .ToString();
    }

    /// <summary>
    /// Convert the given text into a Markdown ordered list item like "1. text". The level is clamped to the 1..6 range and nested levels are indented 3 spaces per level beyond 1.
    /// </summary>
    /// <param name="text">The item text</param>
    /// <param name="number">The item number rendered before the dot</param>
    /// <param name="level">The nesting level of the item in the 1..6 range</param>
    /// <returns>The Markdown ordered list item</returns>
    public static string ToMarkdownOrderedItem(this string text, int number = 1, int level = 1)
    {
        if (level < 1)
            level = 1;
        else if (level > 6)
            level = 6;

        var itemText = text ?? string.Empty;

        return new StringBuilder(itemText.Length + 16)
            .Append("".PadLeft(3 * (level - 1), ' '))
            .Append(number)
            .Append(". ")
            .Append(itemText)
            .ToString();
    }

    /// <summary>
    /// Convert the given text into a GFM task list item like "- [x] text" or "- [ ] text". The level is clamped to the 1..6 range and nested levels are indented 2 spaces per level beyond 1 like bullet items.
    /// </summary>
    /// <param name="text">The item text</param>
    /// <param name="isCompleted">Render the checked "[x]" marker instead of the unchecked "[ ]" marker</param>
    /// <param name="level">The nesting level of the item in the 1..6 range</param>
    /// <returns>The Markdown task list item</returns>
    public static string ToMarkdownTaskItem(this string text, bool isCompleted = false, int level = 1)
    {
        if (level < 1)
            level = 1;
        else if (level > 6)
            level = 6;

        var itemText = text ?? string.Empty;

        return new StringBuilder(itemText.Length + 18)
            .Append("".PadLeft(2 * (level - 1), ' '))
            .Append("- ")
            .Append(isCompleted ? "[x] " : "[ ] ")
            .Append(itemText)
            .ToString();
    }

    /// <summary>
    /// Create a Markdown footnote reference like [^label].
    /// </summary>
    /// <param name="label">The footnote label</param>
    /// <returns>The footnote reference text, or an empty string for empty input</returns>
    public static string ToMarkdownFootnoteReference(this string label)
    {
        if (string.IsNullOrEmpty(label)) return "";

        return new StringBuilder(label.Length + 4)
            .Append("[^")
            .Append(label)
            .Append(']')
            .ToString();
    }

    /// <summary>
    /// Create a Markdown footnote definition line like [^label]: text.
    /// </summary>
    /// <param name="label">The footnote label</param>
    /// <param name="text">The footnote text</param>
    /// <returns>The footnote definition line, or an empty string for an empty label</returns>
    public static string ToMarkdownFootnote(this string label, string text)
    {
        if (string.IsNullOrEmpty(label)) return "";

        var footnoteText = text ?? string.Empty;

        return new StringBuilder(label.Length + footnoteText.Length + 6)
            .Append("[^")
            .Append(label)
            .Append("]: ")
            .Append(footnoteText)
            .ToString();
    }

    /// <summary>
    /// Create a Markdown hard line break marker: exactly two trailing spaces to append at the end of a line (the caller adds the new line).
    /// </summary>
    /// <returns>The two-space hard line break marker</returns>
    public static string ToMarkdownLineBreak()
    {
        return "  ";
    }

    /// <summary>
    /// Create a Markdown horizontal rule of the given number of '-' characters (minimum 3).
    /// </summary>
    /// <param name="n">The number of rule characters (values below 3 are raised to 3)</param>
    /// <returns>The horizontal rule text</returns>
    public static string ToMarkdownHorizontalRule(int n = 3)
    {
        if (n < 3) n = 3;

        return new StringBuilder()
            .Append("".PadLeft(n, '-'))
            .ToString();
    }

    /// <summary>
    /// Create a Markdown horizontal rule of the given number of '-' characters (minimum 3).
    /// </summary>
    /// <param name="n">The number of rule characters (values below 3 are raised to 3)</param>
    /// <returns>The horizontal rule text</returns>
    public static string ToMarkdownHorizontalRule_Hyphens(int n = 3)
    {
        if (n < 3) n = 3;

        return new StringBuilder()
            .Append("".PadLeft(n, '-'))
            .ToString();
    }

    /// <summary>
    /// Create a Markdown horizontal rule of the given number of '*' characters (minimum 3).
    /// </summary>
    /// <param name="n">The number of rule characters (values below 3 are raised to 3)</param>
    /// <returns>The horizontal rule text</returns>
    public static string ToMarkdownHorizontalRule_Asterisks(int n = 3)
    {
        if (n < 3) n = 3;

        return new StringBuilder()
            .Append("".PadLeft(n, '*'))
            .ToString();
    }

    /// <summary>
    /// Create a Markdown horizontal rule of the given number of '_' characters (minimum 3).
    /// </summary>
    /// <param name="n">The number of rule characters (values below 3 are raised to 3)</param>
    /// <returns>The horizontal rule text</returns>
    public static string ToMarkdownHorizontalRule_Underscores(int n = 3)
    {
        if (n < 3) n = 3;

        return new StringBuilder()
            .Append("".PadLeft(n, '_'))
            .ToString();
    }

    /// <summary>
    /// Create a Markdown table from a 2D array of items: one column per array column (named "0", "1", ...) and one row per array row, using all rows and columns of the array.
    /// </summary>
    /// <param name="items">The 2D array of items (first index is the row, second is the column)</param>
    /// <returns>The created Markdown table</returns>
    public static MarkdownTable ToMarkdownTable<T>(this T[,] items)
    {
        var rowCount = items.GetLength(0);
        var colCount = items.GetLength(1);
        var table = new MarkdownTable();

        for (var c = 0; c < colCount; c++)
        {
            var column = table.AddColumn(c.ToString());

            for (var r = 0; r < rowCount; r++)
                column.Add(items[r, c]?.ToString() ?? string.Empty);
        }

        return table;
    }

    /// <summary>
    /// Create a single-column Markdown table from the given items; the column is named "0" and contains all items in order.
    /// </summary>
    /// <param name="items">The items of the single column</param>
    /// <returns>The created Markdown table</returns>
    public static MarkdownTable ToMarkdownTable<T>(params T[] items)
    {
        var rowCount = items.Length;
        var table = new MarkdownTable();

        var column = table.AddColumn("0");

        for (var r = 0; r < rowCount; r++)
            column.Add(items[r]?.ToString() ?? string.Empty);

        return table;
    }

    /// <summary>
    /// Create a Markdown table from the given items. When useAsColumnTitles is true each item becomes the title of its own column (one column per item, no data rows); otherwise all items are placed as rows of a single column named "0".
    /// </summary>
    /// <param name="items">The items to put in the table</param>
    /// <param name="useAsColumnTitles">Use the items as column titles instead of table rows</param>
    /// <returns>The created Markdown table</returns>
    public static MarkdownTable ToMarkdownTable<T>(this IEnumerable<T> items, bool useAsColumnTitles)
    {
        var table = new MarkdownTable();
        var itemsText = items.Select(r => r?.ToString() ?? string.Empty).ToArray();

        if (useAsColumnTitles)
        {
            //Each item is used as the title of its own column with no data rows
            var c = 0;
            foreach (var item in itemsText)
                table.AddColumn((c++).ToString(), item);

            return table;
        }

        var column = table.AddColumn("0");
        column.AddRange(itemsText);

        return table;
    }

    /// <summary>
    /// Create a Markdown table with one column per given header where each cell is produced by applying the corresponding mapping function to each row item.
    /// </summary>
    /// <param name="rowItems">The items of the table rows</param>
    /// <param name="columnHeaders">The headers (titles) of the columns</param>
    /// <param name="mappingFunctions">One text mapping function per column</param>
    /// <returns>The created Markdown table</returns>
    public static MarkdownTable MapToMarkdownTable<T>(this IReadOnlyList<T> rowItems, IReadOnlyList<string> columnHeaders, IReadOnlyList<Func<T, string>> mappingFunctions)
    {
        Debug.Assert(
            columnHeaders.Count == mappingFunctions.Count
        );

        var table = new MarkdownTable();

        var rowCount = rowItems.Count;
        var colCount = Math.Min(columnHeaders.Count, mappingFunctions.Count);

        for (var j = 0; j < colCount; j++)
        {
            var colHeader = columnHeaders[j];
            var mappingFunc = mappingFunctions[j];

            var column = table.AddColumn(
                $"column{j}", 
                MarkdownTableColumnAlignment.Center, 
                colHeader
            );

            for (var i = 0; i < rowCount; i++)
            {
                var rowItem = rowItems[i];

                column.Add(
                    mappingFunc(rowItem)
                );
            }
        }

        return table;
    }
}