using System.Text;
using TextComposerLib.Structures;

namespace TextComposerLib.Loggers.EventLog;

/// <summary>
/// A single period in an event log: a named event with a start time, an end time, and its nested sub-events.
/// </summary>
public sealed class EventLogComposerPeriod
{
    private static readonly IntegerSequenceGenerator SeqGen = new IntegerSequenceGenerator();


    /// <summary>The event's unique ID.</summary>
    public int EventId { get; }

    /// <summary>The event's name.</summary>
    public string EventName { get; }

    /// <summary>The parent event period, or null for a root event.</summary>
    public EventLogComposerPeriod? ParentEvent { get; internal set; }

    /// <summary>The event's start time.</summary>
    public DateTime Start { get; }

    /// <summary>The event's end time.</summary>
    public DateTime End { get; private set; }

    /// <summary>True when the event has ended.</summary>
    public bool EventEnded { get; private set; }

    private List<EventLogComposerPeriod>? _subEvents;


    /// <summary>The time span between the event's start and end.</summary>
    public TimeSpan Span => End - Start;

    /// <summary>True when this event is nested inside a parent event.</summary>
    public bool HasParentEvent => ParentEvent != null;

    /// <summary>True when this event has sub-events.</summary>
    public bool HasSubEvents => _subEvents != null && _subEvents.Count > 0;

    /// <summary>The number of sub-events of this event.</summary>
    public int SubEventsCount => _subEvents?.Count ?? 0;

    /// <summary>The sub-events of this event.</summary>
    public IEnumerable<EventLogComposerPeriod> SubEvents => _subEvents ?? Enumerable.Empty<EventLogComposerPeriod>();


    /// <summary>
    /// Initializes a new event period with the given name, a fresh ID, and the current time as its start time.
    /// </summary>
    /// <param name="eventName">The event's name.</param>
    internal EventLogComposerPeriod(string eventName)
    {
        Start = DateTime.Now;

        EventId = SeqGen.GetNewCountId();

        EventName = eventName;
    }


    /// <summary>
    /// Adds the given period as a sub-event of this event.
    /// </summary>
    /// <param name="subEvent">The sub-event to add.</param>
    internal void AddSubEvent(EventLogComposerPeriod subEvent)
    {
        if (_subEvents == null)
            _subEvents = new List<EventLogComposerPeriod>();

        _subEvents.Add(subEvent);
    }

    private void EndEvent(DateTime endTime)
    {
        if (EventEnded)
            return;

        End = endTime;
        EventEnded = true;

        if (_subEvents == null || _subEvents.Count == 0)
            return;

        foreach (var subEvent in _subEvents)
            subEvent.EndEvent(End);
    }

    /// <summary>
    /// Ends this event at the current time, recursively ending all its sub-events at the same time.
    /// </summary>
    internal void EndEvent()
    {
        EndEvent(DateTime.Now);
    }


    /// <summary>
    /// Renders the event as "&lt;id&gt; name: start -&gt; end = span" (or "not ended").
    /// </summary>
    /// <returns>The rendered event text.</returns>
    public override string ToString()
    {
        var s = new StringBuilder();

        s.Append("<")
            .Append(EventId)
            .Append("> ")
            .Append(EventName)
            .Append(": ")
            .Append(Start.TimeOfDay)
            .Append(" -> ");

        if (EventEnded)
            s.Append(End.TimeOfDay)
                .Append(" = ")
                .AppendLine(Span.ToString());
        else
            s.AppendLine("not ended");

        return s.ToString();
    }
}