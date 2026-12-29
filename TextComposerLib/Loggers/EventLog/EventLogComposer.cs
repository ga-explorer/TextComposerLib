using System.Text;

namespace TextComposerLib.Loggers.EventLog;

/// <summary>
/// Composes a hierarchical event log: events are started and ended by ID, may be nested as sub-events,
/// and expose their names, timings, and spans.
/// </summary>
public sealed class EventLogComposer
{
    private EventLogComposerPeriod? _activeEvent;

    private readonly List<EventLogComposerPeriod> _rootEvents =
        new List<EventLogComposerPeriod>();

    private readonly Dictionary<int, EventLogComposerPeriod> _events =
        new Dictionary<int, EventLogComposerPeriod>();



    /// <summary>
    /// Clears all recorded events.
    /// </summary>
    public void Clear()
    {
        _activeEvent = null;
        _rootEvents.Clear();
        _events.Clear();
    }

    /// <summary>
    /// Returns all recorded event periods.
    /// </summary>
    /// <returns>All event periods, in creation order.</returns>
    public IEnumerable<EventLogComposerPeriod> Events()
    {
        return _events.Select(pair => pair.Value);
    }

    /// <summary>
    /// Returns the distinct names of all recorded events.
    /// </summary>
    /// <returns>The distinct event names.</returns>
    public IEnumerable<string> EventNames()
    {
        return _events.Select(pair => pair.Value.EventName).Distinct();
    }

    /// <summary>
    /// Computes the total time span of the top-level root events grouped by event name.
    /// Each root occurrence is summed exactly once, even when a root event contains a
    /// nested event with the same name.
    /// </summary>
    /// <returns>A dictionary of event name to total time span.</returns>
    public Dictionary<string, TimeSpan> RootEventsSpan()
    {
        var result = new Dictionary<string, TimeSpan>();

        //Iterate only the top-level root events; descending into sub-events here
        //would double-count nested events sharing their root's name
        foreach (var rootEvent in _rootEvents)
        {
            if (result.TryGetValue(rootEvent.EventName, out var span))
                result[rootEvent.EventName] = span + rootEvent.Span;
            else
                result.Add(rootEvent.EventName, rootEvent.Span);
        }

        return result;
    }

    /// <summary>
    /// Renders the root-events spans as a "name: span" line per event name.
    /// </summary>
    /// <returns>The rendered text.</returns>
    public string RootEventsSpanToString()
    {
        var dict = RootEventsSpan();

        var s = new StringBuilder();

        foreach (var pair in dict)
            s.Append(pair.Key)
                .Append(": ")
                .AppendLine(pair.Value.ToString());

        return s.ToString();
    }

    /// <summary>
    /// Returns all event periods with the given name.
    /// </summary>
    /// <param name="eventName">The event name to filter by.</param>
    /// <returns>The matching event periods.</returns>
    public IEnumerable<EventLogComposerPeriod> Events(string eventName)
    {
        return 
            _events
                .Where(pair => pair.Value.EventName == eventName)
                .Select(pair => pair.Value);
    }

    /// <summary>
    /// Returns all event periods that have not ended yet.
    /// </summary>
    /// <returns>The still-active event periods.</returns>
    public IEnumerable<EventLogComposerPeriod> ActiveEvents()
    {
        return 
            _events
                .Where(pair => ! pair.Value.EventEnded)
                .Select(pair => pair.Value);
    }

    /// <summary>
    /// Returns all root event periods (events started while no other event was active).
    /// </summary>
    /// <returns>The root event periods.</returns>
    public IEnumerable<EventLogComposerPeriod> RootEvents()
    {
        return _rootEvents;
    }

    /// <summary>
    /// Returns all event periods with the given name, searching the whole root-event trees
    /// including the sub-events of matching events (a matching event is yielded and its
    /// sub-events are still searched for further matches).
    /// </summary>
    /// <param name="eventName">The event name to search for.</param>
    /// <returns>The matching event periods.</returns>
    public IEnumerable<EventLogComposerPeriod> RootEvents(string eventName)
    {
        foreach (var rootEvent in _rootEvents)
        {
            var stack = new Stack<EventLogComposerPeriod>();

            stack.Push(rootEvent);

            while (stack.Count > 0)
            {
                var eventPeriod = stack.Pop();

                if (eventPeriod.EventName == eventName)
                    yield return eventPeriod;

                if (!eventPeriod.HasSubEvents)
                    continue;

                foreach (var subEvent in eventPeriod.SubEvents)
                    stack.Push(subEvent);
            }
        }
    }


    /// <summary>
    /// Starts a new event, nested under the currently active event when there is one, and makes it the active event.
    /// </summary>
    /// <param name="eventName">The name of the event to start.</param>
    /// <returns>The new event's ID, to be passed to <see cref="EndEvent(int)"/>.</returns>
    public int StartEvent(string eventName)
    {
        var eventPeriod = new EventLogComposerPeriod(eventName);

        _events.Add(eventPeriod.EventId, eventPeriod);

        if (_activeEvent == null)
        {
            _rootEvents.Add(eventPeriod);
        }
        else
        {
            eventPeriod.ParentEvent = _activeEvent;

            _activeEvent.AddSubEvent(eventPeriod);
        }

        _activeEvent = eventPeriod;

        return eventPeriod.EventId;
    }

    /// <summary>
    /// Ends the event with the given ID and restores its parent as the active event.
    /// When the ended event is not the innermost open event, all its still-open
    /// descendants are implicitly ended (innermost first) before the event itself
    /// is ended.
    /// </summary>
    /// <param name="id">The ID returned by <see cref="StartEvent(string)"/>.</param>
    /// <returns>The ended event period.</returns>
    public EventLogComposerPeriod EndEvent(int id)
    {
        var eventPeriod = _events[id];

        //The open events always form a single chain from the innermost open event
        //(_activeEvent) up to its root. When the ended event is an ancestor of the
        //active event, implicitly end all still-open descendants, innermost first
        if (_activeEvent is not null && !ReferenceEquals(_activeEvent, eventPeriod))
        {
            var isDescendant = false;

            for (var parent = _activeEvent; parent is not null; parent = parent.ParentEvent)
            {
                if (ReferenceEquals(parent, eventPeriod))
                {
                    isDescendant = true;
                    break;
                }
            }

            if (isDescendant)
            {
                while (_activeEvent is not null && !ReferenceEquals(_activeEvent, eventPeriod))
                {
                    var innerEvent = _activeEvent;

                    _activeEvent = innerEvent.ParentEvent;

                    innerEvent.EndEvent();
                }
            }
        }

        eventPeriod.EndEvent();

        _activeEvent = eventPeriod.ParentEvent;

        return eventPeriod;
    }

    /// <summary>
    /// Renders all recorded event periods, one per line.
    /// </summary>
    /// <returns>The rendered event log text.</returns>
    public override string ToString()
    {
        var s = new StringBuilder();

        foreach (var pair in _events)
            s.Append(pair.Value);

        return s.ToString();
    }
}