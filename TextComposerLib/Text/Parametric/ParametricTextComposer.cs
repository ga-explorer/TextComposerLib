using System.Text;
using Humanizer;
using TextComposerLib.Text.Linear;

namespace TextComposerLib.Text.Parametric;

/// <summary>
/// A ready-made parametric template for generating a C# property bound to a private
/// field, based on the type_name, js_var_name, and cs_var_name parameters
/// </summary>
public sealed class ParametricTemplate
{
    /// <summary>
    /// The immutable C# property template text. A local parametric text composer is
    /// created from this text on each render so concurrent calls cannot interleave
    /// their parameter bindings on a shared template object
    /// </summary>
    private static readonly string CsPropertyTemplateText = @"
private readonly #type_name# _#js_var_name#;
public #type_name# #cs_var_name#
{
    get => _#js_var_name#;
    set => Composer.CodeLine($""{_#js_var_name#.CodeText} = {value.CodeText};"");
}
".Trim();

    private string _typeName = string.Empty;
    /// <summary>
    /// The name of the property type
    /// </summary>
    public string TypeName
    {
        get => _typeName;
        set => _typeName = value ?? string.Empty;
    }

    private string _jsVarName = string.Empty;
    /// <summary>
    /// The JavaScript-style name of the private backing field
    /// </summary>
    public string JsVarName
    {
        get => _jsVarName;
        set => _jsVarName = value ?? string.Empty;
    }

    private string _csVarName = string.Empty;
    /// <summary>
    /// The C# name of the public property
    /// </summary>
    public string CsVarName
    {
        get => _csVarName;
        set => _csVarName = value ?? string.Empty;
    }

    /// <summary>
    /// Set the name of the property type
    /// </summary>
    /// <param name="typeName">The property type name</param>
    /// <returns>This template</returns>
    public ParametricTemplate SetTypeName(string typeName)
    {
        _typeName = string.IsNullOrEmpty(typeName) ? string.Empty : typeName;

        return this;
    }

    /// <summary>
    /// Set all parameters of this template to empty strings
    /// </summary>
    /// <returns>This template</returns>
    public ParametricTemplate ClearParameters()
    {
        _typeName = string.Empty;
        _jsVarName = string.Empty;
        _csVarName = string.Empty;

        return this;
    }

    /// <summary>
    /// Generate the C# property text from the current parameters values
    /// </summary>
    /// <returns>The generated C# property text</returns>
    public override string ToString()
    {
        //Use a local template so concurrent calls cannot interleave their parameter bindings
        return new ParametricTextComposer("#", "#", CsPropertyTemplateText)
            .GenerateText(
                "type_name", _typeName,
                "js_var_name", _jsVarName,
                "cs_var_name", _csVarName
            );
    }
}

/// <summary>
/// A text template with named parameters delimited inside the template text by a left
/// and right delimiter (default "#" and "#", for example "#name#"). Parameter values are
/// bound through the indexer or the SetParametersValues methods and the final text is
/// produced by GenerateText, optionally aligning the continuation lines of multi-line
/// parameter values under the parameter placeholder.
/// </summary>
public class ParametricTextComposer :
    ITextComposer
{
    /// <summary>
    /// The immutable C# class template text. Local template objects are created from
    /// this text inside <see cref="GenerateCSharpClass"/> so concurrent calls cannot
    /// interleave their parameter bindings on a shared template object
    /// </summary>
    private static readonly string CsClassTemplateText = @"
public sealed class #template_class_name#
{
    public ParametricTextComposer ParametricTextComposer { get; }
        = new ParametricTextComposer(
            #left_delimiter_string#, #right_delimiter_string#, @""
#template_string#
"".Trim()
        );

    #template_parameters#

    #template_parameters_set_methods#

    public #template_class_name# ClearBindings()
    {
        #clear_bindings_assignments#

        return this;
    }

    public override string ToString()
    {
        #parameters_bindings#

        return ParametricTextComposer.GenerateText();
    }
}
".Trim();

    /// <summary>
    /// The immutable C# class property template text used by
    /// <see cref="GenerateCSharpClass"/>
    /// </summary>
    private static readonly string CsClassPropertyTemplateText = @"
private string _#parameter_name# = string.Empty;
public string #cs_parameter_name#
{
	get => _#parameter_name#;
	set => _#parameter_name# = value ?? string.Empty;
}
".Trim();

    /// <summary>
    /// The immutable C# class property set method template text used by
    /// <see cref="GenerateCSharpClass"/>
    /// </summary>
    private static readonly string CsClassPropertySetMethodTemplateText = @"
public #template_class_name# Set#cs_parameter_name#(string #parameter_name#)
{
    _#parameter_name# = string.IsNullOrEmpty(#parameter_name#) ? string.Empty : #parameter_name#;

    return this;
}
".Trim();

        

    /// <summary>
    /// Generate a formatted text from the given value. If the format string is empty or null
    /// the default value.ToString() method is used
    /// </summary>
    /// <param name="value"></param>
    /// <param name="formatString"></param>
    /// <returns></returns>
    protected static string GenerateFormattedText(int value, string? formatString)
    {
        return
            string.IsNullOrEmpty(formatString)
                ? value.ToString()
                : value.ToString(formatString);
    }

    /// <summary>
    /// Generate text from the given template text and template parameters values. The values are assigned
    /// to parameters in the order the parameter appears in the template text
    /// </summary>
    /// <param name="leftDelimiter"></param>
    /// <param name="rightDelimiter"></param>
    /// <param name="templateText"></param>
    /// <param name="values"></param>
    /// <returns></returns>
    public static string GenerateFrom(string leftDelimiter, string rightDelimiter, string templateText, params string[] values)
    {
        var template = new ParametricTextComposer(leftDelimiter, rightDelimiter, templateText);

        return template.GenerateUsing(values);
    }

    private static void GenerateParameterText(StringBuilder s, int stringLength, string parameterValue)
    {
        var valueLines = parameterValue.SplitLines();

        var linePrefixLength = s.Length - stringLength;

        s.Append(valueLines[0]);

        if (valueLines.Length == 1)
            return;

        s.AppendLine();

        if (linePrefixLength == 0)
        {
            for (var i = 1; i < valueLines.Length; i++)
            {
                s.Append(valueLines[i]);

                if (i < valueLines.Length - 1)
                    s.AppendLine();
            }

            return;
        }

        var linePrefix = "".PadLeft(linePrefixLength);

        for (var i = 1; i < valueLines.Length; i++)
        {
            s.Append(linePrefix);

            s.Append(valueLines[i]);

            if (i < valueLines.Length - 1)
                s.AppendLine();
        }
    }


    /// <summary>
    /// The left delimiter for the template parameters inside the template text
    /// </summary>
    public string LeftDelimiter { get; private set; }

    /// <summary>
    /// The right delimiter for the template parameters inside the template text
    /// </summary>
    public string RightDelimiter { get; private set; }

    /// <summary>
    /// The template text
    /// </summary>
    public string TemplateText { get; private set; } = string.Empty;

    /// <summary>
    /// The text lines of this template
    /// </summary>
    private readonly List<PtcLine> _templateTextLines = new List<PtcLine>();

    /// <summary>
    /// If true (the dafault) reading and writting values to parameters not defined in the template
    /// is ignored and no errors are raised
    /// </summary>
    public bool IgnoreUndefinedParameters { get; set; }

    /// <summary>
    /// If true, when a parameter value has multiple lines the second and following lines are
    /// added with leading spaces equal to the characters before the parameter placeholder
    /// up to the beginning of line
    /// </summary>
    public bool AlignMultiLineParameterValues { get; set; }

    /// <summary>
    /// The parameters information of this text template
    /// </summary>
    private readonly Dictionary<string, PtcParameter> _parameters =
        new Dictionary<string, PtcParameter>();


    /// <summary>
    /// A list of parameter names for this template
    /// </summary>
    public IEnumerable<string> Parameters => _parameters.Keys;

    /// <summary>
    /// Get or set the value of a parameter with the given parameter name
    /// </summary>
    /// <param name="parameterName"></param>
    /// <returns></returns>
    public string this[string parameterName]
    {
        get
        {
            if (_parameters.TryGetValue(parameterName, out var parameter))
                return ReferenceEquals(parameter, null) ? string.Empty : parameter.ParameterValue;

            if (IgnoreUndefinedParameters)
                return string.Empty;

            throw new KeyNotFoundException("Template parameter " + parameterName + " not defined!");
        }
        set
        {
            if (!_parameters.ContainsKey(parameterName))
            {
                if (IgnoreUndefinedParameters)
                    return;

                throw new KeyNotFoundException("Template parameter " + parameterName + " not defined!");
            }

            _parameters[parameterName].ParameterValue =
                value ?? string.Empty;
        }
    }


    /// <summary>
    /// Create a parametric text composer with the default delimiters # # and empty template text
    /// </summary>
    public ParametricTextComposer()
        : this("#", "#", string.Empty)
    {
    }

    /// <summary>
    /// Create a parametric text composer with the default delimiters # #
    /// </summary>
    /// <param name="templateText"></param>
    public ParametricTextComposer(string templateText)
        : this("#", "#", templateText)
    {
    }

    /// <summary>
    /// Create a parametric text composer with the given delimiters and empty template text
    /// </summary>
    /// <param name="leftDelimiter">The left parameter delimiter</param>
    /// <param name="rightDelimiter">The right parameter delimiter</param>
    public ParametricTextComposer(string leftDelimiter, string rightDelimiter)
        : this(leftDelimiter, rightDelimiter, string.Empty)
    {
    }

    /// <summary>
    /// Create a parametric text composer with the given delimiters and template text;
    /// the parameters inside the template text are extracted automatically
    /// </summary>
    /// <param name="leftDelimiter">The left parameter delimiter</param>
    /// <param name="rightDelimiter">The right parameter delimiter</param>
    /// <param name="templateText">The template text</param>
    public ParametricTextComposer(string leftDelimiter, string rightDelimiter, string templateText)
    {
        LeftDelimiter = leftDelimiter;
        RightDelimiter = rightDelimiter;
        IgnoreUndefinedParameters = true;
        AlignMultiLineParameterValues = true;

        SetTemplateText(templateText);
    }


    /// <summary>
    /// Find the next occurance of a parameter placeholder inside the given line
    /// </summary>
    /// <param name="lineText"></param>
    /// <param name="startAt"></param>
    /// <param name="parameter">The found parameter, or null when no placeholder is found</param>
    /// <returns></returns>
    private int NextParameter(string lineText, int startAt, out PtcParameter? parameter)
    {
        //Find the first occurance of a left delimiter starting from nextSegmentStart
        var leftDelIndex =
            lineText.IndexOf(
                LeftDelimiter,
                startAt,
                StringComparison.Ordinal
            );

        while (true)
        {
            //No left delimiter is found. end search for parameter placeholder
            if (leftDelIndex < 0)
            {
                parameter = null;
                return -1;
            }

            //Find first occurance of a right delimiter starting after the left delimiter that was found
            var rightDelIndex =
                lineText.IndexOf(
                    RightDelimiter,
                    leftDelIndex + LeftDelimiter.Length,
                    StringComparison.Ordinal
                );

            //A right delimiter is not found. End search for parameter placeholder
            if (rightDelIndex <= leftDelIndex)
            {
                parameter = null;
                return -1;
            }

            //A right delimiter is found
            var startIndex = leftDelIndex + LeftDelimiter.Length;
            var endIndex = rightDelIndex - 1;
            var length = endIndex - startIndex + 1;

            //Read the text between the left and right delimiters
            var parameterName = lineText.Substring(startIndex, length);

            //If the text is not a legal parameter name try searching for a new left delimiter
            if (parameterName.Length == 0 ||
                parameterName.All(c => c == '-' || c == '_' || char.IsLetterOrDigit(c)) == false)
            {
                leftDelIndex =
                    lineText.IndexOf(
                        LeftDelimiter,
                        leftDelIndex + 1,
                        StringComparison.Ordinal
                    );

                continue;
            }

            //If the parameter name is not defined add it with an empty string value
            if (_parameters.TryGetValue(parameterName, out parameter) == false)
            {
                parameter = new PtcParameter(this, parameterName);
                _parameters.Add(parameterName, parameter);
            }

            return leftDelIndex;
        }
    }

    /// <summary>
    /// Add a new line to the template and process its parameters
    /// </summary>
    /// <param name="lineText"></param>
    private void AddLine(string lineText)
    {
        var line = new PtcLine(lineText);

        var nextSegmentStart = 0;

        //Find the location of the next parameter in the line
        var nextParamLocation = NextParameter(lineText, nextSegmentStart, out var parameter);

        while (nextParamLocation > -1 && parameter is not null)
        {
            //There is a fixed segment before this parameter placeholder; add it to the line
            if (nextParamLocation > nextSegmentStart)
                nextSegmentStart = line.AddFixedSegment(nextSegmentStart, nextParamLocation - 1);

            //Add a parametric segment to the line
            nextSegmentStart = line.AddParametricSegment(nextSegmentStart, parameter);

            //Find the location of the next parameter in the line
            nextParamLocation = NextParameter(lineText, nextSegmentStart, out parameter);
        }

        //No more parameters are found; add the remaining as a fixed segment
        line.AddFixedSegment(nextSegmentStart, lineText.Length - 1);

        _templateTextLines.Add(line);
    }


    /// <summary>
    /// Returns true if the template contains a parameter with the given name
    /// </summary>
    /// <param name="paramName"></param>
    /// <returns></returns>
    public bool ContainsParameter(string paramName)
    {
        return _parameters.ContainsKey(paramName);
    }

    /// <summary>
    /// Set all template parameters values to empty strings
    /// </summary>
    public ParametricTextComposer ClearBindings()
    {
        var identNames = _parameters.Select(pair => pair.Key);

        foreach (var identName in identNames)
            _parameters[identName].ParameterValue = string.Empty;

        return this;
    }

    /// <summary>
    /// Change the parameter name delimiters and automatically extract the parameters. 
    /// All previous bindings are deleted
    /// </summary>
    /// <param name="leftDelimiter"></param>
    /// <param name="rightDelimiter"></param>
    public ParametricTextComposer SetDelimiters(string leftDelimiter, string rightDelimiter)
    {
        LeftDelimiter = leftDelimiter;
        RightDelimiter = rightDelimiter;

        SetTemplateText(TemplateText);

        return this;
    }

    /// <summary>
    /// Change the parameter name delimiters and automatically extract the parameters. 
    /// All previous bindings are deleted
    /// </summary>
    /// <param name="leftRightDelimiter"></param>
    public ParametricTextComposer SetDelimiters(string leftRightDelimiter)
    {
        LeftDelimiter = leftRightDelimiter;
        RightDelimiter = leftRightDelimiter;

        SetTemplateText(TemplateText);

        return this;
    }

    /// <summary>
    /// Change the parameter name delimiters and the template text and automatically extract the parameters. 
    /// All previous bindings are deleted
    /// </summary>
    /// <param name="leftDelimiter"></param>
    /// <param name="rightDelimiter"></param>
    /// <param name="templateText"></param>
    public ParametricTextComposer SetTemplate(string leftDelimiter, string rightDelimiter, string templateText)
    {
        LeftDelimiter = leftDelimiter;
        RightDelimiter = rightDelimiter;

        SetTemplateText(templateText);

        return this;
    }

    /// <summary>
    /// Change the template text and automatically extract the parameters. 
    /// All previous bindings are deleted
    /// </summary>
    /// <param name="templateText"></param>
    public ParametricTextComposer SetTemplateText(string templateText)
    {
        TemplateText = templateText;

        //Clear internal data
        _parameters.Clear();

        _templateTextLines.Clear();

        //If the template text is not set just return
        if (string.IsNullOrEmpty(TemplateText))
            return this;

        //Process and store separate lines of template text
        var textLines = TemplateText.SplitLines();

        foreach (var textLine in textLines)
            AddLine(textLine);

        return this;
    }

    /// <summary>
    /// Change the template text and automatically extract the parameters by loading text from a given file.
    /// All previous parameter bindings are deleted
    /// </summary>
    /// <param name="filePath"></param>
    public ParametricTextComposer LoadTemplateText(string filePath)
    {
        SetTemplateText(File.ReadAllText(filePath));

        return this;
    }


    /// <summary>
    /// Override parameters values using the supplied parameters values in the paramsValues array where 
    /// the even indexed strings in the array are parameter names and the odd indexed strings are their values
    /// </summary>
    /// <param name="paramsValues"></param>
    public ParametricTextComposer SetParametersValues(params string[] paramsValues)
    {
        var length = paramsValues.Length;

        if (length == 0)
            return this;

        var evenLength = (length >> 1) << 1;

        for (var i = 0; i < evenLength; i += 2)
            this[paramsValues[i]] = paramsValues[i + 1];

        if (evenLength < length)
            this[paramsValues.Last()] = string.Empty;

        return this;
    }

    /// <summary>
    /// Override parameters values using the supplied parameters values in the paramsValues array where 
    /// the even indexed strings in the array are parameter names and the odd indexed strings are thier values
    /// The strings are extracted using ToString() on each array item
    /// </summary>
    /// <param name="paramsValues"></param>
    public ParametricTextComposer SetParametersValues(params object[] paramsValues)
    {
        var length = paramsValues.Length;

        if (length == 0)
            return this;

        var evenLength = (length >> 1) << 1;

        for (var i = 0; i < evenLength; i += 2)
            this[paramsValues[i].ToString() ?? string.Empty] =
                paramsValues[i + 1].ToString() ?? string.Empty;

        if (evenLength < length)
            this[paramsValues.Last().ToString() ?? string.Empty] = string.Empty;

        return this;
    }

    /// <summary>
    /// Override parameters values using the given dictionary where the key is the parameter name and the
    /// value is the parameter value
    /// </summary>
    /// <param name="paramsValues"></param>
    public ParametricTextComposer SetParametersValues(IDictionary<string, string> paramsValues)
    {
        foreach (var paramName in _parameters.Keys)
        {
            if (paramsValues.TryGetValue(paramName, out var paramValue))
                this[paramName] = paramValue;
        }

        return this;
    }

    /// <summary>
    /// Override the parameters values using the given collection of list text builders where the key
    /// is the parameter name and the selected builder's output is the parameter value
    /// </summary>
    /// <param name="paramsValues"></param>
    public ParametricTextComposer SetParametersValues(IParametricTextComposerValueSource paramsValues)
    {
        foreach (var paramName in _parameters.Keys)
        {
            if (paramsValues.TryGetParameterValue(paramName, out var paramValue))
                this[paramName] = paramValue;
        }

        return this;
    }


    /// <summary>
    /// Generate text from the template using the current values of the template parameters
    /// </summary>
    /// <returns></returns>
    public string GenerateText()
    {
        var s = new StringBuilder();

        for (var i = 0; i < _templateTextLines.Count; i++)
        {
            var stringLength = s.Length;

            foreach (var lineSegment in _templateTextLines[i].LineSegments)
            {
                if (lineSegment.IsFixed)
                    s.Append(lineSegment.SegmentText);

                else if (lineSegment.SegmentParameter is not null)
                {
                    if (AlignMultiLineParameterValues)
                        GenerateParameterText(s, stringLength, lineSegment.SegmentParameter.ParameterValue);

                    else
                        s.Append(lineSegment.SegmentParameter.ParameterValue);
                }
            }

            if (i < _templateTextLines.Count - 1)
                s.AppendLine();
        }

        return s.ToString();
    }

    /// <summary>
    /// Bind the template parameters with the given values.ToString() in the same order of parameter 
    /// use inside template text then generate the text from the template
    /// </summary>
    /// <param name="values"></param>
    /// <returns></returns>
    public string GenerateUsing(params object[] values)
    {
        var paramNames = _parameters.Select(pair => pair.Key).ToArray();

        var count = Math.Min(values.Length, paramNames.Length);

        for (var i = 0; i < count; i++)
            _parameters[paramNames[i]].ParameterValue = values[i]?.ToString() ?? string.Empty;

        return GenerateText();
    }

    /// <summary>
    /// Bind the template parameters with the given values in the same order of parameter use inside
    /// template text then generate the text from the template
    /// </summary>
    /// <param name="values"></param>
    /// <returns></returns>
    public string GenerateUsing(params string[] values)
    {
        var paramNames = _parameters.Select(pair => pair.Key).ToArray();

        var count = Math.Min(values.Length, paramNames.Length);

        for (var i = 0; i < count; i++)
            _parameters[paramNames[i]].ParameterValue = values[i] ?? string.Empty;

        return GenerateText();
    }


    /// <summary>
    /// Generate the C# source code of a class wrapping this template: private fields and
    /// public properties for each parameter, parameter set methods, a ClearBindings method,
    /// and a ToString method that generates the template text. All template objects used
    /// here are local to the call, so concurrent calls cannot interleave their parameter
    /// bindings
    /// </summary>
    /// <param name="className">The name of the generated class</param>
    /// <returns>The generated C# class source code</returns>
    public string GenerateCSharpClass(string className = "ParametricTemplate")
    {
        //Use local template objects created from the immutable template texts so
        //concurrent calls to this method cannot interleave their parameter bindings
        var csClassTemplate =
            new ParametricTextComposer("#", "#", CsClassTemplateText);

        var csClassPropertyTemplate =
            new ParametricTextComposer("#", "#", CsClassPropertyTemplateText);

        var csClassPropertySetMethodTemplate =
            new ParametricTextComposer("#", "#", CsClassPropertySetMethodTemplateText);

        csClassTemplate["left_delimiter_string"] =
            LeftDelimiter.ValueToQuotedLiteral(true);

        csClassTemplate["right_delimiter_string"] =
            RightDelimiter.ValueToQuotedLiteral(true);

        csClassTemplate["template_string"] =
            TemplateText.ValueToLiteral(true);

        var templateClassName =
            className.IsNullOrEmpty() ? "ParametricTemplate" : className;

        csClassTemplate["template_class_name"] =
            templateClassName;

        var textComposer = new LinearTextComposer();
        foreach (var parameterName in Parameters)
        {
            var text = csClassPropertyTemplate.GenerateText(
                "parameter_name", parameterName.Camelize(),
                "cs_parameter_name", parameterName.Pascalize()
            );

            textComposer
                .AppendAtNewLine(text)
                .AppendEmptyLines(1);
        }

        csClassTemplate["template_parameters"] =
            textComposer.ToString();


        textComposer.Clear();
        foreach (var parameterName in Parameters)
        {
            var text = csClassPropertySetMethodTemplate.GenerateText(
                "template_class_name", templateClassName,
                "parameter_name", parameterName.Camelize(),
                "cs_parameter_name", parameterName.Pascalize()
            );

            textComposer
                .AppendAtNewLine(text)
                .AppendEmptyLines(1);
        }

        csClassTemplate["template_parameters_set_methods"] =
            textComposer.ToString();


        textComposer.Clear();
        foreach (var parameterName in Parameters)
        {
            var text =
                $"_{parameterName.Camelize()} = string.Empty;";

            textComposer
                .AppendLineAtNewLine(text);
        }

        csClassTemplate["clear_bindings_assignments"] =
            textComposer.ToString();


        textComposer.Clear();
        foreach (var parameterName in Parameters)
        {
            var text =
                $"ParametricTextComposer[{parameterName.DoubleQuote()}] = _{parameterName.Camelize()};";

            textComposer
                .AppendAtNewLine(text);
        }

        csClassTemplate["parameters_bindings"] =
            textComposer.ToString();


        return csClassTemplate.GenerateText();
    }

    /// <summary>
    /// Get the template text of this composer (not the generated text)
    /// </summary>
    /// <returns>The template text</returns>
    public override string ToString()
    {
        return TemplateText;
    }

    /// <summary>
    /// Generate text from the template using the current values of the template
    /// parameters (same as <see cref="GenerateText()"/>) without clearing the bindings
    /// </summary>
    /// <returns>The generated text</returns>
    string ITextComposer.GenerateText()
    {
        return GenerateText();
    }

    /// <summary>
    /// Set all template parameters values to empty strings (same as
    /// <see cref="ClearBindings"/>), keeping the template text and delimiters
    /// </summary>
    void ITextComposer.ClearText()
    {
        ClearBindings();
    }
}