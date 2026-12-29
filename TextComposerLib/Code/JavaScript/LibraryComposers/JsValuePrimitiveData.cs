using System.Diagnostics.CodeAnalysis;

namespace TextComposerLib.Code.JavaScript.LibraryComposers;

/// <summary>
/// A primitive value of a parsed library, wrapping a <see cref="JsPrimitiveType"/> literal expression.
/// </summary>
public class JsValuePrimitiveData :
    JsValueData
{
    /// <summary>The wrapped primitive literal expression, or null for a JavaScript null literal.</summary>
    public JsPrimitiveType? PrimitiveExpression { get; }


    /// <summary>
    /// Initializes the primitive value with the given literal expression and class type.
    /// </summary>
    /// <param name="primitiveExpression">The primitive literal expression, or null for a JavaScript null literal.</param>
    /// <param name="valueType">The value's class type.</param>
    internal JsValuePrimitiveData(JsPrimitiveType? primitiveExpression, JsClassNameData valueType)
        : base(valueType)
    {
        PrimitiveExpression = primitiveExpression;
    }


    /// <summary>
    /// Returns the wrapped primitive's JavaScript code; a null expression renders as "null".
    /// </summary>
    /// <returns>The emitted JavaScript code.</returns>
    public override string GetJsCode()
    {
        return PrimitiveExpression is null
            ? "null"
            : PrimitiveExpression.GetJsCode();
    }

    /// <summary>
    /// Returns the C# expression wrapping the primitive's C# code with the matching AsJs* extension
    /// (e.g. "(5).AsJsNumber()"); a null expression renders as "new JsObject()".
    /// </summary>
    /// <returns>The emitted C# code.</returns>
    public override string GetCsCode()
    {
        if (PrimitiveExpression is null)
            return "new JsObject()";

        var codeText = PrimitiveExpression.GetCsCode();

        return PrimitiveExpression switch
        {
            JsNumber => $"({codeText}).AsJsNumber()",
            JsBoolean => $"({codeText}).AsJsBoolean()",
            JsString => $"({codeText}).AsJsString()",
            _ => codeText
        };
    }
}