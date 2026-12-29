using System.Collections.Generic;
using TextComposerLib.Code.JavaScript;

namespace TextComposerLib.Tests.Code;

/// <summary>
/// Validation tests for the fluent JavaScript extension methods of <see cref="JavaScriptCodeUtils"/>:
/// value construction (AsJs*), variable statements (JsSet/JsLet/JsConst) written to the default composer,
/// and numbers-array text conversion.
/// </summary>
public class JavaScriptCodeUtilsTests
{
    [Fact]
    public void AsJsNumber_FromNumericLiterals()
    {
        Assert.Equal("42", 42.AsJsNumber().GetJsCode());
        Assert.Equal("7", ((byte)7).AsJsNumber().GetJsCode());
        Assert.Equal("9", 9L.AsJsNumber().GetJsCode());
    }

    [Fact]
    public void AsJsNumber_FromText()
    {
        Assert.Equal("NaN", "NaN".AsJsNumber().GetJsCode());
        Assert.Equal("Infinity", "Infinity".AsJsNumber().GetJsCode());
        Assert.Equal("- Infinity", "-Infinity".AsJsNumber().GetJsCode());
        Assert.Equal("5", "5".AsJsNumber().GetJsCode());
        Assert.Equal("1 + 2", "1 + 2".AsJsNumber().GetJsCode());
    }

    [Fact]
    public void AsJsString_FromText()
    {
        Assert.Equal("\"abc\"", "abc".AsJsString().GetJsCode());
    }

    [Fact]
    public void AsJsBoolean_FromBoolAndText()
    {
        Assert.Equal("true", true.AsJsBoolean().GetJsCode());
        Assert.Equal("false", false.AsJsBoolean().GetJsCode());
        Assert.Equal("true", "True".AsJsBoolean().GetJsCode());
        Assert.Equal("false", "FALSE".AsJsBoolean().GetJsCode());
        Assert.Equal("a && b", "a && b".AsJsBoolean().GetJsCode());
    }

    [Fact]
    public void AsJsObject_FromDictionary()
    {
        var properties = new Dictionary<string, JsType>
        {
            { "x", 1.AsJsNumber() }
        };

        Assert.Equal("{x: 1}", properties.AsJsObject().GetJsCode());
    }

    [Fact]
    public void JsLet_Number_WritesLetStatementAndBindsVariable()
    {
        JavaScriptCodeComposer.DefaultComposer.Clear();

        var variable = "x".JsLet(42.AsJsNumber());

        Assert.Equal("let x = 42;", JavaScriptCodeComposer.DefaultComposer.GetJsCode().Trim());
        Assert.True(variable.IsVariable);
        Assert.True(variable.IsVariableWithValue);
        Assert.Equal("x", variable.VariableName);
        Assert.Equal("x", variable.GetJsCode());
        Assert.Equal("42", variable.JsValue!.GetJsCode());
    }

    [Fact]
    public void JsLet_StringAndBoolean_WriteLetStatements()
    {
        JavaScriptCodeComposer.DefaultComposer.Clear();

        "name".JsLet("abc".AsJsString());
        var code = JavaScriptCodeComposer.DefaultComposer.GetJsCode();
        Assert.Contains("let name = \"abc\";", code);

        JavaScriptCodeComposer.DefaultComposer.Clear();

        "flag".JsLet(true.AsJsBoolean());
        code = JavaScriptCodeComposer.DefaultComposer.GetJsCode();
        Assert.Contains("let flag = true;", code);
    }

    [Fact]
    public void JsLet_ValueFirstForm_WritesSameStatement()
    {
        JavaScriptCodeComposer.DefaultComposer.Clear();

        7.AsJsNumber().JsLet("y");

        Assert.Equal("let y = 7;", JavaScriptCodeComposer.DefaultComposer.GetJsCode().Trim());
    }

    [Fact]
    public void JsSet_WritesAssignmentStatement()
    {
        JavaScriptCodeComposer.DefaultComposer.Clear();

        "z".JsSet(5.AsJsNumber());

        Assert.Equal("z = 5;", JavaScriptCodeComposer.DefaultComposer.GetJsCode().Trim());
    }

    [Fact]
    public void JsSet_ValueFirstForm_WritesAssignmentStatement()
    {
        JavaScriptCodeComposer.DefaultComposer.Clear();

        "a".AsJsString().JsSet("w");

        Assert.Equal("w = \"a\";", JavaScriptCodeComposer.DefaultComposer.GetJsCode().Trim());
    }

    [Fact]
    public void JsConst_WritesConstStatement()
    {
        JavaScriptCodeComposer.DefaultComposer.Clear();

        "c".JsConst(true.AsJsBoolean());

        Assert.Equal("const c = true;", JavaScriptCodeComposer.DefaultComposer.GetJsCode().Trim());
    }

    [Fact]
    public void Statements_AccumulateOnDefaultComposer()
    {
        JavaScriptCodeComposer.DefaultComposer.Clear();

        "a".JsLet(1.AsJsNumber());
        "b".JsSet(2.AsJsNumber());
        "c".JsConst(3.AsJsNumber());

        var code = JavaScriptCodeComposer.DefaultComposer.GetJsCode();

        Assert.Contains("let a = 1;", code);
        Assert.Contains("b = 2;", code);
        Assert.Contains("const c = 3;", code);
    }

    [Fact]
    public void Clear_RemovesComposedCode()
    {
        JavaScriptCodeComposer.DefaultComposer.Clear();

        "x".JsLet(42.AsJsNumber());
        JavaScriptCodeComposer.DefaultComposer.Clear();

        Assert.Equal(string.Empty, JavaScriptCodeComposer.DefaultComposer.GetJsCode().Trim());
    }

    [Fact]
    public void ToJavaScriptNumbersArrayText_Integers_SingleLine()
    {
        Assert.Equal("[1, 2, 3]", new[] { 1, 2, 3 }.ToJavaScriptNumbersArrayText());
        Assert.Equal("[]", new int[] { }.ToJavaScriptNumbersArrayText());
        Assert.Equal("[7]", new[] { 7 }.ToJavaScriptNumbersArrayText());
    }

    [Fact]
    public void ToJavaScriptNumbersArrayText_Integers_WithValuesPerLine()
    {
        var text = new[] { 1, 2, 3, 4 }.ToJavaScriptNumbersArrayText(2);

        Assert.StartsWith("[", text);
        Assert.EndsWith("]", text.Trim());
        Assert.Contains("1", text);
        Assert.Contains("4", text);
    }
}
