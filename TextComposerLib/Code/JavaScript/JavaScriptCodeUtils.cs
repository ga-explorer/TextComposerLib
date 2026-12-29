using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using TextComposerLib.Text;
using TextComposerLib.Text.Columns;
using TextComposerLib.Text.Linear;
using TextComposerLib.Text.Parametric;
using TextComposerLib.Text.Structured;

namespace TextComposerLib.Code.JavaScript;

/// <summary>
/// Fluent extension methods for composing JavaScript code: variable declaration/assignment (JsSet/JsLet/JsConst),
/// value construction (AsJs*), attribute value setting, and number/color/array-to-text conversions.
/// The statement-emitting extensions write to <see cref="JavaScriptCodeComposer.DefaultComposer"/>.
/// </summary>
public static class JavaScriptCodeUtils
{
    /// <summary>
    /// Emits "&lt;name&gt; = &lt;value&gt;;" on the default composer and returns a <see cref="JsBoolean"/> bound to the variable.
    /// </summary>
    /// <param name="jsVariableName">The assigned variable name.</param>
    /// <param name="jsVariableValue">The assigned boolean value.</param>
    public static JsBoolean JsSet(this string jsVariableName, JsBoolean jsVariableValue)
    {
        JavaScriptCodeComposer.DefaultComposer.CodeLine($"{jsVariableName} = {jsVariableValue.GetJsCode()};");

        return new JsBoolean(
            new JsVariableConstructor(jsVariableName),
            jsVariableValue
        );
    }

    /// <summary>
    /// Emits "&lt;name&gt; = &lt;value&gt;;" on the default composer and returns a <see cref="JsBoolean"/> bound to the variable.
    /// Value-first form of the same statement.
    /// </summary>
    /// <param name="jsVariableValue">The assigned boolean value.</param>
    /// <param name="jsVariableName">The assigned variable name.</param>
    public static JsBoolean JsSet(this JsBoolean jsVariableValue, string jsVariableName)
    {
        JavaScriptCodeComposer.DefaultComposer.CodeLine($"{jsVariableName} = {jsVariableValue.GetJsCode()};");

        return new JsBoolean(
            new JsVariableConstructor(jsVariableName),
            jsVariableValue
        );
    }

    /// <summary>
    /// Emits "&lt;name&gt; = &lt;value&gt;;" on the default composer and returns a <see cref="JsNumber"/> bound to the variable.
    /// </summary>
    /// <param name="jsVariableName">The assigned variable name.</param>
    /// <param name="jsVariableValue">The assigned number value.</param>
    public static JsNumber JsSet(this string jsVariableName, JsNumber jsVariableValue)
    {
        JavaScriptCodeComposer.DefaultComposer.CodeLine($"{jsVariableName} = {jsVariableValue.GetJsCode()};");

        return new JsNumber(
            new JsVariableConstructor(jsVariableName),
            jsVariableValue
        );
    }
        
    /// <summary>
    /// Emits "&lt;name&gt; = &lt;value&gt;;" on the default composer and returns a <see cref="JsNumber"/> bound to the variable.
    /// Value-first form of the same statement.
    /// </summary>
    /// <param name="jsVariableValue">The assigned number value.</param>
    /// <param name="jsVariableName">The assigned variable name.</param>
    public static JsNumber JsSet(this JsNumber jsVariableValue, string jsVariableName)
    {
        JavaScriptCodeComposer.DefaultComposer.CodeLine($"{jsVariableName} = {jsVariableValue.GetJsCode()};");

        return new JsNumber(
            new JsVariableConstructor(jsVariableName),
            jsVariableValue
        );
    }

    /// <summary>
    /// Emits "&lt;name&gt; = &lt;value&gt;;" on the default composer and returns a <see cref="JsString"/> bound to the variable.
    /// </summary>
    /// <param name="jsVariableName">The assigned variable name.</param>
    /// <param name="jsVariableValue">The assigned string value.</param>
    public static JsString JsSet(this string jsVariableName, JsString jsVariableValue)
    {
        JavaScriptCodeComposer.DefaultComposer.CodeLine($"{jsVariableName} = {jsVariableValue.GetJsCode()};");

        return new JsString(
            new JsVariableConstructor(jsVariableName),
            jsVariableValue
        );
    }
        
    /// <summary>
    /// Emits "&lt;name&gt; = &lt;value&gt;;" on the default composer and returns a <see cref="JsString"/> bound to the variable.
    /// Value-first form of the same statement.
    /// </summary>
    /// <param name="jsVariableValue">The assigned string value.</param>
    /// <param name="jsVariableName">The assigned variable name.</param>
    public static JsString JsSet(this JsString jsVariableValue, string jsVariableName)
    {
        JavaScriptCodeComposer.DefaultComposer.CodeLine($"{jsVariableName} = {jsVariableValue.GetJsCode()};");

        return new JsString(
            new JsVariableConstructor(jsVariableName),
            jsVariableValue
        );
    }

    /// <summary>
    /// Emits "let &lt;name&gt; = &lt;value&gt;;" on the default composer and returns a <see cref="JsBoolean"/> bound to the variable.
    /// </summary>
    /// <param name="jsVariableName">The declared variable name.</param>
    /// <param name="jsVariableValue">The assigned boolean value.</param>
    public static JsBoolean JsLet(this string jsVariableName, JsBoolean jsVariableValue)
    {
        JavaScriptCodeComposer.DefaultComposer.CodeLine($"let {jsVariableName} = {jsVariableValue.GetJsCode()};");

        return new JsBoolean(
            new JsVariableConstructor(jsVariableName),
            jsVariableValue
        );
    }
        
    /// <summary>
    /// Emits "let &lt;name&gt; = &lt;value&gt;;" on the default composer and returns a <see cref="JsBoolean"/> bound to the variable.
    /// Value-first form of the same statement.
    /// </summary>
    /// <param name="jsVariableValue">The assigned boolean value.</param>
    /// <param name="jsVariableName">The declared variable name.</param>
    public static JsBoolean JsLet(this JsBoolean jsVariableValue, string jsVariableName)
    {
        JavaScriptCodeComposer.DefaultComposer.CodeLine($"let {jsVariableName} = {jsVariableValue.GetJsCode()};");

        return new JsBoolean(
            new JsVariableConstructor(jsVariableName),
            jsVariableValue
        );
    }

    /// <summary>
    /// Emits "let &lt;name&gt; = &lt;value&gt;;" on the default composer and returns a <see cref="JsNumber"/> bound to the variable.
    /// </summary>
    /// <param name="jsVariableName">The declared variable name.</param>
    /// <param name="jsVariableValue">The assigned number value.</param>
    public static JsNumber JsLet(this string jsVariableName, JsNumber jsVariableValue)
    {
        JavaScriptCodeComposer.DefaultComposer.CodeLine($"let {jsVariableName} = {jsVariableValue.GetJsCode()};");

        return new JsNumber(
            new JsVariableConstructor(jsVariableName),
            jsVariableValue
        );
    }
        
    /// <summary>
    /// Emits "let &lt;name&gt; = &lt;value&gt;;" on the default composer and returns a <see cref="JsNumber"/> bound to the variable.
    /// Value-first form of the same statement.
    /// </summary>
    /// <param name="jsVariableValue">The assigned number value.</param>
    /// <param name="jsVariableName">The declared variable name.</param>
    public static JsNumber JsLet(this JsNumber jsVariableValue, string jsVariableName)
    {
        JavaScriptCodeComposer.DefaultComposer.CodeLine($"let {jsVariableName} = {jsVariableValue.GetJsCode()};");

        return new JsNumber(
            new JsVariableConstructor(jsVariableName),
            jsVariableValue
        );
    }

    /// <summary>
    /// Emits "let &lt;name&gt; = &lt;value&gt;;" on the default composer and returns a <see cref="JsString"/> bound to the variable.
    /// </summary>
    /// <param name="jsVariableName">The declared variable name.</param>
    /// <param name="jsVariableValue">The assigned string value.</param>
    public static JsString JsLet(this string jsVariableName, JsString jsVariableValue)
    {
        JavaScriptCodeComposer.DefaultComposer.CodeLine($"let {jsVariableName} = {jsVariableValue.GetJsCode()};");

        return new JsString(
            new JsVariableConstructor(jsVariableName),
            jsVariableValue
        );
    }

    /// <summary>
    /// Emits "let &lt;name&gt; = &lt;value&gt;;" on the default composer and returns a <see cref="JsString"/> bound to the variable.
    /// Value-first form of the same statement.
    /// </summary>
    /// <param name="jsVariableValue">The assigned string value.</param>
    /// <param name="jsVariableName">The declared variable name.</param>
    public static JsString JsLet(this JsString jsVariableValue, string jsVariableName)
    {
        JavaScriptCodeComposer.DefaultComposer.CodeLine($"let {jsVariableName} = {jsVariableValue.GetJsCode()};");

        return new JsString(
            new JsVariableConstructor(jsVariableName),
            jsVariableValue
        );
    }
        
    /// <summary>
    /// Emits "const &lt;name&gt; = &lt;value&gt;;" on the default composer and returns a <see cref="JsBoolean"/> bound to the variable.
    /// </summary>
    /// <param name="jsVariableName">The declared variable name.</param>
    /// <param name="jsVariableValue">The assigned boolean value.</param>
    public static JsBoolean JsConst(this string jsVariableName, JsBoolean jsVariableValue)
    {
        JavaScriptCodeComposer.DefaultComposer.CodeLine($"const {jsVariableName} = {jsVariableValue.GetJsCode()};");

        return new JsBoolean(
            new JsVariableConstructor(jsVariableName),
            jsVariableValue
        );
    }
        
    /// <summary>
    /// Emits "const &lt;name&gt; = &lt;value&gt;;" on the default composer and returns a <see cref="JsBoolean"/> bound to the variable.
    /// Value-first form of the same statement.
    /// </summary>
    /// <param name="jsVariableValue">The assigned boolean value.</param>
    /// <param name="jsVariableName">The declared variable name.</param>
    public static JsBoolean JsConst(this JsBoolean jsVariableValue, string jsVariableName)
    {
        JavaScriptCodeComposer.DefaultComposer.CodeLine($"const {jsVariableName} = {jsVariableValue.GetJsCode()};");

        return new JsBoolean(
            new JsVariableConstructor(jsVariableName),
            jsVariableValue
        );
    }

    /// <summary>
    /// Emits "const &lt;name&gt; = &lt;value&gt;;" on the default composer and returns a <see cref="JsNumber"/> bound to the variable.
    /// </summary>
    /// <param name="jsVariableName">The declared variable name.</param>
    /// <param name="jsVariableValue">The assigned number value.</param>
    public static JsNumber JsConst(this string jsVariableName, JsNumber jsVariableValue)
    {
        JavaScriptCodeComposer.DefaultComposer.CodeLine($"const {jsVariableName} = {jsVariableValue.GetJsCode()};");

        return new JsNumber(
            new JsVariableConstructor(jsVariableName),
            jsVariableValue
        );
    }
        
    /// <summary>
    /// Emits "const &lt;name&gt; = &lt;value&gt;;" on the default composer and returns a <see cref="JsNumber"/> bound to the variable.
    /// Value-first form of the same statement.
    /// </summary>
    /// <param name="jsVariableValue">The assigned number value.</param>
    /// <param name="jsVariableName">The declared variable name.</param>
    public static JsNumber JsConst(this JsNumber jsVariableValue, string jsVariableName)
    {
        JavaScriptCodeComposer.DefaultComposer.CodeLine($"const {jsVariableName} = {jsVariableValue.GetJsCode()};");

        return new JsNumber(
            new JsVariableConstructor(jsVariableName),
            jsVariableValue
        );
    }

    /// <summary>
    /// Emits "const &lt;name&gt; = &lt;value&gt;;" on the default composer and returns a <see cref="JsString"/> bound to the variable.
    /// </summary>
    /// <param name="jsVariableName">The declared variable name.</param>
    /// <param name="jsVariableValue">The assigned string value.</param>
    public static JsString JsConst(this string jsVariableName, JsString jsVariableValue)
    {
        JavaScriptCodeComposer.DefaultComposer.CodeLine($"const {jsVariableName} = {jsVariableValue.GetJsCode()};");

        return new JsString(
            new JsVariableConstructor(jsVariableName),
            jsVariableValue
        );
    }
        
    /// <summary>
    /// Emits "const &lt;name&gt; = &lt;value&gt;;" on the default composer and returns a <see cref="JsString"/> bound to the variable.
    /// Value-first form of the same statement.
    /// </summary>
    /// <param name="jsVariableValue">The assigned string value.</param>
    /// <param name="jsVariableName">The declared variable name.</param>
    public static JsString JsConst(this JsString jsVariableValue, string jsVariableName)
    {
        JavaScriptCodeComposer.DefaultComposer.CodeLine($"const {jsVariableName} = {jsVariableValue.GetJsCode()};");

        return new JsString(
            new JsVariableConstructor(jsVariableName),
            jsVariableValue
        );
    }


    /// <summary>
    /// Wraps a boolean literal in a <see cref="JsBoolean"/>.
    /// </summary>
    /// <param name="literalValue">The boolean literal value.</param>
    public static JsBoolean AsJsBoolean(this bool literalValue)
    {
        return new JsBoolean(literalValue);
    }

    /// <summary>
    /// Converts text into a <see cref="JsBoolean"/>: "true"/"false" become literals, other text becomes raw JavaScript code.
    /// </summary>
    /// <param name="jsTextCode">The text to convert.</param>
    public static JsBoolean AsJsBoolean(this string jsTextCode)
    {
        return jsTextCode;
    }

    /// <summary>
    /// Converts any <see cref="JsType"/> value into a <see cref="JsBoolean"/>, re-parsing its emitted code when needed.
    /// </summary>
    /// <param name="value">The value to convert.</param>
    public static JsBoolean AsJsBoolean(this JsType value)
    {
        return value is JsBoolean typedValue ? typedValue : value.GetJsCode().AsJsBoolean();
    }

    /// <summary>
    /// Wraps a byte literal in a <see cref="JsNumber"/>.
    /// </summary>
    /// <param name="literalValue">The numeric literal value.</param>
    public static JsNumber AsJsNumber(this byte literalValue)
    {
        return new JsNumber(literalValue);
    }
        
    /// <summary>
    /// Wraps a short literal in a <see cref="JsNumber"/>.
    /// </summary>
    /// <param name="literalValue">The numeric literal value.</param>
    public static JsNumber AsJsNumber(this short literalValue)
    {
        return new JsNumber(literalValue);
    }
        
    /// <summary>
    /// Wraps an unsigned short literal in a <see cref="JsNumber"/>.
    /// </summary>
    /// <param name="literalValue">The numeric literal value.</param>
    public static JsNumber AsJsNumber(this ushort literalValue)
    {
        return new JsNumber(literalValue);
    }
        
    /// <summary>
    /// Wraps an int literal in a <see cref="JsNumber"/>.
    /// </summary>
    /// <param name="literalValue">The numeric literal value.</param>
    public static JsNumber AsJsNumber(this int literalValue)
    {
        return new JsNumber(literalValue);
    }

    /// <summary>
    /// Wraps an unsigned int literal in a <see cref="JsNumber"/>.
    /// </summary>
    /// <param name="literalValue">The numeric literal value.</param>
    public static JsNumber AsJsNumber(this uint literalValue)
    {
        return new JsNumber(literalValue);
    }

    /// <summary>
    /// Wraps a long literal in a <see cref="JsNumber"/>.
    /// </summary>
    /// <param name="literalValue">The numeric literal value.</param>
    public static JsNumber AsJsNumber(this long literalValue)
    {
        return new JsNumber(literalValue);
    }

    /// <summary>
    /// Wraps an unsigned long literal in a <see cref="JsNumber"/>.
    /// </summary>
    /// <param name="literalValue">The numeric literal value.</param>
    public static JsNumber AsJsNumber(this ulong literalValue)
    {
        return new JsNumber(literalValue);
    }

    /// <summary>
    /// Wraps a float literal in a <see cref="JsNumber"/>.
    /// </summary>
    /// <param name="literalValue">The numeric literal value.</param>
    public static JsNumber AsJsNumber(this float literalValue)
    {
        return new JsNumber(literalValue);
    }

    /// <summary>
    /// Wraps a double literal in a <see cref="JsNumber"/>.
    /// </summary>
    /// <param name="literalValue">The numeric literal value.</param>
    public static JsNumber AsJsNumber(this double literalValue)
    {
        return new JsNumber(literalValue);
    }

    /// <summary>
    /// Converts text into a <see cref="JsNumber"/>: "NaN"/"Infinity" forms and numeric text become literals, other text becomes raw JavaScript code.
    /// </summary>
    /// <param name="jsTextCode">The text to convert.</param>
    public static JsNumber AsJsNumber(this string jsTextCode)
    {
        return jsTextCode;
    }
        
    /// <summary>
    /// Wraps a .NET string in a <see cref="JsString"/> literal.
    /// </summary>
    /// <param name="literalValue">The unescaped string literal value.</param>
    public static JsString AsJsString(this string literalValue)
    {
        return new JsString(literalValue);
    }
        
    /// <summary>
    /// Creates a <see cref="JsObject"/> object literal from a properties dictionary.
    /// </summary>
    /// <param name="propertiesDictionary">The property name/value pairs of the object.</param>
    public static JsObject AsJsObject(this IReadOnlyDictionary<string, JsType> propertiesDictionary)
    {
        return new JsObject(propertiesDictionary);
    }
        
    /// <summary>
    /// Wraps raw JavaScript source text in a <see cref="JsTextCode"/>.
    /// </summary>
    /// <param name="jsTextCode">Raw JavaScript source text.</param>
    public static JsTextCode AsJsTextCode(this string jsTextCode)
    {
        return new JsTextCode(jsTextCode);
    }


    /// <summary>
    /// Returns a <see cref="JsTextCode"/> referencing the variable with the given name, optionally carrying the variable's assigned value code.
    /// </summary>
    /// <param name="jsVariableName">The referenced variable name.</param>
    /// <param name="jsVariableValue">The value assigned to the variable, if any.</param>
    public static JsType AsJsTypeVariable(this string jsVariableName, JsType? jsVariableValue = null)
    {
        return new JsTextCode(
            new JsVariableConstructor(jsVariableName),
            jsVariableValue is null ? null : new JsTextCode(jsVariableValue.GetJsCode())
        );
    }

    /// <summary>
    /// Returns a <see cref="JsBoolean"/> referencing the variable with the given name.
    /// </summary>
    /// <param name="jsVariableName">The referenced variable name.</param>
    /// <param name="jsVariableValue">Unused; kept for signature symmetry with the other AsJs*Variable methods.</param>
    public static JsBoolean AsJsBooleanVariable(this string jsVariableName, JsString? jsVariableValue = null)
    {
        return new JsBoolean(
            new JsVariableConstructor(jsVariableName)
        );
    }

    /// <summary>
    /// Returns a <see cref="JsNumber"/> referencing the variable with the given name, optionally carrying the assigned value.
    /// </summary>
    /// <param name="jsVariableName">The referenced variable name.</param>
    /// <param name="jsVariableValue">The value assigned to the variable, if any.</param>
    public static JsNumber AsJsNumberVariable(this string jsVariableName, JsNumber? jsVariableValue = null)
    {
        return new JsNumber(
            new JsVariableConstructor(jsVariableName),
            jsVariableValue
        );
    }
        
    /// <summary>
    /// Returns a <see cref="JsString"/> referencing the variable with the given name, optionally carrying the assigned value.
    /// </summary>
    /// <param name="jsVariableName">The referenced variable name.</param>
    /// <param name="jsVariableValue">The value assigned to the variable, if any.</param>
    public static JsString AsJsStringVariable(this string jsVariableName, JsString? jsVariableValue = null)
    {
        return new JsString(
            new JsVariableConstructor(jsVariableName),
            jsVariableValue
        );
    }
        
    /// <summary>
    /// Returns a <see cref="JsObject"/> referencing the variable with the given name, optionally carrying the assigned value.
    /// </summary>
    /// <param name="jsVariableName">The referenced variable name.</param>
    /// <param name="jsVariableValue">The value assigned to the variable, if any.</param>
    public static JsObject AsJsObjectVariable(this string jsVariableName, JsObject? jsVariableValue = null)
    {
        return new JsObject(
            new JsVariableConstructor(jsVariableName),
            jsVariableValue
        );
    }
        
    /// <summary>
    /// Returns a <see cref="JsArray"/> referencing the variable with the given name, optionally carrying the assigned value.
    /// </summary>
    /// <param name="jsVariableName">The referenced variable name.</param>
    /// <param name="jsVariableValue">The value assigned to the variable, if any.</param>
    public static JsArray AsJsArrayVariable(this string jsVariableName, JsArray? jsVariableValue = null)
    {
        return new JsArray(
            new JsVariableConstructor(jsVariableName),
            jsVariableValue
        );
    }
        
    /// <summary>
    /// Returns a <see cref="JsFloat32Array"/> referencing the variable with the given name, optionally carrying the assigned value.
    /// </summary>
    /// <param name="jsVariableName">The referenced variable name.</param>
    /// <param name="jsVariableValue">The value assigned to the variable, if any.</param>
    public static JsFloat32Array AsJsFloat32ArrayVariable(this string jsVariableName, JsFloat32Array? jsVariableValue = null)
    {
        return new JsFloat32Array(
            new JsVariableConstructor(jsVariableName),
            jsVariableValue
        );
    }


    /// <summary>
    /// Sets the attribute with the given key to the double's text (general format), with default text "0".
    /// </summary>
    /// <param name="composer">The attributes dictionary.</param>
    /// <param name="key">The attribute key.</param>
    /// <param name="value">The attribute value.</param>
    /// <returns>The dictionary, for chaining.</returns>
    public static JavaScriptAttributesDictionary SetValue(this JavaScriptAttributesDictionary composer, string key, double value)
    {
        composer.SetTextValue(
            key,
            value.ToString("G"),
            "0"
        );

        return composer;
    }

    /// <summary>
    /// Sets the attribute with the given key to the double's text (general format), with the given default text.
    /// </summary>
    /// <param name="composer">The attributes dictionary.</param>
    /// <param name="key">The attribute key.</param>
    /// <param name="value">The attribute value.</param>
    /// <param name="valueDefault">The default value rendered when the value equals it.</param>
    /// <returns>The dictionary, for chaining.</returns>
    public static JavaScriptAttributesDictionary SetValue(this JavaScriptAttributesDictionary composer, string key, double value, double valueDefault)
    {
        composer.SetTextValue(
            key, 
            value.ToString("G"), 
            valueDefault.ToString("G")
        );

        return composer;
    }

    /// <summary>
    /// Sets the attribute with the given key to a JavaScript numbers array literal "[n1, n2, ...]" built from the integers.
    /// </summary>
    /// <param name="composer">The attributes dictionary.</param>
    /// <param name="key">The attribute key.</param>
    /// <param name="value">The integers to render.</param>
    /// <param name="valueDefault">The default text for the attribute.</param>
    /// <returns>The dictionary, for chaining.</returns>
    public static JavaScriptAttributesDictionary SetNumbersArrayValue(this JavaScriptAttributesDictionary composer, string key, IEnumerable<int> value, string valueDefault)
    {
        composer.SetTextValue(
            key, 
            value.ToJavaScriptNumbersArrayText(), 
            valueDefault
        );

        return composer;
    }

    /// <summary>
    /// Sets the attribute with the given key to a JavaScript numbers array literal "[n1, n2, ...]" built from the doubles.
    /// </summary>
    /// <param name="composer">The attributes dictionary.</param>
    /// <param name="key">The attribute key.</param>
    /// <param name="value">The doubles to render.</param>
    /// <param name="valueDefault">The default text for the attribute.</param>
    /// <returns>The dictionary, for chaining.</returns>
    public static JavaScriptAttributesDictionary SetNumbersArrayValue(this JavaScriptAttributesDictionary composer, string key, IEnumerable<double> value, string valueDefault)
    {
        composer.SetTextValue(
            key, 
            value.ToJavaScriptNumbersArrayText(), 
            valueDefault
        );

        return composer;
    }

    /// <summary>
    /// Sets the attribute with the given key to the integer's text, with default text "0".
    /// </summary>
    /// <param name="composer">The attributes dictionary.</param>
    /// <param name="key">The attribute key.</param>
    /// <param name="value">The attribute value.</param>
    /// <returns>The dictionary, for chaining.</returns>
    public static JavaScriptAttributesDictionary SetValue(this JavaScriptAttributesDictionary composer, string key, int value)
    {
        composer.SetTextValue(
            key,
            value.ToString(),
            "0"
        );

        return composer;
    }

    /// <summary>
    /// Sets the attribute with the given key to the integer's text, with the given default text.
    /// </summary>
    /// <param name="composer">The attributes dictionary.</param>
    /// <param name="key">The attribute key.</param>
    /// <param name="value">The attribute value.</param>
    /// <param name="valueDefault">The default value rendered when the value equals it.</param>
    /// <returns>The dictionary, for chaining.</returns>
    public static JavaScriptAttributesDictionary SetValue(this JavaScriptAttributesDictionary composer, string key, int value, int valueDefault)
    {
        composer.SetTextValue(
            key, 
            value.ToString(), 
            valueDefault.ToString()
        );

        return composer;
    }

    /// <summary>
    /// Sets the attribute with the given key to "true" or "false".
    /// </summary>
    /// <param name="composer">The attributes dictionary.</param>
    /// <param name="key">The attribute key.</param>
    /// <param name="value">The attribute value.</param>
    /// <returns>The dictionary, for chaining.</returns>
    public static JavaScriptAttributesDictionary SetValue(this JavaScriptAttributesDictionary composer, string key, bool value)
    {
        composer.SetTextValue(key, value ? "true" : "false");

        return composer;
    }

    /// <summary>
    /// Sets the attribute with the given key to "true" or "false", with the given default text.
    /// </summary>
    /// <param name="composer">The attributes dictionary.</param>
    /// <param name="key">The attribute key.</param>
    /// <param name="value">The attribute value.</param>
    /// <param name="valueDefault">The default value rendered when the value equals it.</param>
    /// <returns>The dictionary, for chaining.</returns>
    public static JavaScriptAttributesDictionary SetValue(this JavaScriptAttributesDictionary composer, string key, bool value, bool valueDefault)
    {
        composer.SetTextValue(
            key, 
            value ? "true" : "false",
            valueDefault ? "true" : "false"
        );

        return composer;
    }

    /// <summary>
    /// Sets the attribute with the given key to the color's RGB hex literal (e.g. "0x00ff00").
    /// </summary>
    /// <param name="composer">The attributes dictionary.</param>
    /// <param name="key">The attribute key.</param>
    /// <param name="value">The color value.</param>
    /// <returns>The dictionary, for chaining.</returns>
    public static JavaScriptAttributesDictionary SetRgbHexValue(this JavaScriptAttributesDictionary composer, string key, Color value)
    {
        composer.SetTextValue(
            key,
            value.ToJavaScriptRgbHexText()
        );

        return composer;
    }

    /// <summary>
    /// Sets the attribute with the given key to the color's RGB hex literal, with the given default color literal.
    /// </summary>
    /// <param name="composer">The attributes dictionary.</param>
    /// <param name="key">The attribute key.</param>
    /// <param name="value">The color value.</param>
    /// <param name="valueDefault">The default color rendered when the value equals it.</param>
    /// <returns>The dictionary, for chaining.</returns>
    public static JavaScriptAttributesDictionary SetRgbHexValue(this JavaScriptAttributesDictionary composer, string key, Color value, Color valueDefault)
    {
        composer.SetTextValue(
            key,
            value.ToJavaScriptRgbHexText(),
            valueDefault.ToJavaScriptRgbHexText()
        );

        return composer;
    }

    /// <summary>
    /// Sets the attribute with the given key to the color's normalized RGB numbers array literal "[r, g, b]" (components in 0..1).
    /// </summary>
    /// <param name="composer">The attributes dictionary.</param>
    /// <param name="key">The attribute key.</param>
    /// <param name="value">The color value.</param>
    /// <returns>The dictionary, for chaining.</returns>
    public static JavaScriptAttributesDictionary SetRgbNumbersArrayValue(this JavaScriptAttributesDictionary composer, string key, Color value)
    {
        composer.SetTextValue(
            key,
            value.ToJavaScriptRgbNumbersArrayText()
        );

        return composer;
    }

    /// <summary>
    /// Sets the attribute with the given key to the color's normalized RGB numbers array literal, with the given default color literal.
    /// </summary>
    /// <param name="composer">The attributes dictionary.</param>
    /// <param name="key">The attribute key.</param>
    /// <param name="value">The color value.</param>
    /// <param name="valueDefault">The default color rendered when the value equals it.</param>
    /// <returns>The dictionary, for chaining.</returns>
    public static JavaScriptAttributesDictionary SetRgbNumbersArrayValue(this JavaScriptAttributesDictionary composer, string key, Color value, Color valueDefault)
    {
        composer.SetTextValue(
            key,
            value.ToJavaScriptRgbNumbersArrayText(),
            valueDefault.ToJavaScriptRgbNumbersArrayText()
        );

        return composer;
    }

    /// <summary>
    /// Sets the attribute with the given key to the color's normalized RGBA numbers array literal "[r, g, b, a]", with the given default color literal.
    /// </summary>
    /// <param name="composer">The attributes dictionary.</param>
    /// <param name="key">The attribute key.</param>
    /// <param name="value">The color value.</param>
    /// <param name="valueDefault">The default color rendered when the value equals it.</param>
    /// <returns>The dictionary, for chaining.</returns>
    public static JavaScriptAttributesDictionary SetRgbaNumbersArrayValue(this JavaScriptAttributesDictionary composer, string key, Color value, Color valueDefault)
    {
        composer.SetTextValue(
            key,
            value.ToJavaScriptRgbaNumbersArrayText(),
            valueDefault.ToJavaScriptRgbaNumbersArrayText()
        );

        return composer;
    }

    /// <summary>
    /// Sets the attribute with the given key to the color's normalized RGBA numbers array literal "[r, g, b, a]" (components in 0..1).
    /// </summary>
    /// <param name="composer">The attributes dictionary.</param>
    /// <param name="key">The attribute key.</param>
    /// <param name="value">The color value.</param>
    /// <returns>The dictionary, for chaining.</returns>
    public static JavaScriptAttributesDictionary SetRgbaNumbersArrayValue(this JavaScriptAttributesDictionary composer, string key, Color value)
    {
        composer.SetTextValue(
            key,
            value.ToJavaScriptRgbaNumbersArrayText()
        );

        return composer;
    }

        
    #region Number Values Conversion
    /// <summary>
    /// Renders the integers as a single-line JavaScript array literal "[n1, n2, ...]".
    /// </summary>
    /// <param name="numbersList">The integers to render.</param>
    /// <returns>The array literal text.</returns>
    public static string ToJavaScriptNumbersArrayText(this IEnumerable<int> numbersList)
        => numbersList
            .Select(n => n.ToString())
            .Concatenate(", ", "[", "]");

    /// <summary>
    /// Renders the integers as a multi-line, column-aligned JavaScript array literal with the given number of values per line.
    /// </summary>
    /// <param name="numbersList">The integers to render.</param>
    /// <param name="valuesPerLine">Number of values placed on each line.</param>
    /// <returns>The array literal text.</returns>
    public static string ToJavaScriptNumbersArrayText(this IEnumerable<int> numbersList, int valuesPerLine)
    {
        var textArray = new List<string>[valuesPerLine];

        for (var i = 0; i < valuesPerLine; i++)
            textArray[i] = new List<string>();

        var col = 0;
        foreach (var value in numbersList)
        {
            textArray[col].Add(value.ToString());

            col++;
            if (col >= valuesPerLine) col = 0;
        }

        var table = new TextColumnsComposer(textArray);

        return new LinearTextComposer()
            .AppendLine("[")
            .IncreaseIndentation()
            .AppendAtNewLine(table.ToString())
            .DecreaseIndentation()
            .AppendAtNewLine("]")
            .ToString();
    }

    /// <summary>
    /// Renders the integers as a multi-line, column-aligned JavaScript array literal with the given number of values per line
    /// and a per-row comment column carrying the row index.
    /// </summary>
    /// <param name="numbersList">The integers to render.</param>
    /// <param name="valuesPerLine">Number of values placed on each line.</param>
    /// <param name="commentPrefix">Prefix of the row comment.</param>
    /// <returns>The array literal text.</returns>
    public static string ToJavaScriptNumbersArrayText(this IEnumerable<int> numbersList, int valuesPerLine, string commentPrefix)
    {
        var textArray = new List<string>[valuesPerLine + 1];

        for (var i = 0; i < valuesPerLine; i++)
            textArray[i] = new List<string>();

        var col = 0;
        var row = 0;
        foreach (var value in numbersList)
        {
            textArray[col].Add(value.ToString());

            col++;
            if (col >= valuesPerLine)
            {
                textArray[valuesPerLine].Add( 
                    commentPrefix + row
                );

                col = 0;
                row++;
            }
        }

        var table = new TextColumnsComposer(textArray);

        return new LinearTextComposer()
            .AppendLine("[")
            .IncreaseIndentation()
            .AppendAtNewLine(table.ToString())
            .DecreaseIndentation()
            .AppendAtNewLine("]")
            .ToString();
    }

    /// <summary>
    /// Renders the doubles as a single-line JavaScript array literal "[n1, n2, ...]" (general format).
    /// </summary>
    /// <param name="numbersList">The doubles to render.</param>
    /// <returns>The array literal text.</returns>
    public static string ToJavaScriptNumbersArrayText(this IEnumerable<double> numbersList)
    {
        return numbersList
            .Select(n => n.ToString("G"))
            .Concatenate(", ", "[", "]");
    }

    /// <summary>
    /// Renders the doubles as a multi-line, column-aligned JavaScript array literal with the given number of values per line.
    /// </summary>
    /// <param name="numbersList">The doubles to render.</param>
    /// <param name="valuesPerLine">Number of values placed on each line.</param>
    /// <returns>The array literal text.</returns>
    public static string ToJavaScriptNumbersArrayText(this IEnumerable<double> numbersList, int valuesPerLine)
    {
        var textArray = new List<string>[valuesPerLine];

        for (var i = 0; i < valuesPerLine; i++)
            textArray[i] = new List<string>();

        var col = 0;
        foreach (var value in numbersList)
        {
            textArray[col].Add(value.ToString("G"));

            col++;
            if (col >= valuesPerLine) col = 0;
        }

        var table = new TextColumnsComposer(textArray);

        return new LinearTextComposer()
            .AppendLine("[")
            .IncreaseIndentation()
            .AppendAtNewLine(table.ToString())
            .DecreaseIndentation()
            .AppendAtNewLine("]")
            .ToString();
    }

    /// <summary>
    /// Renders the doubles as a multi-line, column-aligned JavaScript array literal with the given number of values per line
    /// and a per-row comment column carrying the row index.
    /// </summary>
    /// <param name="numbersList">The doubles to render.</param>
    /// <param name="valuesPerLine">Number of values placed on each line.</param>
    /// <param name="commentPrefix">Prefix of the row comment.</param>
    /// <returns>The array literal text.</returns>
    public static string ToJavaScriptNumbersArrayText(this IEnumerable<double> numbersList, int valuesPerLine, string commentPrefix)
    {
        var textArray = new List<string>[valuesPerLine + 1];

        for (var i = 0; i < valuesPerLine; i++)
            textArray[i] = new List<string>();

        var col = 0;
        var row = 0;
        foreach (var value in numbersList)
        {
            textArray[col].Add(value.ToString("G"));

            col++;
            if (col >= valuesPerLine)
            {
                textArray[valuesPerLine].Add( 
                    commentPrefix + row
                );

                col = 0;
                row++;
            }
        }

        var table = new TextColumnsComposer(textArray);

        return new LinearTextComposer()
            .AppendLine("[")
            .IncreaseIndentation()
            .AppendAtNewLine(table.ToString())
            .DecreaseIndentation()
            .AppendAtNewLine("]")
            .ToString();
    }
    #endregion


    #region Color Values Conversion
    /// <summary>
    /// Returns the color as a packed RGB integer (r + g*256 + b*65536).
    /// </summary>
    /// <param name="color">The color to convert.</param>
    /// <returns>The packed RGB integer value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int ToJavaScriptRgbInteger(this Color color)
    {
        return color.R + (color.G << 8) + (color.B << 16);
    }

    /// <summary>
    /// Returns the color as a hex literal of the form "0xrrggbb".
    /// </summary>
    /// <param name="color">The color to convert.</param>
    /// <returns>The hex literal text.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string ToJavaScriptRgbHexText(this Color color)
    {
        var colorValue = color.R + (color.G << 8) + (color.B << 16);

        return $"0x{colorValue:x6}";
    }


    /// <summary>
    /// Returns the color components normalized to 0..1 as "[r, g, b]".
    /// </summary>
    /// <param name="color">The color to convert.</param>
    /// <returns>The normalized RGB components.</returns>
    public static double[] ToJavaScriptRgbNumbersArray(this Color color)
    {
        const double d = 1.0d / 255;

        return new[]
        {
            d * color.R,
            d * color.G,
            d * color.B
        };
    }

    /// <summary>
    /// Returns the color components normalized to 0..1 as "[r, g, b, a]".
    /// </summary>
    /// <param name="color">The color to convert.</param>
    /// <returns>The normalized RGBA components.</returns>
    public static double[] ToJavaScriptRgbaNumbersArray(this Color color)
    {
        const double d = 1.0d / 255;

        return new[]
        {
            d * color.R,
            d * color.G,
            d * color.B,
            d * color.A
        };
    }

    /// <summary>
    /// Flattens the colors into a single array of RGB components normalized to 0..1 ("[r1, g1, b1, r2, ...]").
    /// </summary>
    /// <param name="colorsList">The colors to convert.</param>
    /// <returns>The flattened normalized RGB components.</returns>
    public static double[] ToJavaScriptRgbNumbersArray(this IEnumerable<Color> colorsList)
    {
        var numbersList = new List<double>();

        const double d = 1.0d / 255;
        var i = 0;
        foreach (var color in colorsList)
        {
            numbersList[i] = d * color.R;
            numbersList[i + 1] = d * color.G;
            numbersList[i + 2] = d * color.B;

            i += 3;
        }

        return numbersList.ToArray();
    }

    /// <summary>
    /// Flattens the colors into a single array of RGBA components normalized to 0..1 ("[r1, g1, b1, a1, r2, ...]").
    /// </summary>
    /// <param name="colorsList">The colors to convert.</param>
    /// <returns>The flattened normalized RGBA components.</returns>
    public static double[] ToJavaScriptRgbaNumbersArray(this IEnumerable<Color> colorsList)
    {
        var numbersList = new List<double>();

        const double d = 1.0d / 255;
        var i = 0;
        foreach (var color in colorsList)
        {
            numbersList[i] = d * color.R;
            numbersList[i + 1] = d * color.G;
            numbersList[i + 2] = d * color.B;
            numbersList[i + 3] = d * color.A;

            i += 4;
        }

        return numbersList.ToArray();
    }


    /// <summary>
    /// Renders the color as a JavaScript array literal of normalized RGB components "[r, g, b]" (0..1).
    /// </summary>
    /// <param name="color">The color to render.</param>
    /// <returns>The array literal text.</returns>
    public static string ToJavaScriptRgbNumbersArrayText(this Color color)
    {
        const double d = 1.0d / 255;

        return new StringBuilder()
            .Append('[')
            .Append((d * color.R).ToString("G"))
            .Append(',')
            .Append((d * color.G).ToString("G"))
            .Append(',')
            .Append((d * color.B).ToString("G"))
            .Append(']')
            .ToString();
    }

    /// <summary>
    /// Renders the color as a JavaScript array literal of normalized RGBA components "[r, g, b, a]" (0..1).
    /// </summary>
    /// <param name="color">The color to render.</param>
    /// <returns>The array literal text.</returns>
    public static string ToJavaScriptRgbaNumbersArrayText(this Color color)
    {
        const double d = 1.0d / 255;

        return new StringBuilder()
            .Append('[')
            .Append((d * color.R).ToString("G"))
            .Append(',')
            .Append((d * color.G).ToString("G"))
            .Append(',')
            .Append((d * color.B).ToString("G"))
            .Append(',')
            .Append((d * color.A).ToString("G"))
            .Append(']')
            .ToString();
    }

    /// <summary>
    /// Renders the colors as a multi-line, column-aligned JavaScript array literal of normalized RGB components.
    /// </summary>
    /// <param name="colorsList">The colors to render.</param>
    /// <returns>The array literal text.</returns>
    public static string ToJavaScriptRgbNumbersArrayText(this IEnumerable<Color> colorsList)
    {
        var colorsArray = colorsList.ToArray();

        if (colorsArray.Length == 0)
            return "[]";

        var textArray = new string[colorsArray.Length, 3];

        const double d = 1.0d / 255;
        var i = 0;
        var iMax = colorsArray.Length - 1;
        foreach (var color in colorsArray)
        {
            textArray[i, 0] = (d * color.R).ToString("G") + ", ";
            textArray[i, 1] = (d * color.G).ToString("G") + ", ";
            textArray[i, 2] = i < iMax
                ? (d * color.B).ToString("G") + ","
                : (d * color.B).ToString("G");

            i++;
        }

        var table = new TextColumnsComposer(textArray);

        return new LinearTextComposer()
            .AppendLine("[")
            .IncreaseIndentation()
            .AppendAtNewLine(table.ToString())
            .DecreaseIndentation()
            .AppendAtNewLine("]")
            .ToString();
    }

    /// <summary>
    /// Renders the colors as a multi-line, column-aligned JavaScript array literal of normalized RGB components,
    /// with a per-color comment column carrying the color index.
    /// </summary>
    /// <param name="colorsList">The colors to render.</param>
    /// <param name="commentPrefix">Prefix of the per-color comment.</param>
    /// <returns>The array literal text.</returns>
    public static string ToJavaScriptRgbNumbersArrayText(this IEnumerable<Color> colorsList, string commentPrefix)
    {
        var colorsArray = colorsList.ToArray();

        if (colorsArray.Length == 0)
            return "[]";

        var textArray = new string[colorsArray.Length, 4];

        const double d = 1.0d / 255;
        var i = 0;
        var iMax = colorsArray.Length - 1;
        foreach (var color in colorsArray)
        {
            textArray[i, 0] = (d * color.R).ToString("G") + ", ";
            textArray[i, 1] = (d * color.G).ToString("G") + ", ";
            textArray[i, 2] = i < iMax
                ? (d * color.B).ToString("G") + ","
                : (d * color.B).ToString("G");
            textArray[i, 3] = commentPrefix + i;

            i++;
        }

        var table = new TextColumnsComposer(textArray);

        return new LinearTextComposer()
            .AppendLine("[")
            .IncreaseIndentation()
            .AppendAtNewLine(table.ToString())
            .DecreaseIndentation()
            .AppendAtNewLine("]")
            .ToString();
    }

    /// <summary>
    /// Renders the colors as a multi-line, column-aligned JavaScript array literal of normalized RGBA components.
    /// </summary>
    /// <param name="colorsList">The colors to render.</param>
    /// <returns>The array literal text.</returns>
    public static string ToJavaScriptRgbaNumbersArrayText(this IEnumerable<Color> colorsList)
    {
        var colorsArray = colorsList.ToArray();

        if (colorsArray.Length == 0)
            return "[]";

        var textArray = new string[colorsArray.Length, 4];

        const double d = 1.0d / 255;
        var i = 0;
        var iMax = colorsArray.Length - 1;
        foreach (var color in colorsArray)
        {
            textArray[i, 0] = (d * color.R).ToString("G") + ", ";
            textArray[i, 1] = (d * color.G).ToString("G") + ", ";
            textArray[i, 2] = (d * color.B).ToString("G") + ", ";
            textArray[i, 3] = i < iMax
                ? (d * color.A).ToString("G") + ","
                : (d * color.A).ToString("G");

            i++;
        }

        var table = new TextColumnsComposer(textArray);

        return new LinearTextComposer()
            .AppendLine("[")
            .IncreaseIndentation()
            .AppendAtNewLine(table.ToString())
            .DecreaseIndentation()
            .AppendAtNewLine("]")
            .ToString();
    }

    /// <summary>
    /// Renders the colors as a multi-line, column-aligned JavaScript array literal of normalized RGBA components,
    /// with a per-color comment column carrying the color index.
    /// </summary>
    /// <param name="colorsList">The colors to render.</param>
    /// <param name="commentPrefix">Prefix of the per-color comment.</param>
    /// <returns>The array literal text.</returns>
    public static string ToJavaScriptRgbaNumbersArrayText(this IEnumerable<Color> colorsList, string commentPrefix)
    {
        var colorsArray = colorsList.ToArray();

        if (colorsArray.Length == 0)
            return "[]";

        var textArray = new string[colorsArray.Length, 5];

        const double d = 1.0d / 255;
        var i = 0;
        var iMax = colorsArray.Length - 1;
        foreach (var color in colorsArray)
        {
            textArray[i, 0] = (d * color.R).ToString("G") + ", ";
            textArray[i, 1] = (d * color.G).ToString("G") + ", ";
            textArray[i, 2] = (d * color.B).ToString("G") + ", ";
            textArray[i, 3] = i < iMax
                ? (d * color.A).ToString("G") + ","
                : (d * color.A).ToString("G");
            textArray[i, 4] = commentPrefix + i;

            i++;
        }

        var table = new TextColumnsComposer(textArray);

        return new LinearTextComposer()
            .AppendLine("[")
            .IncreaseIndentation()
            .AppendAtNewLine(table.ToString())
            .DecreaseIndentation()
            .AppendAtNewLine("]")
            .ToString();
    }
    #endregion


    #region Html Code Generation
    /// <summary>
    /// Generates the full HTML page by filling the generator's template with the page title,
    /// the JavaScript includes, and the generated JavaScript code.
    /// </summary>
    /// <param name="scriptGenerator">The page generator.</param>
    /// <returns>The complete HTML page text.</returns>
    public static string GetHtmlCode(this IJsCodeHtmlPageGenerator scriptGenerator)
    {
        var listComposer = new ListTextComposer(Environment.NewLine)
        {
            ActiveItemPrefix = @"<script src = """,
            ActiveItemSuffix = @""" ></script>"
        };

        listComposer.AddRange(scriptGenerator.JavaScriptIncludes);


        var template = new ParametricTextComposer(
            "#", "#",
            scriptGenerator.HtmlTemplateText.Trim()
        );

        return template.GenerateText(
            "page-title", scriptGenerator.HtmlPageTitle,
            "javascript-includes", listComposer.ToString(),
            "xeogl-script", scriptGenerator.GetJavaScriptCode()
        );
    }

        
    /// <summary>
    /// Writes the generator's JavaScript code to the given file.
    /// </summary>
    /// <param name="scriptGenerator">The page generator.</param>
    /// <param name="filePath">The destination file path.</param>
    public static void SaveJavaScriptCode(this IJsCodeHtmlPageGenerator scriptGenerator, string filePath)
    {
        File.WriteAllText(
            filePath, 
            scriptGenerator.GetJavaScriptCode()
        );
    }

    /// <summary>
    /// Writes the generator's complete HTML page to the given file.
    /// </summary>
    /// <param name="scriptGenerator">The page generator.</param>
    /// <param name="filePath">The destination file path.</param>
    public static void SaveHtmlCode(this IJsCodeHtmlPageGenerator scriptGenerator, string filePath)
    {
        File.WriteAllText(
            filePath, 
            scriptGenerator.GetHtmlCode()
        );
    }
    #endregion
}