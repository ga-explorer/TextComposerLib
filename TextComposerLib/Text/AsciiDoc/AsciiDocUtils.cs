namespace TextComposerLib.Text.AsciiDoc;

/// <summary>
/// String transformation helpers for AsciiDoc inline and block markup.
/// </summary>
public static class AsciiDocUtils
{
    /// <summary>
    /// Create an AsciiDoc hard line break marker: a space followed by a plus (" +") to
    /// append at the end of a line (the caller adds the new line).
    /// </summary>
    /// <returns>The AsciiDoc hard line break marker</returns>
    public static string ToAsciiDocLineBreak()
    {
        return " +";
    }

    /// <summary>
    /// Wrap the given text with AsciiDoc monospace markers, for example "`text`".
    /// </summary>
    /// <param name="text">The text to render in monospace</param>
    /// <returns>The monospace text, or an empty string for empty input</returns>
    public static string ToAsciiDocMonospace(this string text)
    {
        if (string.IsNullOrEmpty(text)) return string.Empty;

        return "`" + text + "`";
    }

    /// <summary>
    /// Wrap the given text with AsciiDoc highlight markers, for example "#text#".
    /// </summary>
    /// <param name="text">The text to highlight</param>
    /// <returns>The highlighted text, or an empty string for empty input</returns>
    public static string ToAsciiDocHighlight(this string text)
    {
        if (string.IsNullOrEmpty(text)) return string.Empty;

        return "#" + text + "#";
    }

    /// <summary>
    /// Wrap the given text with AsciiDoc superscript markers, for example "^text^".
    /// </summary>
    /// <param name="text">The text to render in superscript</param>
    /// <returns>The superscript text, or an empty string for empty input</returns>
    public static string ToAsciiDocSuperscript(this string text)
    {
        if (string.IsNullOrEmpty(text)) return string.Empty;

        return "^" + text + "^";
    }

    /// <summary>
    /// Wrap the given text with AsciiDoc subscript markers, for example "~text~".
    /// </summary>
    /// <param name="text">The text to render in subscript</param>
    /// <returns>The subscript text, or an empty string for empty input</returns>
    public static string ToAsciiDocSubscript(this string text)
    {
        if (string.IsNullOrEmpty(text)) return string.Empty;

        return "~" + text + "~";
    }

    /// <summary>
    /// Create an AsciiDoc footnote like "footnote:[text]".
    /// </summary>
    /// <param name="text">The footnote text</param>
    /// <returns>The footnote text, or an empty string for empty input</returns>
    public static string ToAsciiDocFootnote(this string text)
    {
        if (string.IsNullOrEmpty(text)) return string.Empty;

        return "footnote:[" + text + "]";
    }

    /// <summary>
    /// Create an AsciiDoc link like "link:url[text]".
    /// </summary>
    /// <param name="text">The link text</param>
    /// <param name="url">The link URL</param>
    /// <returns>The link text, or an empty string for empty text or URL</returns>
    public static string ToAsciiDocLink(this string text, string url)
    {
        if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(url)) return string.Empty;

        return "link:" + url + "[" + text + "]";
    }

    /// <summary>
    /// Create an AsciiDoc block image like "image::url[alt]".
    /// </summary>
    /// <param name="url">The image URL</param>
    /// <param name="alt">The alternative text rendered inside the brackets</param>
    /// <returns>The block image text, or an empty string for an empty URL</returns>
    public static string ToAsciiDocImage(this string url, string alt = "")
    {
        if (string.IsNullOrEmpty(url)) return string.Empty;

        return "image::" + url + "[" + alt + "]";
    }

    /// <summary>
    /// Create an AsciiDoc inline image like "image:url[alt]".
    /// </summary>
    /// <param name="url">The image URL</param>
    /// <param name="alt">The alternative text rendered inside the brackets</param>
    /// <returns>The inline image text, or an empty string for an empty URL</returns>
    public static string ToAsciiDocInlineImage(this string url, string alt = "")
    {
        if (string.IsNullOrEmpty(url)) return string.Empty;

        return "image:" + url + "[" + alt + "]";
    }

    /// <summary>
    /// Create an AsciiDoc cross-reference like "&lt;&lt;id,text&gt;&gt;".
    /// </summary>
    /// <param name="id">The referenced anchor id</param>
    /// <param name="text">The cross-reference text</param>
    /// <returns>The cross-reference text, or an empty string for empty text or id</returns>
    public static string ToAsciiDocXref(this string id, string text)
    {
        if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(id)) return string.Empty;

        return "<<" + id + "," + text + ">>";
    }

    /// <summary>
    /// Create an AsciiDoc anchor (reference target) line like "[[id,reftext]]". An
    /// empty reftext renders just "[[id]]".
    /// </summary>
    /// <param name="id">The anchor id</param>
    /// <param name="reftext">The optional reftext rendered after the id</param>
    /// <returns>The anchor line text, or an empty string for an empty id</returns>
    public static string ToAsciiDocAnchor(this string id, string reftext = "")
    {
        if (string.IsNullOrEmpty(id)) return string.Empty;

        return string.IsNullOrEmpty(reftext)
            ? "[[" + id + "]]"
            : "[[" + id + "," + reftext + "]]";
    }

    /// <summary>
    /// Create an AsciiDoc document attribute reference like "{name}".
    /// </summary>
    /// <param name="name">The attribute name</param>
    /// <returns>The attribute reference text, or an empty string for empty input</returns>
    public static string ToAsciiDocAttributeReference(this string name)
    {
        if (string.IsNullOrEmpty(name)) return string.Empty;

        return "{" + name + "}";
    }

    /// <summary>
    /// Convert the given text into an AsciiDoc block title line like ".Title".
    /// </summary>
    /// <param name="title">The block title text</param>
    /// <returns>The block title line text</returns>
    public static string ToAsciiDocBlockTitle(this string title)
    {
        return "." + (title ?? string.Empty);
    }

    /// <summary>
    /// Create an AsciiDoc source block attribute line like "[source,lang]".
    /// </summary>
    /// <param name="langName">The source language name</param>
    /// <returns>The source attribute line text, or an empty string for empty input</returns>
    public static string ToAsciiDocSourceBlockAttribute(this string langName)
    {
        if (string.IsNullOrEmpty(langName)) return string.Empty;

        return "[source," + langName + "]";
    }

    /// <summary>
    /// Create a single-line AsciiDoc admonition like "NOTE: text" with the admonition
    /// keyword upper-cased.
    /// </summary>
    /// <param name="admonition">The admonition keyword, for example "NOTE"</param>
    /// <param name="text">The admonition text</param>
    /// <returns>The admonition line text, or an empty string for an empty admonition keyword</returns>
    public static string ToAsciiDocAdmonitionLine(string admonition, string text)
    {
        if (string.IsNullOrEmpty(admonition)) return string.Empty;

        return admonition.ToUpperInvariant() + ": " + (text ?? string.Empty);
    }

    /// <summary>
    /// Create an AsciiDoc admonition block attribute line like "[NOTE]" with the
    /// admonition keyword upper-cased.
    /// </summary>
    /// <param name="admonition">The admonition keyword, for example "note"</param>
    /// <returns>The admonition attribute line text, or an empty string for empty input</returns>
    public static string ToAsciiDocAdmonitionAttribute(string admonition)
    {
        if (string.IsNullOrEmpty(admonition)) return string.Empty;

        return "[" + admonition.ToUpperInvariant() + "]";
    }

    /// <summary>
    /// Convert the given text into an AsciiDoc bullet list item like "* text". The level is clamped to the 1..6 range; level 1 renders "* item" and level 2 renders "** item".
    /// </summary>
    /// <param name="text">The item text</param>
    /// <param name="level">The nesting level of the item in the 1..6 range</param>
    /// <returns>The AsciiDoc bullet list item</returns>
    public static string ToAsciiDocBulletItem(this string text, int level = 1)
    {
        if (level < 1)
            level = 1;
        else if (level > 6)
            level = 6;

        return new string('*', level) + " " + (text ?? string.Empty);
    }

    /// <summary>
    /// Convert the given text into an AsciiDoc numbered (ordered) list item like ". text". The level is clamped to the 1..6 range; level 1 renders ". item" and level 2 renders ".. item".
    /// </summary>
    /// <param name="text">The item text</param>
    /// <param name="level">The nesting level of the item in the 1..6 range</param>
    /// <returns>The AsciiDoc numbered list item</returns>
    public static string ToAsciiDocNumberedItem(this string text, int level = 1)
    {
        if (level < 1)
            level = 1;
        else if (level > 6)
            level = 6;

        return new string('.', level) + " " + (text ?? string.Empty);
    }

    /// <summary>
    /// Convert the given text into an AsciiDoc checklist (task list) item like "* [x] text" or "* [ ] text", with bullet markers repeated per nesting level like bullet items.
    /// </summary>
    /// <param name="text">The item text</param>
    /// <param name="isCompleted">Render the checked "[x]" marker instead of the unchecked "[ ]" marker</param>
    /// <param name="level">The nesting level of the item in the 1..6 range</param>
    /// <returns>The AsciiDoc checklist item</returns>
    public static string ToAsciiDocChecklistItem(this string text, bool isCompleted = false, int level = 1)
    {
        if (level < 1)
            level = 1;
        else if (level > 6)
            level = 6;

        return new string('*', level) + (isCompleted ? " [x] " : " [ ] ") + (text ?? string.Empty);
    }

    /// <summary>
    /// Convert the given label and text into an AsciiDoc labeled (definition) list entry like "label:: text". An empty item text renders just "label::".
    /// </summary>
    /// <param name="label">The item label</param>
    /// <param name="text">The item text</param>
    /// <returns>The AsciiDoc labeled list entry</returns>
    public static string ToAsciiDocLabeledItem(this string label, string text)
    {
        return string.IsNullOrEmpty(text)
            ? label + "::"
            : label + ":: " + text;
    }

    /// <summary>
    /// Convert the given cells into an AsciiDoc table row line like "| a | b | c". Null or empty cells render as empty strings.
    /// </summary>
    /// <param name="cells">The cell texts of the row</param>
    /// <returns>The AsciiDoc table row line, or an empty string for an empty cells array</returns>
    public static string ToAsciiDocTableRow(params string[] cells)
    {
        if (cells is null || cells.Length == 0) return string.Empty;

        //Each cell is prefixed "| " and the prefixed cells are joined by a single space:
        //"| a | b | c" for cells a, b, c
        return string.Join(" ", cells.Select(c => "| " + c));
    }

    /// <summary>
    /// Create an AsciiDoc table column specification attribute line like "[cols=\"1,2\"]".
    /// </summary>
    /// <param name="columnSpec">The column specification</param>
    /// <returns>The column specification attribute line text, or an empty string for empty input</returns>
    public static string ToAsciiDocTableColumnSpec(string columnSpec)
    {
        if (string.IsNullOrEmpty(columnSpec)) return string.Empty;

        return "[cols=\"" + columnSpec + "\"]";
    }

    /// <summary>
    /// Convert the given name and value into an AsciiDoc document attribute line like ":name: value". An empty value renders just ":name:".
    /// </summary>
    /// <param name="name">The attribute name</param>
    /// <param name="value">The attribute value</param>
    /// <returns>The AsciiDoc document attribute line</returns>
    public static string ToAsciiDocAttribute(this string name, string value)
    {
        return string.IsNullOrEmpty(value)
            ? ":" + name + ":"
            : ":" + name + ": " + value;
    }

    /// <summary>
    /// Create an AsciiDoc single-line comment like "// text".
    /// </summary>
    /// <param name="text">The comment text</param>
    /// <returns>The comment line text</returns>
    public static string ToAsciiDocComment(this string text)
    {
        return "// " + (text ?? string.Empty);
    }

    /// <summary>
    /// Create an AsciiDoc quote attribution line like "-- text".
    /// </summary>
    /// <param name="text">The attribution text</param>
    /// <returns>The quote attribution line text</returns>
    public static string ToAsciiDocQuoteAttribution(this string text)
    {
        return "-- " + (text ?? string.Empty);
    }
}
