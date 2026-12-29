using TextComposerLib.Text.Parametric;

namespace TextComposerLib.Tests.Text.Parametric;

/// <summary>
/// Validation tests for <see cref="ParametricTextComposer"/>: template parsing,
/// parameter substitution, delimiter handling, and multi-line alignment.
/// </summary>
public class ParametricTextComposerTests
{
    [Fact]
    public void Template_SingleParameter_IsSubstituted()
    {
        var composer = new ParametricTextComposer("Hello #name#!");

        composer["name"] = "World";

        Assert.Equal("Hello World!", composer.GenerateText());
    }

    [Fact]
    public void Template_MultipleParameters_AreSubstitutedInPlace()
    {
        var composer = new ParametricTextComposer("#a# + #b# = #c#");

        composer["a"] = "1";
        composer["b"] = "2";
        composer["c"] = "3";

        Assert.Equal("1 + 2 = 3", composer.GenerateText());
        Assert.Contains("a", composer.Parameters);
        Assert.Contains("b", composer.Parameters);
        Assert.Contains("c", composer.Parameters);
        Assert.True(composer.ContainsParameter("a"));
        Assert.False(composer.ContainsParameter("z"));
    }

    [Fact]
    public void Template_DefaultDelimiters_DoubleHash_IsNotAParameter()
    {
        //Regression: the empty parameter name '##' used to be accepted and consumed
        //as a zero-length parameter placeholder
        var composer = new ParametricTextComposer("a ## b");

        Assert.Equal("a ## b", composer.GenerateText());
        Assert.False(composer.ContainsParameter(string.Empty));
    }

    [Fact]
    public void Template_DefaultDelimiters_AdjacentDoubleHash_IsNotAParameter()
    {
        var composer = new ParametricTextComposer("x##y");

        Assert.Equal("x##y", composer.GenerateText());
        Assert.Equal(0, composer.Parameters.Count());
    }

    [Fact]
    public void Template_CustomDelimiters()
    {
        var composer = new ParametricTextComposer("${", "}", "Hello ${first} ${last}!");

        composer["first"] = "John";
        composer["last"] = "Doe";

        Assert.Equal("Hello John Doe!", composer.GenerateText());
    }

    [Fact]
    public void Template_SetDelimiters_ReExtractsParameters()
    {
        var composer = new ParametricTextComposer("Hello #name#!");

        composer.SetDelimiters("${", "}");

        //The old placeholder is no longer recognized with the new delimiters
        Assert.False(composer.ContainsParameter("name"));
        Assert.Equal("Hello #name#!", composer.GenerateText());

        composer.SetTemplateText("Hello ${name}!");

        Assert.True(composer.ContainsParameter("name"));
    }

    [Fact]
    public void GenerateUsing_BindsValuesInOrderOfUse()
    {
        var composer = new ParametricTextComposer("#a# then #b#");

        Assert.Equal("1 then 2", composer.GenerateUsing("1", "2"));
    }

    [Fact]
    public void GenerateUsing_NullStringValue_DoesNotThrow()
    {
        //Regression: null values used to be assigned without null coalescing
        var composer = new ParametricTextComposer("Hello #name#!");

        Assert.Equal("Hello !", composer.GenerateUsing(new string[] { null! }));
    }

    [Fact]
    public void GenerateUsing_NullObjectValue_DoesNotThrow()
    {
        //Regression: null values used to be assigned without null coalescing
        var composer = new ParametricTextComposer("Hello #name#!");

        Assert.Equal("Hello !", composer.GenerateUsing(new object?[] { null }));
    }

    [Fact]
    public void GenerateText_MultiLineValue_IsAlignedByDefault()
    {
        var composer = new ParametricTextComposer("x = #value#");

        composer["value"] = "line1" + Environment.NewLine + "line2";

        Assert.Equal(
            "x = line1" + Environment.NewLine + "    line2",
            composer.GenerateText()
        );
    }

    [Fact]
    public void GenerateText_MultiLineValue_WithoutAlignment()
    {
        var composer = new ParametricTextComposer("x = #value#")
        {
            AlignMultiLineParameterValues = false
        };

        composer["value"] = "line1" + Environment.NewLine + "line2";

        Assert.Equal(
            "x = line1" + Environment.NewLine + "line2",
            composer.GenerateText()
        );
    }

    [Fact]
    public void GenerateFrom_StaticHelper()
    {
        Assert.Equal(
            "1+2",
            ParametricTextComposer.GenerateFrom("#", "#", "#a#+#b#", "1", "2")
        );
    }

    [Fact]
    public void SetParametersValues_NameValuePairs()
    {
        var composer = new ParametricTextComposer("#a# and #b#");

        composer.SetParametersValues("a", "1", "b", "2");

        Assert.Equal("1 and 2", composer.GenerateText());
    }

    [Fact]
    public void SetParametersValues_Dictionary()
    {
        var composer = new ParametricTextComposer("#a# and #b#");

        composer.SetParametersValues(new Dictionary<string, string> { ["a"] = "1", ["b"] = "2" });

        Assert.Equal("1 and 2", composer.GenerateText());
    }

    [Fact]
    public void UndefinedParameter_IgnoredByDefault_ThrowsWhenDisabled()
    {
        var composer = new ParametricTextComposer("text");
        composer["missing"] = "x";
        Assert.Equal("text", composer.GenerateText());

        composer.IgnoreUndefinedParameters = false;

        Assert.Throws<KeyNotFoundException>(() => composer["missing"] = "x");
        Assert.Throws<KeyNotFoundException>(() => composer["missing"].ToString());
    }

    [Fact]
    public void ClearBindings_ResetsAllValues()
    {
        var composer = new ParametricTextComposer("#a#");
        composer["a"] = "1";

        composer.ClearBindings();

        Assert.Equal(string.Empty, composer.GenerateText());
    }

    [Fact]
    public void SetTemplateText_ReExtractsParameters()
    {
        var composer = new ParametricTextComposer("#a#");
        composer["a"] = "1";

        composer.SetTemplateText("z #b# z");

        Assert.False(composer.ContainsParameter("a"));
        Assert.True(composer.ContainsParameter("b"));
        Assert.Equal("z  z", composer.GenerateText());
    }

    [Fact]
    public void ParameterName_OnlySimpleCharacters_AreValid()
    {
        var composer = new ParametricTextComposer("#a-b# #c_d# #e1# #f.g#");

        Assert.True(composer.ContainsParameter("a-b"));
        Assert.True(composer.ContainsParameter("c_d"));
        Assert.True(composer.ContainsParameter("e1"));
        Assert.False(composer.ContainsParameter("f.g"));
        //The invalid parameter stays as literal text; the other three have no values
        Assert.Equal("   #f.g#", composer.GenerateText());
    }
}
