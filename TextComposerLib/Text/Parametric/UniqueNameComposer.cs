namespace TextComposerLib.Text.Parametric;

/// <summary>
/// A parametric text template for generating unique names from base names. The first
/// request for a base name returns it unchanged; later requests append an increasing
/// index using the default template "#name##index#", for example "item", "item1", "item2", ...
/// </summary>
public sealed class UniqueNameComposer :
    ParametricTextComposer
{
    /// <summary>
    /// The name of the name parameter inside the template ("name")
    /// </summary>
    public static readonly string NameParamName = "name";

    /// <summary>
    /// The name of the index parameter inside the template ("index")
    /// </summary>
    public static readonly string IndexParamName = "index";


    /// <summary>
    /// The format string used to format the appended index, or null to use the default format
    /// </summary>
    public string? IndexFormatString { get; set; }

    private readonly Dictionary<string, int> _namesDictionary = new Dictionary<string, int>();


    /// <summary>
    /// Get or set the value of the name parameter
    /// </summary>
    public string NameParamValue
    {
        get => this[NameParamName];
        set => this[NameParamName] = value;
    }

    /// <summary>
    /// Get or set the value of the index parameter
    /// </summary>
    public string IndexParamValue
    {
        get => this[IndexParamName];
        set => this[IndexParamName] = value;
    }


    /// <summary>
    /// Create a unique name composer with the default template "#name##index#"
    /// </summary>
    public UniqueNameComposer()
        : base("#", "#", "#name##index#")
    {
    }

    /// <summary>
    /// Create a unique name composer with the given delimiters and default template text
    /// </summary>
    /// <param name="leftDelimiter">The left parameter delimiter</param>
    /// <param name="rightDelimiter">The right parameter delimiter</param>
    public UniqueNameComposer(string leftDelimiter, string rightDelimiter)
        : base(leftDelimiter, rightDelimiter)
    {

    }

    /// <summary>
    /// Create a unique name composer with the given delimiters and template text
    /// </summary>
    /// <param name="leftDelimiter">The left parameter delimiter</param>
    /// <param name="rightDelimiter">The right parameter delimiter</param>
    /// <param name="templateText">The template text</param>
    public UniqueNameComposer(string leftDelimiter, string rightDelimiter, string templateText)
        : base(leftDelimiter, rightDelimiter, templateText)
    {

    }


    /// <summary>
    /// Clear all previously generated names and reset the template parameters values
    /// </summary>
    public void Reset()
    {
        _namesDictionary.Clear();

        ClearBindings();
    }

    /// <summary>
    /// Get a unique name derived from the given base name: the base name itself when
    /// first requested, or the base name with an appended increasing index otherwise
    /// </summary>
    /// <param name="baseName">The base name to derive the unique name from</param>
    /// <returns>A name unique among all names returned by this composer</returns>
    public string GetUniqueName(string baseName)
    {
        if (_namesDictionary.ContainsKey(baseName))
        {
            var index = _namesDictionary[baseName] + 1;

            if (ContainsParameter(NameParamName))
                this[NameParamName] = baseName;

            if (ContainsParameter(IndexParamName))
                this[IndexParamName] =
                    string.IsNullOrEmpty(IndexFormatString)
                        ? index.ToString()
                        : index.ToString(IndexFormatString);

            var uniqueName = GenerateText();

            _namesDictionary[baseName] = index;

            return uniqueName;
        }

        _namesDictionary.Add(baseName, 0);

        return baseName;
    }
}