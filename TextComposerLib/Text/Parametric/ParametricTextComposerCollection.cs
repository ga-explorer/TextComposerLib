using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace TextComposerLib.Text.Parametric;

/// <summary>
/// A named collection of parametric text templates that can be parsed from a simple
/// text format. The format is a "delimiters left right" directive line followed by
/// "begin name" ... "end name" blocks; "//" comment lines and empty lines are ignored.
/// The IgnoreUndefinedParameters and AlignMultiLineParameterValues settings apply to all
/// contained templates.
/// </summary>
public class ParametricTextComposerCollection : IDictionary<string, ParametricTextComposer>
{
    private static string[] SplitOnWhitespaces(string text)
    {
        return text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
    }

    private static bool ParseCommentOrEmpty(string fileLine)
    {
        var text = fileLine.Trim();

        //An emprty line
        if (string.IsNullOrEmpty(text))
            return true;

        //A comment
        return text.StartsWith("//", StringComparison.Ordinal);
    }

    private static bool ParseDelimiters(string fileLine, out string leftDel, out string rightDel)
    {
        leftDel = string.Empty;
        rightDel = string.Empty;
        var textParts = SplitOnWhitespaces(fileLine);

        if (textParts.Length < 2 || textParts[0] != "delimiters")
            return false;

        leftDel = textParts[1];

        if (textParts.Length == 2)
        {
            rightDel = leftDel;

            return true;
        }

        rightDel = textParts[2];

        return true;
    }

    private static bool ParseBeginTemplate(string fileLine, out string templateName)
    {
        templateName = string.Empty;
        var textParts = SplitOnWhitespaces(fileLine);

        if (textParts.Length < 2 || textParts[0] != "begin")
            return false;

        templateName = textParts[1];

        return true;
    }

    private static bool ParseEndTemplate(string fileLine, string templateName)
    {
        var textParts = SplitOnWhitespaces(fileLine);

        if (textParts.Length < 2 || textParts[0] != "end")
            return false;

        return templateName == textParts[1];
    }


    private bool _ignoreUndefinedParameters = true;

    private bool _alignMultiLineParameterValues = true;

    /// <summary>
    /// The dictionary of named parametric text composers in this collection.
    /// </summary>
    protected Dictionary<string, ParametricTextComposer> ComposersDictionary =
        new Dictionary<string, ParametricTextComposer>();


    /// <summary>
    /// If true (the dafault) reading and writting values to binding parameters not defined in the template
    /// is ignored and no errors are raised
    /// </summary>
    public bool IgnoreUndefinedParameters
    {
        get => _ignoreUndefinedParameters;
        set
        {
            _ignoreUndefinedParameters = value;

            foreach (var template in ComposersDictionary.Values)
                template.IgnoreUndefinedParameters = value;
        } 
    }

    /// <summary>
    /// If true, when a parameter value has multiple lines the second and following lines are
    /// added with leading spaces equal to the characters before the parameter placeholder
    /// up to the beginning of line
    /// </summary>
    public bool AlignMultiLineParameterValues 
    {
        get => _alignMultiLineParameterValues;
        set
        {
            _alignMultiLineParameterValues = value;

            foreach (var template in ComposersDictionary.Values)
                template.AlignMultiLineParameterValues = value;
        } 
    }


    /// <summary>
    /// Create a new ParametricTextBuilderCollection object and add some templates from this object
    /// (by reference) to the new object
    /// </summary>
    /// <param name="templatesNames"></param>
    /// <returns></returns>
    public ParametricTextComposerCollection SubCollection(IEnumerable<string> templatesNames)
    {
        var subCollection = new ParametricTextComposerCollection
        {
            _alignMultiLineParameterValues = _alignMultiLineParameterValues,
            _ignoreUndefinedParameters = _ignoreUndefinedParameters
        };

        foreach (var templateName in templatesNames)
        {
            if (
                ComposersDictionary.TryGetValue(templateName, out var template) && 
                subCollection.ComposersDictionary.ContainsKey(templateName) == false
            )
                subCollection.ComposersDictionary.Add(templateName, template);
        }

        return subCollection;
    }

    /// <summary>
    /// Create a new ParametricTextBuilderCollection object and add some templates from this object
    /// (by reference) to the new object
    /// </summary>
    /// <param name="templatesNames"></param>
    /// <returns></returns>
    public ParametricTextComposerCollection SubCollection(params string[] templatesNames)
    {
        return SubCollection((IEnumerable<string>)templatesNames);
    }


    private void AddTemplate(string[] fileLines, int startLine, int endLine, string templateName, string leftDel, string rightDel)
    {
        var templateText = new StringBuilder();

        //Create the template text
        for (var line = startLine; line <= endLine; line++)
            if (line < endLine)
                templateText.AppendLine(fileLines[line]);

            else
                templateText.Append(fileLines[line]);

        //Create the template
        var template =
            new ParametricTextComposer(leftDel, rightDel, templateText.ToString())
            {
                AlignMultiLineParameterValues = AlignMultiLineParameterValues,
                IgnoreUndefinedParameters = IgnoreUndefinedParameters
            };

        //Add the template to the internal dictionary
        if (ComposersDictionary.ContainsKey(templateName))
            ComposersDictionary[templateName] = template;

        else
            ComposersDictionary.Add(templateName, template);
    }

    private void ParseTemplates(string[] fileLines, int curLine, string leftDel, string rightDel)
    {
        while (curLine < fileLines.Length)
        {
            //Ignore all leading empty lines
            while (curLine < fileLines.Length && ParseCommentOrEmpty(fileLines[curLine]))
                curLine++;

            //All lines are empty! add no templates
            if (curLine >= fileLines.Length)
                return;

            //Found a non-empty line. It should be a begin template directive. If not, parse the next line
            if (ParseBeginTemplate(fileLines[curLine], out var templateName) == false)
            {
                curLine++;
                continue;
            }
                
            curLine++;

            var templateStartLine = curLine;

            while (curLine < fileLines.Length && ParseEndTemplate(fileLines[curLine], templateName) == false)
                curLine++;

            ////No end template directive found! add no templates
            //if (curLine >= fileLines.Length)
            //    return;

            AddTemplate(fileLines, templateStartLine, curLine - 1, templateName, leftDel, rightDel);

            curLine++;
        }
    }

    private void ParseLines(string[] fileLines)
    {
        int curLine = 0;

        //Ignore all leading comments and empty lines
        while (curLine < fileLines.Length && ParseCommentOrEmpty(fileLines[curLine]))
            curLine++;

        //All lines are empty! add no templates
        if (curLine >= fileLines.Length)
            return;

        //First directive must specify parameters delimiters used in all following templates
        if (ParseDelimiters(fileLines[curLine], out var leftDel, out var rightDel) == false)
            return;

        ParseTemplates(fileLines, curLine, leftDel, rightDel);
    }

    /// <summary>
    /// Parse the given text and add the templates it defines to this collection
    /// </summary>
    /// <param name="text">The templates text in the collection file format</param>
    public void Parse(string text)
    {
        ParseLines(text.SplitLines());
    }

    /// <summary>
    /// Read the given file and parse its contents, adding the templates it defines
    /// to this collection
    /// </summary>
    /// <param name="filePath">The path of the templates file</param>
    public void ParseFile(string filePath)
    {
        ParseLines(File.ReadAllLines(filePath));
    }

    /// <summary>
    /// Save all templates of this collection into the given file using the collection
    /// file format, so it can be re-read later with <see cref="ParseFile"/>
    /// </summary>
    /// <param name="filePath">The destination file path</param>
    public void SaveToFile(string filePath)
    {
        var s = new StringBuilder();

        foreach (var pair in ComposersDictionary)
        {
            s.Append("delimiters ")
                .Append(pair.Value.LeftDelimiter)
                .Append(" ")
                .AppendLine(pair.Value.RightDelimiter);

            s.Append("begin ")
                .AppendLine(pair.Key);

            s.AppendLine(pair.Value.TemplateText);

            s.Append("end ")
                .AppendLine(pair.Key)
                .AppendLine();
        }

        File.WriteAllText(filePath, s.ToString());
    }


    /// <summary>
    /// Add a template with the given name to this collection
    /// </summary>
    /// <param name="key">The template name</param>
    /// <param name="value">The template to add</param>
    public void Add(string key, ParametricTextComposer value)
    {
        ComposersDictionary.Add(key, value);
    }

    /// <summary>
    /// Returns true if a template with the given name exists in this collection
    /// </summary>
    /// <param name="key">The template name</param>
    public bool ContainsKey(string key)
    {
        return ComposersDictionary.ContainsKey(key);
    }

    /// <summary>
    /// The names of all templates in this collection
    /// </summary>
    public ICollection<string> Keys => ComposersDictionary.Keys;

    /// <summary>
    /// Remove the template with the given name from this collection
    /// </summary>
    /// <param name="key">The template name</param>
    public bool Remove(string key)
    {
        return ComposersDictionary.Remove(key);
    }

    /// <summary>
    /// Try to get the template with the given name from this collection
    /// </summary>
    /// <param name="key">The template name</param>
    /// <param name="value">The found template, or null when not found</param>
    public bool TryGetValue(string key, [MaybeNullWhen(false)] out ParametricTextComposer value)
    {
        return ComposersDictionary.TryGetValue(key, out value);
    }

    /// <summary>
    /// The templates of this collection
    /// </summary>
    public ICollection<ParametricTextComposer> Values => ComposersDictionary.Values;

    /// <summary>
    /// Get or set the template with the given name
    /// </summary>
    /// <param name="key">The template name</param>
    public ParametricTextComposer this[string key]
    {
        get => ComposersDictionary[key];
        set => ComposersDictionary[key] = value;
    }

    /// <summary>
    /// Add a template using the given name/template pair
    /// </summary>
    /// <param name="item">The name/template pair to add</param>
    public void Add(KeyValuePair<string, ParametricTextComposer> item)
    {
        ComposersDictionary.Add(item.Key, item.Value);
    }

    /// <summary>
    /// Remove all templates from this collection
    /// </summary>
    public void Clear()
    {
        ComposersDictionary.Clear();
    }

    /// <summary>
    /// Returns true if the given name/template pair exists in this collection
    /// </summary>
    /// <param name="item">The name/template pair to locate</param>
    public bool Contains(KeyValuePair<string, ParametricTextComposer> item)
    {
        return
            ComposersDictionary.TryGetValue(item.Key, out var value) &&
            EqualityComparer<ParametricTextComposer>.Default.Equals(value, item.Value);
    }

    /// <summary>
    /// Copy all name/template pairs of this collection into the given array
    /// </summary>
    /// <param name="array">The destination array</param>
    /// <param name="arrayIndex">The start index in the destination array</param>
    public void CopyTo(KeyValuePair<string, ParametricTextComposer>[] array, int arrayIndex)
    {
        ((ICollection<KeyValuePair<string, ParametricTextComposer>>)ComposersDictionary)
            .CopyTo(array, arrayIndex);
    }

    /// <summary>
    /// The number of templates in this collection
    /// </summary>
    public int Count => ComposersDictionary.Count;

    /// <summary>
    /// Always false
    /// </summary>
    public bool IsReadOnly => false;

    /// <summary>
    /// Remove the given name/template pair from this collection if the stored template matches
    /// </summary>
    /// <param name="item">The name/template pair to remove</param>
    public bool Remove(KeyValuePair<string, ParametricTextComposer> item)
    {
        return Contains(item) && ComposersDictionary.Remove(item.Key);
    }

    /// <summary>
    /// Get an enumerator over the name/template pairs of this collection
    /// </summary>
    /// <returns>The pairs enumerator</returns>
    public IEnumerator<KeyValuePair<string, ParametricTextComposer>> GetEnumerator()
    {
        return ComposersDictionary.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return ComposersDictionary.GetEnumerator();
    }
}