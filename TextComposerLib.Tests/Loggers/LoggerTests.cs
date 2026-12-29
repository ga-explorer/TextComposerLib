using TextComposerLib.Loggers.EventLog;
using TextComposerLib.Loggers.Progress;

namespace TextComposerLib.Tests.Loggers;

/// <summary>
/// A minimal progress-reporting source used to drive <see cref="ProgressComposer"/> in tests.
/// </summary>
public sealed class TestProgressSource : IProgressReportSource
{
    public string ProgressSourceId { get; } = "test-source";

    public ProgressComposer Progress { get; } = new();
}

/// <summary>
/// Validation tests for the progress reporting and event log components.
/// </summary>
public class ProgressComposerTests
{
    [Fact]
    public void ReportStart_ReturnsIdAndRaisesEvent()
    {
        var source = new TestProgressSource();
        ProgressEventArgs? received = null;
        source.Progress.ProgressEvent += (_, e) => received = e;

        var id = source.ReportStart("task", "details");

        Assert.True(id >= 0);
        Assert.NotNull(received);
        Assert.Equal("task", received.Title);
        Assert.Equal("details", received.Details);
        Assert.Equal(ProgressEventArgsKind.Start, received.Kind);
    }

    [Fact]
    public void ReportFinish_LinksToStartEvent()
    {
        var source = new TestProgressSource();
        var startId = source.ReportStart("task");
        ProgressEventArgs? received = null;
        source.Progress.ProgressEvent += (_, e) => received = e;

        source.ReportFinish(startId, "done", ProgressEventArgsResult.Success);

        Assert.NotNull(received);
        Assert.Equal(ProgressEventArgsKind.Finish, received.Kind);
        //The start event's title was copied onto the finish event
        Assert.Equal("task", received.Title);
        Assert.Equal(ProgressEventArgsResult.Success, received.Result);
    }

    [Fact]
    public void Report_WhenDisabled_ReturnsMinusOne()
    {
        var source = new TestProgressSource();
        source.Progress.Enabled = false;

        Assert.Equal(-1, source.ReportStart("task"));
        Assert.Equal(-1, source.ReportNormal("task", "details"));
    }

    [Fact]
    public void DisableAfterNextReport_DisablesAfterOneEvent()
    {
        var source = new TestProgressSource();
        source.Progress.DisableAfterNextReport = true;

        Assert.True(source.Progress.Enabled);
        source.ReportNormal("one", "event");
        Assert.False(source.Progress.Enabled);
    }

    [Fact]
    public void ReportError_RaisesErrorEvent()
    {
        var source = new TestProgressSource();
        TextComposerLib.Loggers.Progress.ErrorEventArgs? received = null;
        source.Progress.ErrorEvent += (_, e) => received = e;

        source.ReportError(new InvalidOperationException("boom"));

        Assert.NotNull(received);
        Assert.Equal(ProgressEventArgsKind.Error, received.Kind);
        Assert.NotNull(received.Error);
    }

    [Fact]
    public void RequestStop_ThenCheckRequestStop_ThrowsCancellation()
    {
        var source = new TestProgressSource();
        source.SetProgressRunning();

        source.Progress.RequestStop();
        Assert.Equal(ProgressComposerStatus.RunningRequestStop, source.Progress.Status);

        Assert.Throws<OperationCanceledException>(() => source.Progress.CheckRequestStop());
        Assert.Equal(ProgressComposerStatus.NotRunning, source.Progress.Status);
    }

    [Fact]
    public void FinishTimeText_UsesFinishTimeNotStartTime()
    {
        var source = new TestProgressSource();
        var startId = source.ReportStart("task");
        source.ReportFinish(startId, "done");

        var finish = source.Progress.History.ReadHistory()
            .First(e => e.Kind == ProgressEventArgsKind.Finish);

        //Regression test: FinishTimeText used to return the formatted START time
        Assert.Equal(
            finish.FinishTime.ToString("O"),
            finish.FinishTimeText);
    }
}

public class EventLogComposerTests
{
    [Fact]
    public void StartEvent_EndEvent_TracksSpan()
    {
        var log = new EventLogComposer();

        var id = log.StartEvent("outer");
        log.StartEvent("inner");
        log.EndEvent(log.Events().Last().EventId);
        log.EndEvent(id);

        var outer = log.EndEvent(id);
        //Ending an already-ended event is a no-op
        Assert.True(outer.EventEnded);
        Assert.True(outer.Span >= TimeSpan.Zero);
    }

    [Fact]
    public void NestedEvents_BuildParentChildHierarchy()
    {
        var log = new EventLogComposer();

        var outerId = log.StartEvent("outer");
        var innerId = log.StartEvent("inner");
        log.EndEvent(innerId);
        log.EndEvent(outerId);

        var inner = log.Events().First(e => e.EventId == innerId);

        Assert.True(inner.HasParentEvent);
        Assert.Equal("outer", inner.ParentEvent?.EventName);
        Assert.Single(log.RootEvents());
    }

    [Fact]
    public void RootEventsSpan_SumsSpansByEventName()
    {
        var log = new EventLogComposer();

        var id1 = log.StartEvent("job");
        log.EndEvent(id1);
        var id2 = log.StartEvent("job");
        log.EndEvent(id2);

        var spans = log.RootEventsSpan();

        Assert.True(spans.ContainsKey("job"));
        Assert.True(spans["job"] >= TimeSpan.Zero);
    }

    [Fact]
    public void Clear_RemovesAllEvents()
    {
        var log = new EventLogComposer();

        var id = log.StartEvent("a");
        log.EndEvent(id);
        log.Clear();

        Assert.Empty(log.Events());
        Assert.Empty(log.RootEvents());
    }
}
