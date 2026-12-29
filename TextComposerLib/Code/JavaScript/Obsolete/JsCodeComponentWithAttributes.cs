using TextComposerLib.Text;
using TextComposerLib.Text.Linear;

namespace TextComposerLib.Code.JavaScript.Obsolete;

/// <summary>
/// An obsolete JavaScript code component rendered as a constructor call with an attributes dictionary
/// (rendered as an object literal) followed by per-attribute assignment statements. Superseded by the JsType-based API.
/// </summary>
public abstract class JsCodeComponentWithAttributes :
    JsCodeComponent
{
    /// <summary>An optional description emitted as a "// " comment above the component code.</summary>
    public string Description { get; set; }
        = string.Empty;


    /// <summary>
    /// When overridden, creates a fresh attributes dictionary for this component.
    /// </summary>
    /// <returns>The created attributes dictionary.</returns>
    protected abstract JavaScriptAttributesDictionary CreateAttributesDictionary();

    /// <summary>
    /// When overridden, fills the dictionary with attributes passed to the component's constructor.
    /// </summary>
    /// <param name="attributesDictionary">The dictionary to update.</param>
    public virtual void UpdateConstructorAttributes(JavaScriptAttributesDictionary attributesDictionary)
    {
    }

    /// <summary>
    /// When overridden, fills the dictionary with attributes assigned to the component after construction.
    /// </summary>
    /// <param name="attributesDictionary">The dictionary to update.</param>
    public virtual void UpdateComponentAttributes(JavaScriptAttributesDictionary attributesDictionary)
    {
    }

    private void GenerateConstructorCode(LinearTextComposer composer, JavaScriptAttributesDictionary attributesDictionary)
    {
        if (string.IsNullOrEmpty(JavaScriptVariableName))
        {
            composer.AppendAtNewLine(
                string.IsNullOrEmpty(DefaultParentName)
                    ? $"new {JavaScriptClassName}"
                    : $"new {DefaultParentName}.{JavaScriptClassName}"
            );
        }
        else
        {
            if (!string.IsNullOrEmpty(Description))
                composer.AppendAtNewLine(Description.PrefixTextLines("// "));

            composer.AppendAtNewLine($"const {JavaScriptVariableName}");

            composer.AppendAtNewLine(
                string.IsNullOrEmpty(DefaultParentName)
                    ? $"new {JavaScriptClassName}"
                    : $"new {DefaultParentName}.{JavaScriptClassName}"
            );
        }

        if (!attributesDictionary.ContainsNonDefaultAttributes)
        {
            //composer.Append(
            //    string.IsNullOrEmpty(parentName) 
            //        ? "()" 
            //        : $"({parentName})"
            //);

            composer.Append("()");

            return;
        }

        composer.Append("(");

        //if (!string.IsNullOrEmpty(parentName))
        //    composer.Append(parentName).Append(", ");
        
        composer.AppendLine("{")
            .IncreaseIndentation()
            .AppendAtNewLine(attributesDictionary.AttributesText)
            .DecreaseIndentation()
            .AppendAtNewLine("})");
    }
        
    private void GenerateAssignmentCode(LinearTextComposer composer, JavaScriptAttributesDictionary attributesDictionary)
    {
        foreach (var (key, value) in attributesDictionary)
            composer.AppendAtNewLine($"{JavaScriptVariableName}.{key} = {value};");
    }

    /// <summary>
    /// When overridden, emits additional code after the constructor and assignment statements.
    /// </summary>
    /// <param name="composer">The composer accumulating the code.</param>
    protected virtual void GenerateAdditionalCode(LinearTextComposer composer)
    {

    }

    /// <summary>
    /// Returns the component's JavaScript code: constructor call with attributes, per-attribute assignments,
    /// and any additional code.
    /// </summary>
    /// <returns>The emitted JavaScript code.</returns>
    public override string GetJavaScriptCode()
    {
        var composer = new LinearTextComposer();


        var constructorAttributes = CreateAttributesDictionary();

        UpdateConstructorAttributes(constructorAttributes);

        GenerateConstructorCode(composer, constructorAttributes);


        var assignmentAttributes = CreateAttributesDictionary();

        UpdateComponentAttributes(assignmentAttributes);

        if (assignmentAttributes.ContainsNonDefaultAttributes)
            GenerateAssignmentCode(composer, assignmentAttributes);


        GenerateAdditionalCode(composer);


        return composer.ToString();
    }
}