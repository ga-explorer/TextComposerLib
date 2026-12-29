namespace TextComposerLib.Text.Region;

/// <summary>
/// A part of a region text template: the whole template, one of its regions, or one of
/// the tags inside a slot region. Each part exposes its text lines in three views.
/// </summary>
public interface IRcTemplatePart
{
    /// <summary>
    /// The text lines inside the tag
    /// </summary>
    IEnumerable<string> TextLines { get; }

    /// <summary>
    /// The marked text lines inside the tag
    /// </summary>
    IEnumerable<string> TemplateTextLines { get; }

    /// <summary>
    /// The unmarked text lines inside the tag
    /// </summary>
    IEnumerable<string> GeneratedTextLines { get; }
}