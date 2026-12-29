using System.Collections.Generic;
using TextComposerLib.Code.JavaScript;

namespace TextComposerLib.Tests.Code;

/// <summary>
/// Validation tests for <see cref="JsObject"/> and its <see cref="JsObject.JsObjectConstructor"/>:
/// object literal generation (including nested objects) and implicit conversions.
/// </summary>
public class JsObjectTests
{
    [Fact]
    public void JsObject_Empty_EmitsEmptyLiteral()
    {
        Assert.Equal("{}", new JsObject().GetJsCode());
    }

    [Fact]
    public void JsObject_FromPropertiesDictionary_EmitsObjectLiteral()
    {
        var properties = new Dictionary<string, JsType>
        {
            { "x", 1.AsJsNumber() }
        };

        var jsObject = new JsObject(properties);

        Assert.Equal("{x: 1}", jsObject.GetJsCode());
    }

    [Fact]
    public void JsObject_MultipleProperties_EmitsSortedKeyOrder()
    {
        // SortedDictionary guarantees enumeration order for a deterministic assertion.
        var properties = new SortedDictionary<string, JsType>
        {
            { "alpha", 1.AsJsNumber() },
            { "beta", "two".AsJsString() },
            { "gamma", true.AsJsBoolean() }
        };

        var jsObject = new JsObject(properties);

        Assert.Equal(
            "{alpha: 1, beta: \"two\", gamma: true}",
            jsObject.GetJsCode());
    }

    [Fact]
    public void JsObject_NestedObject_EmitsNestedLiterals()
    {
        var inner = new SortedDictionary<string, JsType>
        {
            { "y", 2.AsJsNumber() }
        };

        var outer = new SortedDictionary<string, JsType>
        {
            { "inner", new JsObject(inner) },
            { "x", 1.AsJsNumber() }
        };

        var jsObject = new JsObject(outer);

        Assert.Equal("{inner: {y: 2}, x: 1}", jsObject.GetJsCode());
    }

    [Fact]
    public void JsObject_NestedArray_EmitsArrayLiteralInsideObject()
    {
        var properties = new Dictionary<string, JsType>
        {
            { "values", new JsArray(1.AsJsNumber(), 2.AsJsNumber(), 3.AsJsNumber()) }
        };

        var jsObject = new JsObject(properties);

        Assert.Equal("{values: [1, 2, 3]}", jsObject.GetJsCode());
    }

    [Fact]
    public void JsObject_ImplicitConversion_FromDictionary()
    {
        var properties = new Dictionary<string, JsType>
        {
            { "size", 10.AsJsNumber() }
        };

        JsObject jsObject = properties;

        Assert.Equal("{size: 10}", jsObject.GetJsCode());
    }

    [Fact]
    public void JsObject_ImplicitConversion_FromRawTextCode()
    {
        JsObject jsObject = "new THREE.Object3D()";

        Assert.True(jsObject.IsTextCode);
        Assert.Equal("new THREE.Object3D()", jsObject.GetJsCode());
    }

    [Fact]
    public void JsObject_ImplicitConversion_ToString()
    {
        var properties = new Dictionary<string, JsType>
        {
            { "size", 10.AsJsNumber() }
        };

        JsObject jsObject = properties;

        string code = jsObject;

        Assert.Equal("{size: 10}", code);
    }

    [Fact]
    public void JsType_ImplicitConversion_FromDictionary()
    {
        var properties = new Dictionary<string, JsType>
        {
            { "flag", false.AsJsBoolean() }
        };

        JsType value = properties;

        Assert.IsType<JsObject>(value);
        Assert.Equal("{flag: false}", value.GetJsCode());
    }

    [Fact]
    public void JsObjectConstructor_CopiesInputDictionary()
    {
        var properties = new Dictionary<string, JsType>
        {
            { "x", 1.AsJsNumber() }
        };

        var constructor = new JsObject.JsObjectConstructor(properties);

        // Mutating the input after construction must not affect the constructor.
        properties["x"] = 99.AsJsNumber();
        properties.Add("y", 2.AsJsNumber());

        Assert.Equal("{x: 1}", constructor.GetJsCode());
    }

    [Fact]
    public void JsObjectConstructor_ImplementsReadOnlyDictionary()
    {
        var properties = new Dictionary<string, JsType>
        {
            { "x", 1.AsJsNumber() },
            { "y", 2.AsJsNumber() }
        };

        var constructor = new JsObject.JsObjectConstructor(properties);

        Assert.Equal(2, constructor.Count);
        Assert.True(constructor.ContainsKey("x"));
        Assert.False(constructor.ContainsKey("z"));
        Assert.True(constructor.TryGetValue("y", out var value));
        Assert.Equal("2", value!.GetJsCode());
        Assert.Equal(1.AsJsNumber().GetJsCode(), constructor["x"].GetJsCode());
    }
}
