using System.Diagnostics.CodeAnalysis;
using TextComposerLib.Text;
using TextComposerLib.Text.Linear;

namespace TextComposerLib.Code.JavaScript;

/// <summary>
/// Composes JavaScript source code line by line using an internal <see cref="LinearTextComposer"/>.
/// A default instance is available through <see cref="DefaultComposer"/> — one lazily-created instance per thread;
/// instance methods return the composer itself for fluent chaining.
/// </summary>
public sealed class JavaScriptCodeComposer
{
    private static readonly ThreadLocal<JavaScriptCodeComposer> DefaultComposerStorage
        = new ThreadLocal<JavaScriptCodeComposer>(() => new JavaScriptCodeComposer());

    /// <summary>
    /// The default composer used by the fluent extension methods of <see cref="JavaScriptCodeUtils"/>.
    /// Each thread transparently gets its own lazily-created instance, so concurrent threads never
    /// corrupt each other's output; instances are not shared across threads.
    /// </summary>
    public static JavaScriptCodeComposer DefaultComposer
        => DefaultComposerStorage.Value!;


    /// <summary>
    /// The underlying linear text composer that accumulates the JavaScript code.
    /// </summary>
    public LinearTextComposer TextComposer { get; }
        = new LinearTextComposer();


    private JavaScriptCodeComposer()
    {
    }


    /// <summary>
    /// Clears all composed code.
    /// </summary>
    /// <returns>This composer, for chaining.</returns>
    public JavaScriptCodeComposer Clear()
    {
        TextComposer.Clear();

        return this;
    }

    /// <summary>
    /// Emits a "let &lt;name&gt;;" declaration line.
    /// </summary>
    /// <param name="variableName">The declared variable name.</param>
    /// <returns>This composer, for chaining.</returns>
    public JavaScriptCodeComposer VarLet([NotNull] string variableName)
    {
        TextComposer.AppendLineAtNewLine($"let {variableName};");

        return this;
    }

    /// <summary>
    /// Emits a single "let &lt;name1&gt;, &lt;name2&gt;, ...;" declaration line for the given names.
    /// </summary>
    /// <param name="variableNames">The declared variable names.</param>
    /// <returns>This composer, for chaining.</returns>
    public JavaScriptCodeComposer VarLet(params string[] variableNames)
    {
        TextComposer.AppendLineAtNewLine($"let {variableNames.Concatenate(", ")};");

        return this;
    }

    /// <summary>
    /// Appends an empty line.
    /// </summary>
    /// <returns>This composer, for chaining.</returns>
    public JavaScriptCodeComposer EmptyLine()
    {
        TextComposer.AppendLineAtNewLine();

        return this;
    }

    /// <summary>
    /// Appends the given number of empty lines.
    /// </summary>
    /// <param name="count">The number of empty lines to append.</param>
    /// <returns>This composer, for chaining.</returns>
    public JavaScriptCodeComposer EmptyLines(int count)
    {
        TextComposer.AppendEmptyLines(count);

        return this;
    }

    /// <summary>
    /// Appends a single code line.
    /// </summary>
    /// <param name="codeText">The code line text.</param>
    /// <returns>This composer, for chaining.</returns>
    public JavaScriptCodeComposer CodeLine([NotNull] string codeText)
    {
        TextComposer.AppendLineAtNewLine(codeText);

        return this;
    }

    /// <summary>
    /// Appends each of the given code lines on its own line.
    /// </summary>
    /// <param name="codeTextList">The code line texts.</param>
    /// <returns>This composer, for chaining.</returns>
    public JavaScriptCodeComposer CodeLines([NotNull] IEnumerable<string> codeTextList)
    {
        foreach (var codeText in codeTextList)
            TextComposer.AppendLineAtNewLine(codeText);

        return this;
    }

    /// <summary>
    /// Emits an assignment line "&lt;name&gt; = &lt;code&gt;;".
    /// </summary>
    /// <param name="variableName">The assigned variable name.</param>
    /// <param name="codeText">The assigned JavaScript expression.</param>
    /// <returns>This composer, for chaining.</returns>
    public JavaScriptCodeComposer AssignToVariable([NotNull] string variableName, [NotNull] string codeText)
    {
        TextComposer.AppendLineAtNewLine($"{variableName} = {codeText};");

        return this;
    }
        
    /// <summary>
    /// Emits a declaration line "let &lt;name&gt; = &lt;code&gt;;".
    /// </summary>
    /// <param name="variableName">The declared variable name.</param>
    /// <param name="codeText">The assigned JavaScript expression.</param>
    /// <returns>This composer, for chaining.</returns>
    public JavaScriptCodeComposer AssignToVariableLet([NotNull] string variableName, [NotNull] string codeText)
    {
        TextComposer.AppendLineAtNewLine($"let {variableName} = {codeText};");

        return this;
    }
        
    /// <summary>
    /// Emits a declaration line "const &lt;name&gt; = &lt;code&gt;;".
    /// </summary>
    /// <param name="variableName">The declared variable name.</param>
    /// <param name="codeText">The assigned JavaScript expression.</param>
    /// <returns>This composer, for chaining.</returns>
    public JavaScriptCodeComposer AssignToVariableConst([NotNull] string variableName, [NotNull] string codeText)
    {
        TextComposer.AppendLineAtNewLine($"const {variableName} = {codeText};");

        return this;
    }

        
    /// <summary>
    /// Returns all the JavaScript code composed so far.
    /// </summary>
    /// <returns>The composed JavaScript source code.</returns>
    public string GetJsCode()
    {
        return TextComposer.ToString();
    }

    /// <summary>
    /// Returns all the JavaScript code composed so far.
    /// </summary>
    public override string ToString()
    {
        return GetJsCode();
    }
}