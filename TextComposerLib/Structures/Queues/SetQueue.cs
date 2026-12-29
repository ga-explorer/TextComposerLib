using System.Collections;

namespace TextComposerLib.Structures.Queues;

/// <summary>
/// A FIFO queue that silently ignores values already waiting in the queue.
/// Once a value is dequeued it may be enqueued again.
/// </summary>
/// <typeparam name="T">The value type.</typeparam>
public sealed class SetQueue<T> :
    IReadOnlyCollection<T>
{
    private readonly HashSet<T> _set = new HashSet<T>();
    private readonly Queue<T> _queue = new Queue<T>();


    /// <summary>
    /// True when the queue holds no values.
    /// </summary>
    public bool IsEmpty
        => _queue.Count == 0;

    /// <summary>
    /// The number of values currently in the queue.
    /// </summary>
    public int Count
        => _queue.Count;


    /// <summary>
    /// Removes all values from the queue and its duplicate-tracking set.
    /// </summary>
    /// <returns>This queue, for chaining.</returns>
    public SetQueue<T> Clear()
    {
        _set.Clear();
        _queue.Clear();

        return this;
    }

    /// <summary>
    /// Enqueues a value unless it is already waiting in the queue, in which case the call is ignored.
    /// </summary>
    /// <param name="value">The value to enqueue.</param>
    /// <returns>This queue, for chaining.</returns>
    public SetQueue<T> Enqueue(T value)
    {
        if (!_set.Add(value)) return this;

        _queue.Enqueue(value);

        return this;
    }

    /// <summary>
    /// Removes and returns the value at the front of the queue, also removing it from the
    /// duplicate-tracking set so it can be enqueued again.
    /// </summary>
    /// <returns>The dequeued value.</returns>
    public T Dequeue()
    {
        var item = _queue.Dequeue();
        _set.Remove(item);

        return item;
    }

    /// <summary>
    /// Returns the value at the front of the queue without removing it.
    /// </summary>
    /// <returns>The value at the front of the queue.</returns>
    public T Peek()
    {
        return _queue.Peek();
    }

    /// <summary>
    /// Enumerates the queued values in FIFO order.
    /// </summary>
    /// <returns>An enumerator over the queued values.</returns>
    public IEnumerator<T> GetEnumerator()
    {
        return _queue.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}