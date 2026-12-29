using TextComposerLib.Text.Parametric;

namespace TextComposerLib.Text.Linear;

/// <summary>
/// Extension methods that generate text from parametric text templates and append it
/// to a linear text composer in several line-breaking modes
/// </summary>
public static class LinearTextComposerUtils
{
    /// <summary>
    /// Generate the text of the given template with the given parameters values and append it to the given linear text composer
    /// </summary>
    /// <param name="textBuilder">The linear text composer to append to</param>
    /// <param name="template">The parametric text composer holding the template</param>
    /// <param name="parameterName">The name of the parameter to set</param>
    /// <param name="parameterValue">The value of the parameter to set</param>
    /// <returns>The same linear text composer</returns>
    public static LinearTextComposer Append(this LinearTextComposer textBuilder, ParametricTextComposer template, string parameterName, object parameterValue)
    {
        return textBuilder.Append(
            template
                .SetParametersValues(parameterName, parameterValue)
                .GenerateText()
        );
    }

    /// <summary>
    /// Generate the text of the given template with the given parameters values and append it to the given linear text composer
    /// </summary>
    /// <param name="textBuilder">The linear text composer to append to</param>
    /// <param name="template">The parametric text composer holding the template</param>
    /// <param name="parameterName">The name of the parameter to set</param>
    /// <param name="parameterValue">The value of the parameter to set</param>
    /// <returns>The same linear text composer</returns>
    public static LinearTextComposer Append(this LinearTextComposer textBuilder, ParametricTextComposer template, string parameterName, string parameterValue)
    {
        return textBuilder.Append(
            template
                .SetParametersValues(parameterName, parameterValue)
                .GenerateText()
        );
    }

    /// <summary>
    /// Generate the text of the given template with the given parameters values and append it to the given linear text composer
    /// </summary>
    /// <param name="textBuilder">The linear text composer to append to</param>
    /// <param name="template">The parametric text composer holding the template</param>
    /// <param name="parametersValues">The parameters values where even items are parameter names and odd items are their values</param>
    /// <returns>The same linear text composer</returns>
    public static LinearTextComposer Append(this LinearTextComposer textBuilder, ParametricTextComposer template, params object[] parametersValues)
    {
        var text = template.GenerateText(parametersValues);

        return textBuilder.Append(text);
    }

    /// <summary>
    /// Generate the text of the given template with the given parameters values and append it to the given linear text composer
    /// </summary>
    /// <param name="textBuilder">The linear text composer to append to</param>
    /// <param name="template">The parametric text composer holding the template</param>
    /// <param name="parametersValues">The parameters values where even items are parameter names and odd items are their values</param>
    /// <returns>The same linear text composer</returns>
    public static LinearTextComposer Append(this LinearTextComposer textBuilder, ParametricTextComposer template, params string[] parametersValues)
    {
        var text = template.GenerateText(parametersValues);

        return textBuilder.Append(text);
    }

    /// <summary>
    /// Generate the text of the given template with the given parameters values and append it to the given linear text composer
    /// </summary>
    /// <param name="textBuilder">The linear text composer to append to</param>
    /// <param name="template">The parametric text composer holding the template</param>
    /// <param name="parametersValues">The parameters values as a parameter name/value dictionary</param>
    /// <returns>The same linear text composer</returns>
    public static LinearTextComposer Append(this LinearTextComposer textBuilder, ParametricTextComposer template, IDictionary<string, string> parametersValues)
    {
        var text = template.GenerateText(parametersValues);

        return textBuilder.Append(text);
    }

    /// <summary>
    /// Generate the text of the given template with the given parameters values and append it to the given linear text composer
    /// </summary>
    /// <param name="textBuilder">The linear text composer to append to</param>
    /// <param name="template">The parametric text composer holding the template</param>
    /// <param name="parametersValues">The source of the parameters values</param>
    /// <returns>The same linear text composer</returns>
    public static LinearTextComposer Append(this LinearTextComposer textBuilder, ParametricTextComposer template, IParametricTextComposerValueSource parametersValues)
    {
        var text = template.GenerateText(parametersValues);

        return textBuilder.Append(text);
    }


    /// <summary>
    /// Generate the text of the given template with the given parameters values and append it as a full line to the given linear text composer
    /// </summary>
    /// <param name="textBuilder">The linear text composer to append to</param>
    /// <param name="template">The parametric text composer holding the template</param>
    /// <param name="parameterName">The name of the parameter to set</param>
    /// <param name="parameterValue">The value of the parameter to set</param>
    /// <returns>The same linear text composer</returns>
    public static LinearTextComposer AppendLine(this LinearTextComposer textBuilder, ParametricTextComposer template, string parameterName, object parameterValue)
    {
        return textBuilder.AppendLine(
            template
                .SetParametersValues(parameterName, parameterValue)
                .GenerateText()
        );
    }

    /// <summary>
    /// Generate the text of the given template with the given parameters values and append it as a full line to the given linear text composer
    /// </summary>
    /// <param name="textBuilder">The linear text composer to append to</param>
    /// <param name="template">The parametric text composer holding the template</param>
    /// <param name="parameterName">The name of the parameter to set</param>
    /// <param name="parameterValue">The value of the parameter to set</param>
    /// <returns>The same linear text composer</returns>
    public static LinearTextComposer AppendLine(this LinearTextComposer textBuilder, ParametricTextComposer template, string parameterName, string parameterValue)
    {
        return textBuilder.AppendLine(
            template
                .SetParametersValues(parameterName, parameterValue)
                .GenerateText()
        );
    }

    /// <summary>
    /// Generate the text of the given template with the given parameters values and append it as a full line to the given linear text composer
    /// </summary>
    /// <param name="textBuilder">The linear text composer to append to</param>
    /// <param name="template">The parametric text composer holding the template</param>
    /// <param name="parametersValues">The parameters values where even items are parameter names and odd items are their values</param>
    /// <returns>The same linear text composer</returns>
    public static LinearTextComposer AppendLine(this LinearTextComposer textBuilder, ParametricTextComposer template, params object[] parametersValues)
    {
        var text = template.GenerateText(parametersValues);

        return textBuilder.AppendLine(text);
    }

    /// <summary>
    /// Generate the text of the given template with the given parameters values and append it as a full line to the given linear text composer
    /// </summary>
    /// <param name="textBuilder">The linear text composer to append to</param>
    /// <param name="template">The parametric text composer holding the template</param>
    /// <param name="parametersValues">The parameters values where even items are parameter names and odd items are their values</param>
    /// <returns>The same linear text composer</returns>
    public static LinearTextComposer AppendLine(this LinearTextComposer textBuilder, ParametricTextComposer template, params string[] parametersValues)
    {
        var text = template.GenerateText(parametersValues);

        return textBuilder.AppendLine(text);
    }

    /// <summary>
    /// Generate the text of the given template with the given parameters values and append it as a full line to the given linear text composer
    /// </summary>
    /// <param name="textBuilder">The linear text composer to append to</param>
    /// <param name="template">The parametric text composer holding the template</param>
    /// <param name="parametersValues">The parameters values as a parameter name/value dictionary</param>
    /// <returns>The same linear text composer</returns>
    public static LinearTextComposer AppendLine(this LinearTextComposer textBuilder, ParametricTextComposer template, IDictionary<string, string> parametersValues)
    {
        var text = template.GenerateText(parametersValues);

        return textBuilder.AppendLine(text);
    }

    /// <summary>
    /// Generate the text of the given template with the given parameters values and append it as a full line to the given linear text composer
    /// </summary>
    /// <param name="textBuilder">The linear text composer to append to</param>
    /// <param name="template">The parametric text composer holding the template</param>
    /// <param name="parametersValues">The source of the parameters values</param>
    /// <returns>The same linear text composer</returns>
    public static LinearTextComposer AppendLine(this LinearTextComposer textBuilder, ParametricTextComposer template, IParametricTextComposerValueSource parametersValues)
    {
        var text = template.GenerateText(parametersValues);

        return textBuilder.AppendLine(text);
    }


    /// <summary>
    /// Generate the text of the given template with the given parameters values and append it after a new empty line to the given linear text composer
    /// </summary>
    /// <param name="textBuilder">The linear text composer to append to</param>
    /// <param name="template">The parametric text composer holding the template</param>
    /// <param name="parameterName">The name of the parameter to set</param>
    /// <param name="parameterValue">The value of the parameter to set</param>
    /// <returns>The same linear text composer</returns>
    public static LinearTextComposer AppendNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, string parameterName, object parameterValue)
    {
        return textBuilder.AppendNewLine(
            template
                .SetParametersValues(parameterName, parameterValue)
                .GenerateText()
        );
    }

    /// <summary>
    /// Generate the text of the given template with the given parameters values and append it after a new empty line to the given linear text composer
    /// </summary>
    /// <param name="textBuilder">The linear text composer to append to</param>
    /// <param name="template">The parametric text composer holding the template</param>
    /// <param name="parameterName">The name of the parameter to set</param>
    /// <param name="parameterValue">The value of the parameter to set</param>
    /// <returns>The same linear text composer</returns>
    public static LinearTextComposer AppendNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, string parameterName, string parameterValue)
    {
        return textBuilder.AppendNewLine(
            template
                .SetParametersValues(parameterName, parameterValue)
                .GenerateText()
        );
    }

    /// <summary>
    /// Generate the text of the given template with the given parameters values and append it after a new empty line to the given linear text composer
    /// </summary>
    /// <param name="textBuilder">The linear text composer to append to</param>
    /// <param name="template">The parametric text composer holding the template</param>
    /// <param name="parametersValues">The parameters values where even items are parameter names and odd items are their values</param>
    /// <returns>The same linear text composer</returns>
    public static LinearTextComposer AppendNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, params object[] parametersValues)
    {
        var text = template.GenerateText(parametersValues);

        return textBuilder.AppendNewLine(text);
    }

    /// <summary>
    /// Generate the text of the given template with the given parameters values and append it after a new empty line to the given linear text composer
    /// </summary>
    /// <param name="textBuilder">The linear text composer to append to</param>
    /// <param name="template">The parametric text composer holding the template</param>
    /// <param name="parametersValues">The parameters values where even items are parameter names and odd items are their values</param>
    /// <returns>The same linear text composer</returns>
    public static LinearTextComposer AppendNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, params string[] parametersValues)
    {
        var text = template.GenerateText(parametersValues);

        return textBuilder.AppendNewLine(text);
    }

    /// <summary>
    /// Generate the text of the given template with the given parameters values and append it after a new empty line to the given linear text composer
    /// </summary>
    /// <param name="textBuilder">The linear text composer to append to</param>
    /// <param name="template">The parametric text composer holding the template</param>
    /// <param name="parametersValues">The parameters values as a parameter name/value dictionary</param>
    /// <returns>The same linear text composer</returns>
    public static LinearTextComposer AppendNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, IDictionary<string, string> parametersValues)
    {
        var text = template.GenerateText(parametersValues);

        return textBuilder.AppendNewLine(text);
    }

    /// <summary>
    /// Generate the text of the given template with the given parameters values and append it after a new empty line to the given linear text composer
    /// </summary>
    /// <param name="textBuilder">The linear text composer to append to</param>
    /// <param name="template">The parametric text composer holding the template</param>
    /// <param name="parametersValues">The source of the parameters values</param>
    /// <returns>The same linear text composer</returns>
    public static LinearTextComposer AppendNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, IParametricTextComposerValueSource parametersValues)
    {
        var text = template.GenerateText(parametersValues);

        return textBuilder.AppendNewLine(text);
    }


    /// <summary>
    /// Generate the text of the given template with the given parameters values and append it to the given linear text composer making sure it starts at a new line
    /// </summary>
    /// <param name="textBuilder">The linear text composer to append to</param>
    /// <param name="template">The parametric text composer holding the template</param>
    /// <param name="parameterName">The name of the parameter to set</param>
    /// <param name="parameterValue">The value of the parameter to set</param>
    /// <returns>The same linear text composer</returns>
    public static LinearTextComposer AppendAtNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, string parameterName, object parameterValue)
    {
        return textBuilder.AppendAtNewLine(
            template
                .SetParametersValues(parameterName, parameterValue)
                .GenerateText()
        );
    }

    /// <summary>
    /// Generate the text of the given template with the given parameters values and append it to the given linear text composer making sure it starts at a new line
    /// </summary>
    /// <param name="textBuilder">The linear text composer to append to</param>
    /// <param name="template">The parametric text composer holding the template</param>
    /// <param name="parameterName">The name of the parameter to set</param>
    /// <param name="parameterValue">The value of the parameter to set</param>
    /// <returns>The same linear text composer</returns>
    public static LinearTextComposer AppendAtNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, string parameterName, string parameterValue)
    {
        return textBuilder.AppendAtNewLine(
            template
                .SetParametersValues(parameterName, parameterValue)
                .GenerateText()
        );
    }

    /// <summary>
    /// Generate the text of the given template with the given parameters values and append it to the given linear text composer making sure it starts at a new line
    /// </summary>
    /// <param name="textBuilder">The linear text composer to append to</param>
    /// <param name="template">The parametric text composer holding the template</param>
    /// <param name="parametersValues">The parameters values where even items are parameter names and odd items are their values</param>
    /// <returns>The same linear text composer</returns>
    public static LinearTextComposer AppendAtNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, params object[] parametersValues)
    {
        var text = template.GenerateText(parametersValues);

        return textBuilder.AppendAtNewLine(text);
    }

    /// <summary>
    /// Generate the text of the given template with the given parameters values and append it to the given linear text composer making sure it starts at a new line
    /// </summary>
    /// <param name="textBuilder">The linear text composer to append to</param>
    /// <param name="template">The parametric text composer holding the template</param>
    /// <param name="parametersValues">The parameters values where even items are parameter names and odd items are their values</param>
    /// <returns>The same linear text composer</returns>
    public static LinearTextComposer AppendAtNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, params string[] parametersValues)
    {
        var text = template.GenerateText(parametersValues);

        return textBuilder.AppendAtNewLine(text);
    }

    /// <summary>
    /// Generate the text of the given template with the given parameters values and append it to the given linear text composer making sure it starts at a new line
    /// </summary>
    /// <param name="textBuilder">The linear text composer to append to</param>
    /// <param name="template">The parametric text composer holding the template</param>
    /// <param name="parametersValues">The parameters values as a parameter name/value dictionary</param>
    /// <returns>The same linear text composer</returns>
    public static LinearTextComposer AppendAtNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, IDictionary<string, string> parametersValues)
    {
        var text = template.GenerateText(parametersValues);

        return textBuilder.AppendAtNewLine(text);
    }

    /// <summary>
    /// Generate the text of the given template with the given parameters values and append it to the given linear text composer making sure it starts at a new line
    /// </summary>
    /// <param name="textBuilder">The linear text composer to append to</param>
    /// <param name="template">The parametric text composer holding the template</param>
    /// <param name="parametersValues">The source of the parameters values</param>
    /// <returns>The same linear text composer</returns>
    public static LinearTextComposer AppendAtNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, IParametricTextComposerValueSource parametersValues)
    {
        var text = template.GenerateText(parametersValues);

        return textBuilder.AppendAtNewLine(text);
    }


    /// <summary>
    /// Generate the text of the given template with the given parameters values and append it as a full line at a new line to the given linear text composer
    /// </summary>
    /// <param name="textBuilder">The linear text composer to append to</param>
    /// <param name="template">The parametric text composer holding the template</param>
    /// <param name="parameterName">The name of the parameter to set</param>
    /// <param name="parameterValue">The value of the parameter to set</param>
    /// <returns>The same linear text composer</returns>
    public static LinearTextComposer AppendLineAtNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, string parameterName, object parameterValue)
    {
        return textBuilder.AppendLineAtNewLine(
            template
                .SetParametersValues(parameterName, parameterValue)
                .GenerateText()
        );
    }

    /// <summary>
    /// Generate the text of the given template with the given parameters values and append it as a full line at a new line to the given linear text composer
    /// </summary>
    /// <param name="textBuilder">The linear text composer to append to</param>
    /// <param name="template">The parametric text composer holding the template</param>
    /// <param name="parameterName">The name of the parameter to set</param>
    /// <param name="parameterValue">The value of the parameter to set</param>
    /// <returns>The same linear text composer</returns>
    public static LinearTextComposer AppendLineAtNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, string parameterName, string parameterValue)
    {
        return textBuilder.AppendLineAtNewLine(
            template
                .SetParametersValues(parameterName, parameterValue)
                .GenerateText()
        );
    }

    /// <summary>
    /// Generate the text of the given template with the given parameters values and append it as a full line at a new line to the given linear text composer
    /// </summary>
    /// <param name="textBuilder">The linear text composer to append to</param>
    /// <param name="template">The parametric text composer holding the template</param>
    /// <param name="parametersValues">The parameters values where even items are parameter names and odd items are their values</param>
    /// <returns>The same linear text composer</returns>
    public static LinearTextComposer AppendLineAtNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, params object[] parametersValues)
    {
        var text = template.GenerateText(parametersValues);

        return textBuilder.AppendLineAtNewLine(text);
    }

    /// <summary>
    /// Generate the text of the given template with the given parameters values and append it as a full line at a new line to the given linear text composer
    /// </summary>
    /// <param name="textBuilder">The linear text composer to append to</param>
    /// <param name="template">The parametric text composer holding the template</param>
    /// <param name="parametersValues">The parameters values where even items are parameter names and odd items are their values</param>
    /// <returns>The same linear text composer</returns>
    public static LinearTextComposer AppendLineAtNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, params string[] parametersValues)
    {
        var text = template.GenerateText(parametersValues);

        return textBuilder.AppendLineAtNewLine(text);
    }

    /// <summary>
    /// Generate the text of the given template with the given parameters values and append it as a full line at a new line to the given linear text composer
    /// </summary>
    /// <param name="textBuilder">The linear text composer to append to</param>
    /// <param name="template">The parametric text composer holding the template</param>
    /// <param name="parametersValues">The parameters values as a parameter name/value dictionary</param>
    /// <returns>The same linear text composer</returns>
    public static LinearTextComposer AppendLineAtNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, IDictionary<string, string> parametersValues)
    {
        var text = template.GenerateText(parametersValues);

        return textBuilder.AppendLineAtNewLine(text);
    }

    /// <summary>
    /// Generate the text of the given template with the given parameters values and append it as a full line at a new line to the given linear text composer
    /// </summary>
    /// <param name="textBuilder">The linear text composer to append to</param>
    /// <param name="template">The parametric text composer holding the template</param>
    /// <param name="parametersValues">The source of the parameters values</param>
    /// <returns>The same linear text composer</returns>
    public static LinearTextComposer AppendLineAtNewLine(this LinearTextComposer textBuilder, ParametricTextComposer template, IParametricTextComposerValueSource parametersValues)
    {
        var text = template.GenerateText(parametersValues);

        return textBuilder.AppendLineAtNewLine(text);
    }
}