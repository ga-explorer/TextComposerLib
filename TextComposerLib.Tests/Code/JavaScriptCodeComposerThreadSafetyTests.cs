using System.Threading;
using TextComposerLib.Code.JavaScript;

namespace TextComposerLib.Tests.Code;

/// <summary>
/// Validation tests for the thread safety of <see cref="JavaScriptCodeComposer.DefaultComposer"/>:
/// each thread must transparently get its own composer instance, so concurrent use
/// never mixes statements composed on different threads.
/// </summary>
public class JavaScriptCodeComposerThreadSafetyTests
{
    [Fact]
    public void DefaultComposer_ReturnsSameInstanceOnSameThread()
    {
        JavaScriptCodeComposer.DefaultComposer.Clear();

        Assert.Same(
            JavaScriptCodeComposer.DefaultComposer,
            JavaScriptCodeComposer.DefaultComposer
        );

        var composer = JavaScriptCodeComposer.DefaultComposer;

        composer.CodeLine("let a = 1;");

        Assert.Contains("let a = 1;", JavaScriptCodeComposer.DefaultComposer.GetJsCode());
    }

    [Fact]
    public void DefaultComposer_ConcurrentThreads_EachSeeOnlyTheirOwnStatements()
    {
        const int threadCount = 2;

        // Ensures all threads Clear() before any thread appends, and all threads
        // append before any thread reads back its composed code.
        using var clearBarrier = new Barrier(threadCount);
        using var appendBarrier = new Barrier(threadCount);

        var results = new string[threadCount];
        var threads = new Thread[threadCount];

        for (var i = 0; i < threadCount; i++)
        {
            var index = i;

            threads[index] = new Thread(() =>
            {
                var composer = JavaScriptCodeComposer.DefaultComposer;

                composer.Clear();
                clearBarrier.SignalAndWait();

                composer.CodeLine($"let v{index} = {index};");
                appendBarrier.SignalAndWait();

                results[index] = composer.GetJsCode().Trim();
            });
        }

        foreach (var thread in threads)
            thread.Start();

        foreach (var thread in threads)
            thread.Join();

        Assert.Equal("let v0 = 0;", results[0]);
        Assert.Equal("let v1 = 1;", results[1]);
    }
}
