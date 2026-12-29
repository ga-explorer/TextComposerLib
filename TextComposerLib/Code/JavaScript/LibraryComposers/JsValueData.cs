using System.Diagnostics.CodeAnalysis;

namespace TextComposerLib.Code.JavaScript.LibraryComposers;

/// <summary>
/// Base class for value descriptions of a parsed JavaScript library. Each value has a class type and can be
/// rendered both as JavaScript and as the equivalent C# expression.
/// </summary>
public abstract class JsValueData
{
    /// <summary>The value's class type.</summary>
    public JsClassNameData ValueType { get; }


    /// <summary>
    /// Initializes the value with the given class type.
    /// </summary>
    /// <param name="valueType">The value's class type.</param>
    protected JsValueData([NotNull] JsClassNameData valueType)
    {
        ValueType = valueType;
    }

    //protected JsValueData()
    //{
    //    throw new NotImplementedException();
    //}


    /// <summary>
    /// When overridden, returns the JavaScript code of this value.
    /// </summary>
    /// <returns>The emitted JavaScript code.</returns>
    public abstract string GetJsCode();

    /// <summary>
    /// When overridden, returns the equivalent C# expression of this value.
    /// </summary>
    /// <returns>The emitted C# code.</returns>
    public abstract string GetCsCode();
}