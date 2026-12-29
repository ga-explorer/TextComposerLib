using TextComposerLib.Text.Parametric;

namespace TextComposerLib.Tests.Text.Parametric;

/// <summary>
/// Validation tests for <see cref="ParametricTextComposer.GenerateCSharpClass"/>:
/// single-threaded output content and thread-safety under concurrent calls (the
/// method must not mutate any shared static template state).
/// </summary>
public class ParametricCSharpClassTests
{
    private static readonly string SampleTemplateText = @"
public void #method_name#()
{
    #method_body#
}
".Trim();

    [Fact]
    public void GenerateCSharpClass_SingleCall_ProducesExpectedClass()
    {
        var composer = new ParametricTextComposer("#", "#", SampleTemplateText);

        var text = composer.GenerateCSharpClass("MyTemplate");

        Assert.Contains("public sealed class MyTemplate", text);
        Assert.Contains("public ParametricTextComposer ParametricTextComposer", text);

        //One private field/property per parameter
        Assert.Contains("private string _methodName = string.Empty;", text);
        Assert.Contains("public string MethodName", text);
        Assert.Contains("private string _methodBody = string.Empty;", text);
        Assert.Contains("public string MethodBody", text);

        //One set method per parameter
        Assert.Contains("public MyTemplate SetMethodName(string methodName)", text);
        Assert.Contains("public MyTemplate SetMethodBody(string methodBody)", text);

        //ClearBindings and ToString
        Assert.Contains("_methodName = string.Empty;", text);
        Assert.Contains("_methodBody = string.Empty;", text);
        Assert.Contains("ParametricTextComposer[\"method_name\"] = _methodName;", text);
        Assert.Contains("ParametricTextComposer[\"method_body\"] = _methodBody;", text);
    }

    [Fact]
    public void GenerateCSharpClass_EmptyClassName_UsesDefaultName()
    {
        var composer = new ParametricTextComposer("#", "#", SampleTemplateText);

        var text = composer.GenerateCSharpClass(string.Empty);

        Assert.Contains("public sealed class ParametricTemplate", text);
    }

    [Fact]
    public async Task GenerateCSharpClass_ConcurrentCalls_AllOutputsAreCorrect()
    {
        //Each task uses its own composer instances (the supported usage); the
        //previous implementation mutated a shared static template so concurrent
        //calls could interleave their parameter bindings
        const int taskCount = 8;
        const int callsPerTask = 25;

        var tasks = Enumerable.Range(0, taskCount)
            .Select(async taskIndex =>
            {
                await Task.Yield();

                for (var i = 0; i < callsPerTask; i++)
                {
                    //Letter-only suffixes: no underscores or digits, so Humanizer's
                    //Camelize/Pascalize keep the name unchanged apart from the case
                    //of the first letter
                    var letters = $"{(char)('a' + taskIndex)}{(char)('a' + i)}";
                    var parameterName = "param" + letters;
                    var className = "Gen" + letters;

                    var composer = new ParametricTextComposer(
                        "#", "#", $"// {className}{Environment.NewLine}#{parameterName}#"
                    );

                    var text = composer.GenerateCSharpClass(className);

                    //The class name and the single parameter of this template must
                    //both appear in the output; any interleaving from another call
                    //would replace one of them
                    Assert.Contains($"public sealed class {className}", text);
                    Assert.Contains($"private string _{parameterName} = string.Empty;", text);
                    Assert.Contains($"public {className} Set{CharToUpper(parameterName)}(string {parameterName})", text);
                    Assert.Contains($"ParametricTextComposer[\"{parameterName}\"] = _{parameterName};", text);
                }
            })
            .ToArray();

        await Task.WhenAll(tasks);
    }

    private static string CharToUpper(string text)
    {
        //Equivalent to Humanizer's Pascalize for these generated names
        return char.ToUpperInvariant(text[0]) + text[1..];
    }
}
