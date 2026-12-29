using TextComposerLib.Text;

namespace TextComposerLib.Code.JavaScript.LibraryComposers;

/// <summary>
/// A value described as a constructor call of a library class, carrying the constructor's parameter values.
/// </summary>
public class JsValueClassConstructorData :
    JsValueData
{
    /// <summary>The constructor call's parameter value descriptions.</summary>
    public List<JsValueData> ParametersList { get; }
        = new List<JsValueData>();


    /// <summary>
    /// Initializes the constructor value for the given class type.
    /// </summary>
    /// <param name="valueType">The class constructed by this value.</param>
    public JsValueClassConstructorData(JsClassNameData valueType)
        : base(valueType)
    {
    }


    /// <summary>
    /// Returns the JavaScript constructor call text, e.g. "new parent.Class(arg1, arg2)".
    /// </summary>
    /// <returns>The emitted JavaScript code.</returns>
    public override string GetJsCode()
    {
        var className =
            ValueType.ClassJsFullName;

        var argumentsCode =
            ParametersList
                .Select(v => v.GetJsCode())
                .Concatenate(", ");

        return $"new {className}({argumentsCode})";
    }

    /// <summary>
    /// Returns the C# constructor call text, e.g. "new JsClass(arg1, arg2)".
    /// </summary>
    /// <returns>The emitted C# code.</returns>
    public override string GetCsCode()
    {
        var className = 
            ValueType.ClassCsName;

        var argumentsCode = 
            ParametersList
                .Select(v => v.GetCsCode())
                .Concatenate(", ");

        return $"new {className}({argumentsCode})";
    }
}