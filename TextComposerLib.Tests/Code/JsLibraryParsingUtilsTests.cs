using Newtonsoft.Json.Linq;
using TextComposerLib.Code.JavaScript.LibraryComposers;

namespace TextComposerLib.Tests.Code;

/// <summary>
/// Validation tests for the null-safety hardening of the JavaScript library parsing utilities
/// (<see cref="JsLibraryParsingUtils"/>): absent JSON AST tokens must fall back to empty-string
/// defaults or empty-object values instead of throwing null-reference exceptions.
/// </summary>
public class JsLibraryParsingUtilsTests
{
    private static JsLibraryData CreateLibrary()
    {
        return new JsLibraryData("THREE");
    }


    [Fact]
    public void ParseValue_Literal_NullLiteral_EmitsNull()
    {
        var libraryData = CreateLibrary();

        var valueData = libraryData.ParseValue(
            JObject.Parse(@"{ ""type"": ""Literal"", ""value"": null }")
        );

        var primitiveData = Assert.IsType<JsValuePrimitiveData>(valueData);
        Assert.Null(primitiveData.PrimitiveExpression);
        Assert.Equal("null", primitiveData.GetJsCode());
        Assert.Equal("new JsObject()", primitiveData.GetCsCode());
    }

    [Fact]
    public void ParseValue_Literal_MissingValueToken_FallsBackToGeneralData()
    {
        var libraryData = CreateLibrary();

        // No "value" token: previously a null-reference exception, now the general value.
        var valueData = libraryData.ParseValue(
            JObject.Parse(@"{ ""type"": ""Literal"", ""raw"": ""5"" }")
        );

        var generalData = Assert.IsType<JsValueGeneralData>(valueData);
        Assert.Equal("{}", generalData.GetJsCode());
    }

    [Fact]
    public void ParseValue_Literals_PrimitiveValues()
    {
        var libraryData = CreateLibrary();

        Assert.Equal(
            "true",
            libraryData.ParseValue(JObject.Parse(@"{ ""type"": ""Literal"", ""value"": true }")).GetJsCode());

        Assert.Equal(
            "5",
            libraryData.ParseValue(JObject.Parse(@"{ ""type"": ""Literal"", ""value"": 5 }")).GetJsCode());

        Assert.Equal(
            "\"abc\"",
            libraryData.ParseValue(JObject.Parse(@"{ ""type"": ""Literal"", ""value"": ""abc"" }")).GetJsCode());
    }

    [Fact]
    public void ParseValue_UnaryExpression_NegatedNumberLiteral()
    {
        var libraryData = CreateLibrary();

        var valueData = libraryData.ParseValue(
            JObject.Parse(
                @"{ ""type"": ""UnaryExpression"", ""operator"": ""-"", ""argument"": { ""type"": ""Literal"", ""value"": 5 } }")
        );

        var primitiveData = Assert.IsType<JsValuePrimitiveData>(valueData);
        Assert.Equal("-5", primitiveData.GetJsCode());
    }

    [Fact]
    public void ParseValue_UnaryExpression_MissingArgument_FallsBackToGeneralData()
    {
        var libraryData = CreateLibrary();

        // No "argument" token: previously a null-reference exception, now the general value.
        var valueData = libraryData.ParseValue(
            JObject.Parse(@"{ ""type"": ""UnaryExpression"", ""operator"": ""-"" }")
        );

        var generalData = Assert.IsType<JsValueGeneralData>(valueData);
        Assert.Equal("{}", generalData.GetJsCode());
    }

    [Fact]
    public void ParseValue_Identifier_Infinity()
    {
        var libraryData = CreateLibrary();

        var valueData = libraryData.ParseValue(
            JObject.Parse(@"{ ""type"": ""Identifier"", ""name"": ""Infinity"" }")
        );

        var primitiveData = Assert.IsType<JsValuePrimitiveData>(valueData);
        Assert.Equal("Infinity", primitiveData.GetJsCode());
    }

    [Fact]
    public void ParseValue_NewExpression_ParsesArguments()
    {
        var libraryData = CreateLibrary();

        var valueData = libraryData.ParseValue(
            JObject.Parse(
                @"{
                    ""type"": ""NewExpression"",
                    ""callee"": { ""type"": ""Identifier"", ""name"": ""Vector3"" },
                    ""arguments"": [
                        { ""type"": ""Literal"", ""value"": 1 },
                        { ""type"": ""Literal"", ""value"": 2 }
                    ]
                }")
        );

        var constructorData = Assert.IsType<JsValueClassConstructorData>(valueData);
        Assert.Equal(2, constructorData.ParametersList.Count);
        Assert.Equal("new Vector3(1, 2)", constructorData.GetJsCode());
    }

    [Fact]
    public void ParseValue_ArrayExpression_EmitsArrayConstructor()
    {
        var libraryData = CreateLibrary();

        var valueData = libraryData.ParseValue(
            JObject.Parse(
                @"{
                    ""type"": ""ArrayExpression"",
                    ""elements"": [
                        { ""type"": ""Literal"", ""value"": 1 },
                        { ""type"": ""Literal"", ""value"": 2 }
                    ]
                }")
        );

        var constructorData = Assert.IsType<JsValueClassConstructorData>(valueData);
        Assert.Equal("new Array(1, 2)", constructorData.GetJsCode());
    }

    [Fact]
    public void ParseValue_ObjectExpression_ParsesProperties()
    {
        var libraryData = CreateLibrary();

        var valueData = libraryData.ParseValue(
            JObject.Parse(
                @"{
                    ""type"": ""ObjectExpression"",
                    ""properties"": [
                        {
                            ""type"": ""Property"",
                            ""key"": { ""type"": ""Identifier"", ""name"": ""x"" },
                            ""value"": { ""type"": ""Literal"", ""value"": 1 }
                        }
                    ]
                }")
        );

        var objectData = Assert.IsType<JsValueObjectConstructorData>(valueData);
        Assert.Equal(1, objectData.Count);
        Assert.Equal("{x: 1}", objectData.GetJsCode());
    }

    [Fact]
    public void ParseConstantDefinitions_ConstDeclarations_AreParsed()
    {
        var libraryData = CreateLibrary();

        var constants = libraryData.ParseConstantDefinitions(
            JArray.Parse(
                @"[
                    {
                        ""type"": ""VariableDeclaration"",
                        ""kind"": ""const"",
                        ""declarations"": [
                            {
                                ""type"": ""VariableDeclarator"",
                                ""id"": { ""type"": ""Identifier"", ""name"": ""maxLights"" },
                                ""init"": { ""type"": ""Literal"", ""value"": 4 }
                            }
                        ]
                    }
                ]")
        ).ToArray();

        var constant = Assert.Single(constants);
        Assert.Equal("maxLights", constant.JsConstantName);
        Assert.Equal("4", constant.ValueData.GetJsCode());
    }

    [Fact]
    public void ParseConstantDefinitions_PrivateAndNonConstDeclarations_AreSkipped()
    {
        var libraryData = CreateLibrary();

        var constants = libraryData.ParseConstantDefinitions(
            JArray.Parse(
                @"[
                    {
                        ""type"": ""VariableDeclaration"",
                        ""kind"": ""const"",
                        ""declarations"": [
                            {
                                ""type"": ""VariableDeclarator"",
                                ""id"": { ""type"": ""Identifier"", ""name"": ""_private"" },
                                ""init"": { ""type"": ""Literal"", ""value"": 1 }
                            }
                        ]
                    },
                    {
                        ""type"": ""VariableDeclaration"",
                        ""kind"": ""let"",
                        ""declarations"": [
                            {
                                ""type"": ""VariableDeclarator"",
                                ""id"": { ""type"": ""Identifier"", ""name"": ""mutable"" },
                                ""init"": { ""type"": ""Literal"", ""value"": 2 }
                            }
                        ]
                    },
                    {
                        ""type"": ""VariableDeclaration"",
                        ""kind"": ""const"",
                        ""declarations"": [
                            {
                                ""type"": ""VariableDeclarator"",
                                ""id"": { ""type"": ""Identifier"", ""name"": """" },
                                ""init"": { ""type"": ""Literal"", ""value"": 3 }
                            }
                        ]
                    }
                ]")
        ).ToArray();

        Assert.Empty(constants);
    }

    [Fact]
    public void ParseConstantDefinition_MissingInitializer_BecomesEmptyObjectValue()
    {
        var libraryData = CreateLibrary();

        var constant = libraryData.ParseConstantDefinition(
            JObject.Parse(
                @"{ ""type"": ""VariableDeclarator"", ""id"": { ""type"": ""Identifier"", ""name"": ""foo"" } }")
        );

        Assert.Equal("foo", constant.JsConstantName);
        var objectData = Assert.IsType<JsValueObjectConstructorData>(constant.ValueData);
        Assert.Equal("{}", objectData.GetJsCode());
    }

    [Fact]
    public void ParseConstantDefinition_MissingName_DefaultsToEmptyString()
    {
        var libraryData = CreateLibrary();

        // No "id.name" token: previously null, now the empty string.
        var constant = libraryData.ParseConstantDefinition(
            JObject.Parse(@"{ ""type"": ""VariableDeclarator"" }")
        );

        Assert.Equal(string.Empty, constant.JsConstantName);
    }

    [Fact]
    public void ParseFunctionArgument_Identifier_HasEmptyDefaultValueJsCode()
    {
        var libraryData = CreateLibrary();

        var argumentData = libraryData.ParseFunctionArgument(
            JObject.Parse(@"{ ""type"": ""Identifier"", ""name"": ""width"" }")
        );

        Assert.Equal("width", argumentData.ArgumentJsName);
        //Identifier arguments use the empty-object constructor as their default value
        Assert.Equal("{}", argumentData.DefaultValueJsCode);
    }

    [Fact]
    public void ParseFunctionArgument_AssignmentPattern_MissingRight_UsesEmptyObjectDefault()
    {
        var libraryData = CreateLibrary();

        // No "right" token: previously a null-reference exception, now an empty object default.
        var argumentData = libraryData.ParseFunctionArgument(
            JObject.Parse(
                @"{ ""type"": ""AssignmentPattern"", ""left"": { ""type"": ""Identifier"", ""name"": ""height"" } }")
        );

        Assert.Equal("height", argumentData.ArgumentJsName);
        Assert.Equal("{}", argumentData.DefaultValue.GetJsCode());
    }

    [Fact]
    public void ParseClassPropertyDefinition_AbsentTokens_UseDefaultsInsteadOfNulls()
    {
        var libraryData = CreateLibrary();
        var classData = libraryData.GetClassData("Object");

        // Absent "computed"/"static"/"key.name" tokens: previously possible nulls,
        // now false/false and the empty string.
        var propertyData = classData.ParseClassPropertyDefinition(
            JObject.Parse(@"{ ""type"": ""MethodDefinition"", ""kind"": ""get"" }")
        );

        Assert.Equal(string.Empty, propertyData.MemberJsName);
        Assert.False(propertyData.IsComputed);
        Assert.False(propertyData.IsStatic);
        Assert.Null(propertyData.DefaultValue);
    }

    [Fact]
    public void ParseClassPropertyDefinition_PresentTokens_AreParsed()
    {
        var libraryData = CreateLibrary();
        var classData = libraryData.GetClassData("Object");

        var propertyData = classData.ParseClassPropertyDefinition(
            JObject.Parse(
                @"{
                    ""type"": ""MethodDefinition"",
                    ""kind"": ""get"",
                    ""computed"": false,
                    ""static"": true,
                    ""key"": { ""type"": ""Identifier"", ""name"": ""visible"" }
                }")
        );

        Assert.Equal("visible", propertyData.MemberJsName);
        Assert.True(propertyData.IsStatic);
        // A null property type falls back to the library's generic "Type" class.
        Assert.Equal("Type", propertyData.PropertyType.ClassJsName);
    }

    [Fact]
    public void TryGetClassData_MissingClass_ReturnsFalseAndNull()
    {
        var libraryData = CreateLibrary();

        var found = libraryData.TryGetClassData("NoSuchClass", out var classData);

        Assert.False(found);
        Assert.Null(classData);
    }
}
