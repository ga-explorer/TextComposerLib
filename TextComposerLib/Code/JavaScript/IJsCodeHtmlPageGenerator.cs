namespace TextComposerLib.Code.JavaScript;

/// <summary>
/// Implemented by classes that render an HTML page hosting generated JavaScript code.
/// </summary>
public interface IJsCodeHtmlPageGenerator
{
    /// <summary>
    /// The HTML template text used to render the page.
    /// </summary>
    string HtmlTemplateText { get; }

    /// <summary>
    /// The title of the rendered HTML page.
    /// </summary>
    string HtmlPageTitle { get; }

    /// <summary>
    /// The URLs of the JavaScript files to include in the page.
    /// </summary>
    IEnumerable<string> JavaScriptIncludes { get; }

    /// <summary>
    /// Returns the JavaScript code rendered into the page.
    /// </summary>
    /// <returns>The generated JavaScript source code.</returns>
    string GetJavaScriptCode();
}