using TextComposerLib.TextExpressions;
using TextComposerLib.TextExpressions.Ast;

namespace TextComposerLib.Tests.TextExpressions;

/// <summary>
/// Validation tests for the text-expression DSL: parsing, AST text generation,
/// and round-trips between source text, AST, and composed output.
/// </summary>
public class TextExpressionTests
{
    [Fact]
    public void Parse_NumberLiteral()
    {
        var expr = "123".ParseToTextExpression();

        var literal = Assert.IsType<TeLiteralNumber>(expr);
        Assert.Equal("123", literal.Text);
        Assert.True(literal.IsLiteralNumber);
        Assert.True(literal.IsSimple);
    }

    [Fact]
    public void Parse_NegativeNumberLiteral()
    {
        var expr = "-42.5".ParseToTextExpression();

        var literal = Assert.IsType<TeLiteralNumber>(expr);
        Assert.Equal("-42.5", literal.Text);
    }

    [Theory]
    [InlineData("\"hello\"", "hello")]
    [InlineData("'hello'", "hello")]
    public void Parse_StringLiteral(string source, string expectedValue)
    {
        var expr = source.ParseToTextExpression();

        var literal = Assert.IsType<TeLiteralString>(expr);
        Assert.Equal(expectedValue, literal.Text);
        Assert.True(literal.IsLiteralString);
    }

    [Fact]
    public void Parse_EscapedStringLiteral()
    {
        var expr = "\"a\\\"b\"".ParseToTextExpression();

        var literal = Assert.IsType<TeLiteralString>(expr);
        Assert.Equal("a\"b", literal.Text);
    }

    [Fact]
    public void Parse_QualifiedIdentifier()
    {
        var expr = "a.b.c".ParseToTextExpression();

        var id = Assert.IsType<TeIdentifier>(expr);
        Assert.Equal("a.b.c", id.Text);
        Assert.True(id.IsQualifiedIdentifier);
        Assert.False(id.IsSingleIdentifier);
    }

    [Fact]
    public void Parse_NamelessList()
    {
        var expr = "[1, \"two\", x]".ParseToTextExpression();

        var list = Assert.IsType<TeList>(expr);
        Assert.True(list.IsNamelessList);
        Assert.False(list.IsNamedList);
        Assert.Equal(3, list.Count);
    }

    [Fact]
    public void Parse_NamedList()
    {
        var expr = "my.list[1, 2, 3]".ParseToTextExpression();

        var list = Assert.IsType<TeList>(expr);
        Assert.True(list.IsNamedList);
        Assert.NotNull(list.Name);
        Assert.Equal("my.list", list.Name.Text);
        Assert.Equal(3, list.Count);
    }

    [Fact]
    public void Parse_EmptyList()
    {
        var expr = "[]".ParseToTextExpression();

        var list = Assert.IsType<TeList>(expr);
        Assert.Empty(list);
    }

    [Fact]
    public void Parse_NamelessDictionary()
    {
        var expr = "{ a : 1, b : \"x\" }".ParseToTextExpression();

        var dict = Assert.IsType<TeDictionary>(expr);
        Assert.True(dict.IsNamelessDictionary);
        Assert.Equal(2, dict.Count);
        Assert.Contains("a", dict.Keys);
        Assert.Contains("b", dict.Keys);
    }

    [Fact]
    public void Parse_NestedStructures()
    {
        var expr = "outer[ { x : [1, 2] }, 3 ]".ParseToTextExpression();

        var list = Assert.IsType<TeList>(expr);
        Assert.True(list.IsNamedList);
        Assert.NotNull(list.Name);
        Assert.Equal("outer", list.Name.Text);

        var dict = Assert.IsType<TeDictionary>(list[0]);
        var innerList = Assert.IsType<TeList>(dict["x"]);
        Assert.Equal(2, innerList.Count);
        Assert.Equal("3", Assert.IsType<TeLiteralNumber>(list[1]).Text);
    }

    [Fact]
    public void Parse_InvalidText_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => "1 + + 2".ParseToTextExpression());
    }

    [Fact]
    public void TryParse_InvalidText_ReturnsErrorMessage()
    {
        var error = "???".TryParseToTextExpression(out var expr);

        Assert.NotEmpty(error);
        Assert.Null(expr);
    }

    [Fact]
    public void TryParse_ValidText_ReturnsEmptyError()
    {
        var error = "[1, 2]".TryParseToTextExpression(out var expr);

        Assert.Equal(string.Empty, error);
        Assert.NotNull(expr);
    }

    [Fact]
    public void TeList_Text_OfNamelessList_HasNoNamePrefix()
    {
        var list = new TeList
        {
            new TeLiteralNumber(1),
            new TeLiteralNumber(2)
        };

        Assert.Equal("[1, 2]", list.Text);
    }

    [Fact]
    public void TeList_Text_OfNamedList_IncludesName()
    {
        var list = new TeList { Name = new TeIdentifier("items") };
        list.Add(new TeLiteralNumber(1));
        list.Add(new TeLiteralNumber(2));

        Assert.Equal("items[1, 2]", list.Text);
    }

    [Fact]
    public void TeDictionary_Text_OfNamedDictionary_IncludesName()
    {
        var dict = new TeDictionary { Name = new TeIdentifier("config") };
        dict.Add("key", new TeLiteralString("value"));

        Assert.StartsWith("config", dict.Text);
        Assert.Contains("key : \"value\"", dict.Text);
    }

    [Fact]
    public void TeLiteralNumber_Double_UsesInvariantCulture()
    {
        var literal = new TeLiteralNumber(3.5);

        Assert.Equal("3.5", literal.Text);
        Assert.Equal(".", literal.Text.Substring(1, 1));
    }

    [Fact]
    public void CreateCopy_ProducesIndependentDeepCopy()
    {
        var list = new TeList { Name = new TeIdentifier("items") };
        list.Add(new TeLiteralNumber(7));

        var copy = Assert.IsType<TeList>(list.CreateCopy());

        Assert.NotSame(list, copy);
        Assert.Equal(list.Text, copy.Text);
        Assert.NotSame(list[0], copy[0]);
    }

    [Fact]
    public void Composer_Generate_RoundTrips_ParsedExpression()
    {
        const string source = "outer[1, \"two\", inner { a : 2 }]";

        var expr = source.ParseToTextExpression();
        var generated = TextExpressionComposer.Generate(expr);

        //Re-parsing the generated text must produce an equivalent AST
        var reparsed = generated.ParseToTextExpression();

        Assert.IsType<TeList>(reparsed);
        Assert.Equal(expr.Text, reparsed.Text);
    }

    [Fact]
    public void Composer_Generate_NamedList_ContainsName()
    {
        var expr = "items[1, 2]".ParseToTextExpression();

        var generated = TextExpressionComposer.Generate(expr);

        Assert.StartsWith("items[", generated);
        Assert.Contains("1, 2", generated);
    }
}
