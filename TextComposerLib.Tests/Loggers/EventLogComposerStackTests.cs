using TextComposerLib.Loggers.EventLog;

namespace TextComposerLib.Tests.Loggers;

/// <summary>
/// Validation tests for the <see cref="EventLogComposer"/> event stack semantics:
/// implicit ending of open descendants, descending name search, and span accounting.
/// </summary>
public class EventLogComposerStackTests
{
    [Fact]
    public void RootEvents_ByName_FindsNestedSameNameEvents()
    {
        var log = new EventLogComposer();

        var outerId = log.StartEvent("job");
        var innerId = log.StartEvent("job");
        log.EndEvent(innerId);
        log.EndEvent(outerId);

        var jobs = log.RootEvents("job").ToList();

        Assert.Equal(2, jobs.Count);
        Assert.Contains(jobs, e => e.EventId == outerId);
        Assert.Contains(jobs, e => e.EventId == innerId);
    }

    [Fact]
    public void RootEvents_ByName_DescendsIntoMatchingEventSubtrees()
    {
        //A matching event is yielded and its sub-events are still searched
        var log = new EventLogComposer();

        var rootId = log.StartEvent("a");
        var midId = log.StartEvent("a");
        var leafId = log.StartEvent("a");
        log.EndEvent(leafId);
        log.EndEvent(midId);
        log.EndEvent(rootId);

        Assert.Equal(3, log.RootEvents("a").Count());
    }

    [Fact]
    public void EndEvent_OuterEvent_ImplicitlyEndsOpenDescendants()
    {
        var log = new EventLogComposer();

        var outerId = log.StartEvent("outer");
        var innerId = log.StartEvent("inner");
        var innermostId = log.StartEvent("innermost");

        var outer = log.EndEvent(outerId);

        Assert.True(outer.EventEnded);

        var inner = log.Events().First(e => e.EventId == innerId);
        var innermost = log.Events().First(e => e.EventId == innermostId);

        //The still-open descendants were implicitly ended
        Assert.True(inner.EventEnded);
        Assert.True(innermost.EventEnded);
        Assert.Empty(log.ActiveEvents());

        //The parent chain is intact after the implicit endings
        Assert.Equal("outer", inner.ParentEvent?.EventName);
        Assert.Equal("inner", innermost.ParentEvent?.EventName);

        //After ending the outer event the log has no active event; a new
        //event becomes a new root
        var newId = log.StartEvent("after");
        Assert.Equal(2, log.RootEvents().Count());
        log.EndEvent(newId);
    }

    [Fact]
    public void EndEvent_AlreadyEndedEvent_LeavesActiveChainUnchanged()
    {
        var log = new EventLogComposer();

        var firstId = log.StartEvent("first");
        log.EndEvent(firstId);

        var secondId = log.StartEvent("second");
        var nestedId = log.StartEvent("nested");

        //Ending an already-ended event that is not an ancestor of the active
        //event must not end the open events
        log.EndEvent(firstId);

        var nested = log.Events().First(e => e.EventId == nestedId);
        var second = log.Events().First(e => e.EventId == secondId);

        Assert.False(nested.EventEnded);
        Assert.False(second.EventEnded);

        //The active chain can still be ended normally
        log.EndEvent(nestedId);
        log.EndEvent(secondId);

        Assert.True(nested.EventEnded);
        Assert.True(second.EventEnded);
    }

    [Fact]
    public void RootEventsSpan_WithSameNameNestedEvent_SumsEachRootOnce()
    {
        var log = new EventLogComposer();

        var rootId = log.StartEvent("job");
        var nestedId = log.StartEvent("job");
        log.EndEvent(nestedId);
        var root = log.EndEvent(rootId);

        var spans = log.RootEventsSpan();

        var entry = Assert.Single(spans);
        Assert.Equal("job", entry.Key);
        //The nested same-name event must not be counted in addition to its root
        Assert.Equal(root.Span, entry.Value);
    }

    [Fact]
    public void RootEventsSpan_MultipleRootOccurrences_SumsAllRoots()
    {
        var log = new EventLogComposer();

        var firstId = log.StartEvent("job");
        log.EndEvent(firstId);
        var secondId = log.StartEvent("job");
        log.EndEvent(secondId);
        var otherId = log.StartEvent("other");
        log.EndEvent(otherId);

        var spans = log.RootEventsSpan();

        var first = log.Events().First(e => e.EventId == firstId);
        var second = log.Events().First(e => e.EventId == secondId);
        var other = log.Events().First(e => e.EventId == otherId);

        Assert.Equal(first.Span + second.Span, spans["job"]);
        Assert.Equal(other.Span, spans["other"]);
    }
}
