namespace TextComposerLib.Text.Parametric;

/// <summary>
/// A parametric text template for generating a sequence of strings with an increasing
/// index. The default template is "#name##index#", for example "item0", "item1", ...
/// </summary>
public sealed class StringSequenceTemplate :
    ParametricTextComposer
{
    /// <summary>
    /// The name of the index parameter inside the template ("index")
    /// </summary>
    public const string IndexParamName = "index";

    /// <summary>
    /// The name of the name parameter inside the template ("name")
    /// </summary>
    public const string NameParamName = "name";


    /// <summary>
    /// The format string used to format the index value, or null to use the default format
    /// </summary>
    public string? IndexFormatString { get; set; }

    /// <summary>
    /// The current index value; incremented each time the next string is generated
    /// </summary>
    public int IndexValue { get; set; }


    /// <summary>
    /// Get or set the value of the name parameter
    /// </summary>
    public string NameParamValue
    {
        get => this[NameParamName];
        set => this[NameParamName] = value;
    }


    /// <summary>
    /// Create a string sequence template with the default template "#name##index#"
    /// </summary>
    public StringSequenceTemplate()
        : base("#", "#", "#name##index#")
    {
    }

    /// <summary>
    /// Create a string sequence template with the given template text and default delimiters
    /// </summary>
    /// <param name="templateText">The template text</param>
    public StringSequenceTemplate(string templateText)
        : base("#", "#", templateText)
    {
    }

    /// <summary>
    /// Create a string sequence template with the given delimiters and empty template text
    /// </summary>
    /// <param name="leftDelimiter">The left parameter delimiter</param>
    /// <param name="rightDelimiter">The right parameter delimiter</param>
    public StringSequenceTemplate(string leftDelimiter, string rightDelimiter)
        : base(leftDelimiter, rightDelimiter)
    {
    }

    /// <summary>
    /// Create a string sequence template with the given delimiters and template text
    /// </summary>
    /// <param name="leftDelimiter">The left parameter delimiter</param>
    /// <param name="rightDelimiter">The right parameter delimiter</param>
    /// <param name="templateText">The template text</param>
    public StringSequenceTemplate(string leftDelimiter, string rightDelimiter, string templateText)
        : base(leftDelimiter, rightDelimiter, templateText)
    {
    }


    /// <summary>
    /// Remove the index format string so the default format is used
    /// </summary>
    public void ClearFormatStrings()
    {
        IndexFormatString = null;
    }

    /// <summary>
    /// Bind the name and formatted index parameters, increment the index, and generate
    /// the next string in the sequence
    /// </summary>
    /// <returns>The next string in the sequence</returns>
    public string GenerateNextString()
    {
        if (ContainsParameter(IndexParamName))
            this[IndexParamName] =
                GenerateFormattedText(IndexValue, IndexFormatString);

        IndexValue++;

        return GenerateText();
    }
}