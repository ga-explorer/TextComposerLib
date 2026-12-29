using TextComposerLib.Text.Linear;

namespace TextComposerLib.Text.AsciiDoc;

/// <summary>
/// A linear text composer with fluent helpers for appending AsciiDoc markup elements
/// (titles, section headings, code blocks, list items, emphasis, rules, etc.) to the
/// composed document
/// </summary>
public class AsciiDocComposer :
    LinearTextComposer
{
    /// <summary>
    /// Append an AsciiDoc document title line like "= Title" as a full line at a new line
    /// </summary>
    /// <param name="text">The title text</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendTitle(string text)
    {
        return AppendHeading(text, 1);
    }

    /// <summary>
    /// Append the given text directly. Hides the base <see cref="LinearTextComposer.Append(string)"/>
    /// to return the more derived <see cref="AsciiDocComposer"/> type so the AsciiDoc
    /// fluent helpers remain reachable when chaining.
    /// </summary>
    /// <param name="text">The text to append</param>
    /// <returns>This composer</returns>
    public new AsciiDocComposer Append(string text)
    {
        base.Append(text);

        return this;
    }

    /// <summary>
    /// Append the given text followed by a line break. Hides the base
    /// <see cref="LinearTextComposer.AppendLine(string)"/> to return the more derived
    /// <see cref="AsciiDocComposer"/> type so the AsciiDoc fluent helpers remain
    /// reachable when chaining.
    /// </summary>
    /// <param name="text">The text to append</param>
    /// <returns>This composer</returns>
    public new AsciiDocComposer AppendLine(string text)
    {
        base.AppendLine(text);

        return this;
    }

    /// <summary>
    /// Append a line break. Hides the base <see cref="LinearTextComposer.AppendLine()"/>
    /// to return the more derived <see cref="AsciiDocComposer"/> type.
    /// </summary>
    /// <returns>This composer</returns>
    public new AsciiDocComposer AppendLine()
    {
        base.AppendLine();

        return this;
    }

    /// <summary>
    /// Append an AsciiDoc section heading line like "= Section", "== Section", ... as a
    /// full line at a new line. The level is the number of '=' characters (clamped to
    /// the 1..6 range); level 1 renders "= Section" and level 2 renders "== Section"
    /// </summary>
    /// <param name="text">The heading text</param>
    /// <param name="level">The heading level in the 1..6 range</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendHeading(string text, int level = 1)
    {
        if (level < 1)
            level = 1;
        else if (level > 6)
            level = 6;

        AppendLineAtNewLine(
            new string('=', level) + " " + text
        );

        return this;
    }

    /// <summary>
    /// Append an AsciiDoc fenced code block delimited by '----' lines, optionally
    /// introduced by a '[source,lang]' attribute line when a language name is given.
    /// The block starts at a new line and the closing fence is followed by a new line,
    /// so any text appended afterwards starts on a new line
    /// </summary>
    /// <param name="codeText">The code text</param>
    /// <param name="langName">An optional language name rendered as a '[source,lang]' attribute line before the block</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendBlockCode(string codeText, string langName = "")
    {
        return AppendFencedCodeBlock(codeText, langName);
    }

    /// <summary>
    /// Append an AsciiDoc source block: when the language name is non-empty a
    /// '[source,lang]' attribute line is emitted first, followed by the same '----'
    /// fenced code block as <see cref="AppendBlockCode(string,string)"/>. An empty
    /// language name renders exactly the plain fenced block
    /// </summary>
    /// <param name="codeText">The code text</param>
    /// <param name="langName">An optional language name rendered as a '[source,lang]' attribute line before the block</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendSourceBlock(string codeText, string langName = "")
    {
        return AppendFencedCodeBlock(codeText, langName);
    }

    /// <summary>
    /// Append an optional '[source,lang]' attribute line (when the language name is
    /// non-empty) followed by a '----' fenced code block exactly like
    /// <see cref="AppendBlockCode(string,string)"/>
    /// </summary>
    /// <param name="codeText">The code text</param>
    /// <param name="langName">An optional language name</param>
    /// <returns>This composer</returns>
    private AsciiDocComposer AppendFencedCodeBlock(string codeText, string langName)
    {
        if (!string.IsNullOrEmpty(langName))
            AppendLineAtNewLine(langName.ToAsciiDocSourceBlockAttribute());

        AppendLineAtNewLine("----");

        AppendAtNewLine(codeText);

        AppendLineAtNewLine("----");

        return this;
    }

    /// <summary>
    /// Append an AsciiDoc bullet list item line like "* item" as a full line at a new
    /// line. Nested items use several '*' characters, for example "** item" at level 2
    /// </summary>
    /// <param name="text">The item text</param>
    /// <param name="level">The nesting level of the item (clamped to the 1..6 range)</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendBulletItem(string text, int level = 1)
    {
        if (level < 1)
            level = 1;
        else if (level > 6)
            level = 6;

        AppendLineAtNewLine(
            new string('*', level) + " " + text
        );

        return this;
    }

    /// <summary>
    /// Append an AsciiDoc numbered (ordered) list item line like ". item" as a full
    /// line at a new line. The level is the number of '.' characters (clamped to the
    /// 1..6 range); level 1 renders ". item" and level 2 renders ".. item"
    /// </summary>
    /// <param name="text">The item text</param>
    /// <param name="level">The nesting level of the item in the 1..6 range</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendNumberedItem(string text, int level = 1)
    {
        AppendLineAtNewLine(text.ToAsciiDocNumberedItem(level));

        return this;
    }

    /// <summary>
    /// Append an AsciiDoc checklist (task list) item line like "* [x] item" or
    /// "* [ ] item" as a full line at a new line, with bullet markers repeated per
    /// nesting level like <see cref="AppendBulletItem(string,int)"/>
    /// </summary>
    /// <param name="text">The item text</param>
    /// <param name="isCompleted">Render the checked "[x]" marker instead of the unchecked "[ ]" marker</param>
    /// <param name="level">The nesting level of the item in the 1..6 range</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendChecklistItem(string text, bool isCompleted = false, int level = 1)
    {
        AppendLineAtNewLine(text.ToAsciiDocChecklistItem(isCompleted, level));

        return this;
    }

    /// <summary>
    /// Append an AsciiDoc labeled (definition) list entry line like "label:: text" as
    /// a full line at a new line. An empty item text renders just "label::"
    /// </summary>
    /// <param name="label">The item label</param>
    /// <param name="text">The item text</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendLabeledItem(string label, string text)
    {
        AppendLineAtNewLine(label.ToAsciiDocLabeledItem(text));

        return this;
    }

    /// <summary>
    /// Append the given text wrapped with AsciiDoc bold (strong emphasis) markers,
    /// for example "*text*"
    /// </summary>
    /// <param name="text">The text to render in bold</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendBold(string text)
    {
        if (string.IsNullOrEmpty(text)) return this;

        Append("*" + text + "*");

        return this;
    }

    /// <summary>
    /// Append the given text wrapped with AsciiDoc italic (emphasis) markers,
    /// for example "_text_"
    /// </summary>
    /// <param name="text">The text to render in italic</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendItalic(string text)
    {
        if (string.IsNullOrEmpty(text)) return this;

        Append("_" + text + "_");

        return this;
    }

    /// <summary>
    /// Append the given text wrapped with AsciiDoc monospace markers,
    /// for example "`text`"
    /// </summary>
    /// <param name="text">The text to render in monospace</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendMonospace(string text)
    {
        Append(text.ToAsciiDocMonospace());

        return this;
    }

    /// <summary>
    /// Append the given text wrapped with AsciiDoc highlight markers,
    /// for example "#text#"
    /// </summary>
    /// <param name="text">The text to highlight</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendHighlight(string text)
    {
        Append(text.ToAsciiDocHighlight());

        return this;
    }

    /// <summary>
    /// Append the given text wrapped with AsciiDoc superscript markers,
    /// for example "^text^"
    /// </summary>
    /// <param name="text">The text to render in superscript</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendSuperscript(string text)
    {
        Append(text.ToAsciiDocSuperscript());

        return this;
    }

    /// <summary>
    /// Append the given text wrapped with AsciiDoc subscript markers,
    /// for example "~text~"
    /// </summary>
    /// <param name="text">The text to render in subscript</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendSubscript(string text)
    {
        Append(text.ToAsciiDocSubscript());

        return this;
    }

    /// <summary>
    /// Append an AsciiDoc hard line break marker (" +") at the end of the current line
    /// WITHOUT a new line; the caller adds the new line
    /// </summary>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendLineBreak()
    {
        Append(AsciiDocUtils.ToAsciiDocLineBreak());

        return this;
    }

    /// <summary>
    /// Append an AsciiDoc footnote like "footnote:[text]"
    /// </summary>
    /// <param name="text">The footnote text</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendFootnote(string text)
    {
        Append(text.ToAsciiDocFootnote());

        return this;
    }

    /// <summary>
    /// Append an AsciiDoc link like "link:url[text]"
    /// </summary>
    /// <param name="text">The link text</param>
    /// <param name="url">The link URL</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendLink(string text, string url)
    {
        Append(text.ToAsciiDocLink(url));

        return this;
    }

    /// <summary>
    /// Append an AsciiDoc block image line like "image::url[alt]" as a full line at a
    /// new line
    /// </summary>
    /// <param name="url">The image URL</param>
    /// <param name="alt">The alternative text rendered inside the brackets</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendImage(string url, string alt = "")
    {
        AppendLineAtNewLine(url.ToAsciiDocImage(alt));

        return this;
    }

    /// <summary>
    /// Append an AsciiDoc inline image like "image:url[alt]"
    /// </summary>
    /// <param name="url">The image URL</param>
    /// <param name="alt">The alternative text rendered inside the brackets</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendInlineImage(string url, string alt = "")
    {
        Append(url.ToAsciiDocInlineImage(alt));

        return this;
    }

    /// <summary>
    /// Append an AsciiDoc cross-reference like "&lt;&lt;id,text&gt;&gt;"
    /// </summary>
    /// <param name="id">The referenced anchor id</param>
    /// <param name="text">The cross-reference text</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendXref(string id, string text)
    {
        Append(id.ToAsciiDocXref(text));

        return this;
    }

    /// <summary>
    /// Append an AsciiDoc anchor (reference target) line like "[[id,reftext]]" as a
    /// full line at a new line. An empty reftext renders just "[[id]]"
    /// </summary>
    /// <param name="id">The anchor id</param>
    /// <param name="reftext">The optional reftext rendered after the id</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendAnchor(string id, string reftext = "")
    {
        AppendLineAtNewLine(id.ToAsciiDocAnchor(reftext));

        return this;
    }

    /// <summary>
    /// Append an AsciiDoc document attribute reference like "{name}"
    /// </summary>
    /// <param name="name">The attribute name</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendAttributeReference(string name)
    {
        Append(name.ToAsciiDocAttributeReference());

        return this;
    }

    /// <summary>
    /// Append an AsciiDoc horizontal rule line of three single-quote characters ("'''")
    /// as a full line at a new line
    /// </summary>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendHorizontalRule()
    {
        AppendLineAtNewLine("'''");

        return this;
    }

    /// <summary>
    /// Append an AsciiDoc block title line like ".Title" as a full line at a new line
    /// </summary>
    /// <param name="title">The block title text</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendBlockTitle(string title)
    {
        AppendLineAtNewLine(title.ToAsciiDocBlockTitle());

        return this;
    }

    /// <summary>
    /// Append a single-line AsciiDoc note admonition like "NOTE: text" as a full line
    /// at a new line
    /// </summary>
    /// <param name="text">The admonition text</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendNote(string text)
    {
        return AppendAdmonitionLine("NOTE", text);
    }

    /// <summary>
    /// Append a single-line AsciiDoc tip admonition like "TIP: text" as a full line
    /// at a new line
    /// </summary>
    /// <param name="text">The admonition text</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendTip(string text)
    {
        return AppendAdmonitionLine("TIP", text);
    }

    /// <summary>
    /// Append a single-line AsciiDoc warning admonition like "WARNING: text" as a full
    /// line at a new line
    /// </summary>
    /// <param name="text">The admonition text</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendWarning(string text)
    {
        return AppendAdmonitionLine("WARNING", text);
    }

    /// <summary>
    /// Append a single-line AsciiDoc caution admonition like "CAUTION: text" as a full
    /// line at a new line
    /// </summary>
    /// <param name="text">The admonition text</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendCaution(string text)
    {
        return AppendAdmonitionLine("CAUTION", text);
    }

    /// <summary>
    /// Append a single-line AsciiDoc important admonition like "IMPORTANT: text" as a
    /// full line at a new line
    /// </summary>
    /// <param name="text">The admonition text</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendImportant(string text)
    {
        return AppendAdmonitionLine("IMPORTANT", text);
    }

    /// <summary>
    /// Append an AsciiDoc admonition block: a '[ADMONITION]' attribute line (with the
    /// admonition keyword upper-cased) followed by an '====' fenced block containing
    /// the given lines. A null or empty lines array emits nothing
    /// </summary>
    /// <param name="admonition">The admonition keyword, for example "note"</param>
    /// <param name="lines">The admonition block content lines</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendAdmonitionBlock(string admonition, params string[] lines)
    {
        if (string.IsNullOrEmpty(admonition) || lines is null || lines.Length == 0)
            return this;

        AppendLineAtNewLine(AsciiDocUtils.ToAsciiDocAdmonitionAttribute(admonition));

        return AppendFencedBlock("====", lines);
    }

    /// <summary>
    /// Append a single-line AsciiDoc admonition like "ADMONITION: text" as a full line
    /// at a new line
    /// </summary>
    /// <param name="admonition">The admonition keyword, for example "NOTE"</param>
    /// <param name="text">The admonition text</param>
    /// <returns>This composer</returns>
    private AsciiDocComposer AppendAdmonitionLine(string admonition, string text)
    {
        AppendLineAtNewLine(AsciiDocUtils.ToAsciiDocAdmonitionLine(admonition, text));

        return this;
    }

    /// <summary>
    /// Append an AsciiDoc blockquote block delimited by '____' lines containing the
    /// given lines. A null or empty lines array emits nothing
    /// </summary>
    /// <param name="lines">The quoted text lines</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendBlockquoteLines(params string[] lines)
    {
        return AppendFencedBlock("____", lines);
    }

    /// <summary>
    /// Append an AsciiDoc quote attribution line like "-- text" as a full line at a
    /// new line
    /// </summary>
    /// <param name="text">The attribution text</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendQuoteAttribution(string text)
    {
        AppendLineAtNewLine(text.ToAsciiDocQuoteAttribution());

        return this;
    }

    /// <summary>
    /// Append an AsciiDoc example block delimited by '====' lines containing the given
    /// lines. A null or empty lines array emits nothing
    /// </summary>
    /// <param name="lines">The example block content lines</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendExampleBlock(params string[] lines)
    {
        return AppendFencedBlock("====", lines);
    }

    /// <summary>
    /// Append an AsciiDoc sidebar block delimited by '****' lines containing the given
    /// lines. A null or empty lines array emits nothing
    /// </summary>
    /// <param name="lines">The sidebar block content lines</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendSidebarBlock(params string[] lines)
    {
        return AppendFencedBlock("****", lines);
    }

    /// <summary>
    /// Append an AsciiDoc open block delimited by '--' lines containing the given
    /// lines. A null or empty lines array emits nothing
    /// </summary>
    /// <param name="lines">The open block content lines</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendOpenBlock(params string[] lines)
    {
        return AppendFencedBlock("--", lines);
    }

    /// <summary>
    /// Append an AsciiDoc passthrough block delimited by '++++' lines containing the
    /// given lines. A null or empty lines array emits nothing
    /// </summary>
    /// <param name="lines">The passthrough block content lines</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendPassthroughBlock(params string[] lines)
    {
        return AppendFencedBlock("++++", lines);
    }

    /// <summary>
    /// Append an AsciiDoc comment block delimited by '////' lines containing the given
    /// lines. A null or empty lines array emits nothing
    /// </summary>
    /// <param name="lines">The comment block content lines</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendCommentBlock(params string[] lines)
    {
        return AppendFencedBlock("////", lines);
    }

    /// <summary>
    /// Append an AsciiDoc delimited block: the fence line, each content line as a full
    /// line at a new line, then the closing fence line. A null or empty lines array
    /// emits nothing
    /// </summary>
    /// <param name="fence">The delimiter line of the block</param>
    /// <param name="lines">The block content lines</param>
    /// <returns>This composer</returns>
    private AsciiDocComposer AppendFencedBlock(string fence, params string[] lines)
    {
        if (lines is null || lines.Length == 0) return this;

        AppendLineAtNewLine(fence);

        foreach (var line in lines)
            AppendLineAtNewLine(line);

        AppendLineAtNewLine(fence);

        return this;
    }

    /// <summary>
    /// Append an AsciiDoc table start: an optional '[cols="spec"]' attribute line
    /// (when the column specification is non-empty) followed by a '|===' delimiter
    /// line, both as full lines at a new line
    /// </summary>
    /// <param name="columnSpec">An optional column specification like "2,1"</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendTableStart(string? columnSpec = null)
    {
        if (!string.IsNullOrEmpty(columnSpec))
            AppendLineAtNewLine(AsciiDocUtils.ToAsciiDocTableColumnSpec(columnSpec));

        AppendLineAtNewLine("|===");

        return this;
    }

    /// <summary>
    /// Append one AsciiDoc table row line like "| a | b | c" as a full line at a new
    /// line. A null or empty cells array emits nothing
    /// </summary>
    /// <param name="cells">The cell texts of the row</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendTableRow(params string[] cells)
    {
        if (cells is null || cells.Length == 0) return this;

        AppendLineAtNewLine(AsciiDocUtils.ToAsciiDocTableRow(cells));

        return this;
    }

    /// <summary>
    /// Append the header row of an AsciiDoc table. An AsciiDoc table header is just
    /// the first row of the table, so this renders exactly like
    /// <see cref="AppendTableRow(string[])"/>; it is kept as a distinct name for
    /// readability
    /// </summary>
    /// <param name="cells">The header cell texts of the table</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendTableHeaderRow(params string[] cells)
    {
        return AppendTableRow(cells);
    }

    /// <summary>
    /// Append an AsciiDoc table end delimiter line "|===" as a full line at a new line
    /// </summary>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendTableEnd()
    {
        AppendLineAtNewLine("|===");

        return this;
    }

    /// <summary>
    /// Append an AsciiDoc document attribute line like ":name: value" as a full line
    /// at a new line. An empty value renders just ":name:"
    /// </summary>
    /// <param name="name">The attribute name</param>
    /// <param name="value">The attribute value</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendAttribute(string name, string value)
    {
        AppendLineAtNewLine(name.ToAsciiDocAttribute(value));

        return this;
    }

    /// <summary>
    /// Append an AsciiDoc single-line comment like "// text" as a full line at a new
    /// line
    /// </summary>
    /// <param name="text">The comment text</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendComment(string text)
    {
        AppendLineAtNewLine(text.ToAsciiDocComment());

        return this;
    }

    /// <summary>
    /// Append an AsciiDoc page break line "&lt;&lt;&lt;" as a full line at a new line
    /// </summary>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendPageBreak()
    {
        AppendLineAtNewLine("<<<");

        return this;
    }
}
