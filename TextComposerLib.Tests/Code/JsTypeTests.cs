using TextComposerLib.Code.JavaScript;

namespace TextComposerLib.Tests.Code;

/// <summary>
/// Validation tests for the JavaScript literal types of the JsType hierarchy:
/// emitted JavaScript code, variable flags, and C#-side values.
/// </summary>
public class JsTypeTests
{
    [Fact]
    public void JsNumber_IntegerLiteral_GetJsCode()
    {
        var number = new JsNumber(42);

        Assert.Equal("42", number.GetJsCode());
        Assert.Equal("42", number.ToString());
        Assert.True(number.IsConstructor);
        Assert.False(number.IsVariable);
        Assert.False(number.IsTextCode);
    }

    [Fact]
    public void JsNumber_SpecialValues_GetJsCode()
    {
        Assert.Equal("NaN", new JsNumber(double.NaN).GetJsCode());
        Assert.Equal("Infinity", new JsNumber(double.PositiveInfinity).GetJsCode());
        Assert.Equal("- Infinity", new JsNumber(double.NegativeInfinity).GetJsCode());
    }

    [Fact]
    public void JsNumber_CsValue()
    {
        Assert.Equal(42.0, new JsNumber(42).CsValue!.Value);
        Assert.Null("someCode".AsJsNumber().CsValue);
    }

    [Fact]
    public void JsNumber_GetCsCode()
    {
        Assert.Equal("42", new JsNumber(42).GetCsCode());
        Assert.Equal("double.NaN", new JsNumber(double.NaN).GetCsCode());
        Assert.Equal("double.PositiveInfinity", new JsNumber(double.PositiveInfinity).GetCsCode());
    }

    [Fact]
    public void JsString_Literal_GetJsCode()
    {
        var jsString = new JsString("hello");

        Assert.Equal("\"hello\"", jsString.GetJsCode());
        Assert.Equal("hello", jsString.CsValue);
        Assert.True(jsString.IsConstructor);
        Assert.False(jsString.IsVariable);
    }

    [Fact]
    public void JsString_QuotedLiteral_EscapesInnerQuotes()
    {
        var jsString = new JsString("say \"hi\"");

        Assert.Equal("\"say \\\"hi\\\"\"", jsString.GetJsCode());
    }

    [Fact]
    public void JsBoolean_Literal_GetJsCode()
    {
        Assert.Equal("true", new JsBoolean(true).GetJsCode());
        Assert.Equal("false", new JsBoolean(false).GetJsCode());
        Assert.True(new JsBoolean(true).CsValue!.Value);
    }

    [Fact]
    public void JsNull_And_JsUndefined_Singletons()
    {
        Assert.Same(JsNull.Value, JsNull.Value);
        Assert.Equal("null", JsNull.Value.GetJsCode());
        Assert.Equal("undefined", JsUndefined.Value.GetJsCode());
        Assert.False(JsNull.Value.IsVariableWithValue);
        Assert.False(JsUndefined.Value.IsVariableWithNoValue);
    }

    [Fact]
    public void JsArray_Empty_And_ElementList_GetJsCode()
    {
        Assert.Equal("[]", new JsArray().GetJsCode());
        Assert.Equal("[1, 2]", new JsArray(1.AsJsNumber(), 2.AsJsNumber()).GetJsCode());
        Assert.Equal("[1, \"a\"]", new JsArray(1.AsJsNumber(), "a".AsJsString()).GetJsCode());
    }

    [Fact]
    public void JsArray_SizedConstructor_GetJsCode()
    {
        var array = new JsArray(new JsNumber(10));

        Assert.Equal("new Array(10)", array.GetJsCode());
    }

    [Fact]
    public void JsFloat32Array_GetJsCode()
    {
        Assert.Equal("new Float32Array()", new JsFloat32Array().GetJsCode());
        Assert.Equal("new Float32Array(16)", new JsFloat32Array(new JsNumber(16)).GetJsCode());
    }

    [Fact]
    public void JsTextCode_RawCode_IsEmittedVerbatim()
    {
        var textCode = "new THREE.Vector3(1, 2, 3)".AsJsTextCode();

        Assert.True(textCode.IsTextCode);
        Assert.False(textCode.IsVariable);
        Assert.Equal("new THREE.Vector3(1, 2, 3)", textCode.GetJsCode());
    }

    [Fact]
    public void AsJsNumberVariable_BindsVariableName()
    {
        var variable = "width".AsJsNumberVariable(25.AsJsNumber());

        Assert.True(variable.IsVariable);
        Assert.True(variable.IsVariableWithValue);
        Assert.False(variable.IsVariableWithNoValue);
        Assert.Equal("width", variable.VariableName);
        Assert.Equal("width", variable.GetJsCode());
        Assert.Equal("25", variable.JsValue!.GetJsCode());
    }

    [Fact]
    public void AsJsNumberVariable_WithNoValue()
    {
        var variable = "width".AsJsNumberVariable();

        Assert.True(variable.IsVariableWithNoValue);
        Assert.False(variable.IsVariableWithValue);
        Assert.Equal("width", variable.VariableName);
    }

    [Fact]
    public void JsType_ImplicitConversions_FromPrimitives()
    {
        JsType value = 42;
        Assert.IsType<JsNumber>(value);
        Assert.Equal("42", value.GetJsCode());

        JsType flag = true;
        Assert.IsType<JsBoolean>(flag);
        Assert.Equal("true", flag.GetJsCode());

        JsType text = "someCode";
        Assert.IsType<JsTextCode>(text);
        Assert.Equal("someCode", text.GetJsCode());
    }

    [Fact]
    public void JsType_ImplicitConversion_ToString()
    {
        JsType value = 42;

        string code = value;

        Assert.Equal("42", code);
    }

    [Fact]
    public void JsNumber_ImplicitConversions()
    {
        JsNumber fromDouble = 5;
        Assert.Equal("5", fromDouble.GetJsCode());

        JsNumber fromSpecialText = "Infinity";
        Assert.Equal("Infinity", fromSpecialText.GetJsCode());

        JsNumber fromRawText = "1 + 2";
        Assert.Equal("1 + 2", fromRawText.GetJsCode());

        string code = fromDouble;
        Assert.Equal("5", code);
    }

    [Fact]
    public void JsString_ImplicitConversions()
    {
        JsString fromString = "abc";
        Assert.Equal("\"abc\"", fromString.GetJsCode());

        string code = fromString;
        Assert.Equal("\"abc\"", code);
    }

    [Fact]
    public void JsBoolean_ImplicitConversions()
    {
        JsBoolean fromBool = true;
        Assert.Equal("true", fromBool.GetJsCode());

        JsBoolean fromText = "FALSE";
        Assert.Equal("false", fromText.GetJsCode());

        JsBoolean fromRawText = "a || b";
        Assert.Equal("a || b", fromRawText.GetJsCode());

        string code = fromBool;
        Assert.Equal("true", code);
    }
}
