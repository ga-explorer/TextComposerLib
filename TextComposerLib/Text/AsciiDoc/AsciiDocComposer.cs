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
    /// Append an AsciiDoc fenced code block delimited by '----' lines. The block starts
    /// at a new line and the closing fence is followed by a new line, so any text
    /// appended afterwards starts on a new line
    /// </summary>
    /// <param name="codeText">The code text</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendBlockCode(string codeText)
    {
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
    /// line at a new line
    /// </summary>
    /// <param name="text">The item text</param>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendNumberedItem(string text)
    {
        AppendLineAtNewLine(". " + text);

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
    /// Append an AsciiDoc horizontal rule line of three single-quote characters ("'''")
    /// as a full line at a new line
    /// </summary>
    /// <returns>This composer</returns>
    public AsciiDocComposer AppendHorizontalRule()
    {
        AppendLineAtNewLine("'''");

        return this;
    }
}
