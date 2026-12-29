using TextComposerLib.TextExpressions;
using TextComposerLib.TextExpressions.Ast;

namespace TextComposerLib.Tests.TextExpressions;

/// <summary>
/// Validation tests for concurrent use of the shared static Irony parser in
/// <see cref="TextExpressionParser"/>; parses running in parallel must all
/// produce correct results.
/// </summary>
public class ParserThreadSafetyTests
{
    [Fact]
    public async Task Parse_ConcurrentNumberLists_AllResultsCorrect()
    {
        const int taskCount = 8;
        const int parsesPerTask = 50;

        var tasks = Enumerable.Range(0, taskCount).Select(t => Task.Run(() =>
        {
            for (var i = 0; i < parsesPerTask; i++)
            {
                var a = t * parsesPerTask + i;
                var b = a + 1;

                var expr = $"[ {a}, {b} ]".ParseToTextExpression();

                var list = Assert.IsType<TeList>(expr);
                Assert.Equal(2, list.Count);
                Assert.Equal(a.ToString(), Assert.IsType<TeLiteralNumber>(list[0]).Text);
                Assert.Equal(b.ToString(), Assert.IsType<TeLiteralNumber>(list[1]).Text);
            }
        }));

        await Task.WhenAll(tasks);
    }

    [Fact]
    public async Task Parse_ConcurrentStringLiterals_AllResultsCorrect()
    {
        const int taskCount = 8;
        const int parsesPerTask = 50;

        var tasks = Enumerable.Range(0, taskCount).Select(t => Task.Run(() =>
        {
            for (var i = 0; i < parsesPerTask; i++)
            {
                var n = t * parsesPerTask + i;

                var expr = $"\"value-{n}\"".ParseToTextExpression();

                var literal = Assert.IsType<TeLiteralString>(expr);
                Assert.Equal($"value-{n}", literal.Text);
            }
        }));

        await Task.WhenAll(tasks);
    }
}
