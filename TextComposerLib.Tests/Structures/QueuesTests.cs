using TextComposerLib.Structures.Queues;
using IntStringQueue = TextComposerLib.Structures.Queues.PriorityQueue<int, string>;
using IntIntQueue = TextComposerLib.Structures.Queues.PriorityQueue<int, int>;

namespace TextComposerLib.Tests.Structures;

/// <summary>
/// Tests for PriorityQueue (min-heap ordering and merging) and SetQueue (dedup behavior).
/// </summary>
public class QueuesTests
{
    [Fact]
    public void PriorityQueue_DequeuesInAscendingPriorityOrder()
    {
        var queue = new IntStringQueue();

        queue.Enqueue(5, "e");
        queue.Enqueue(1, "a");
        queue.Enqueue(4, "d");
        queue.Enqueue(2, "b");
        queue.Enqueue(3, "c");

        Assert.Equal(5, queue.Count);
        Assert.Equal("a", queue.PeekValue());

        Assert.Equal("a", queue.DequeueValue());
        Assert.Equal("b", queue.DequeueValue());
        Assert.Equal("c", queue.DequeueValue());
        Assert.Equal("d", queue.DequeueValue());
        Assert.Equal("e", queue.DequeueValue());

        Assert.True(queue.IsEmpty);
        Assert.Throws<InvalidOperationException>(() => queue.Dequeue());
    }

    [Fact]
    public void PriorityQueue_PeekDoesNotRemove()
    {
        var queue = new IntStringQueue();
        queue.Enqueue(1, "a");
        queue.Enqueue(2, "b");

        Assert.Equal(1, queue.Peek().Key);
        Assert.Equal("a", queue.PeekValue());
        Assert.Equal(2, queue.Count);
    }

    [Fact]
    public void PriorityQueue_CustomComparerIsUsed()
    {
        // A descending comparer turns the min-heap into a max-queue.
        var queue = new IntStringQueue(
            Comparer<int>.Create((x, y) => y.CompareTo(x))
        );

        queue.Enqueue(1, "a");
        queue.Enqueue(5, "e");
        queue.Enqueue(3, "c");

        Assert.Equal("e", queue.DequeueValue());
        Assert.Equal("c", queue.DequeueValue());
        Assert.Equal("a", queue.DequeueValue());
    }

    [Fact]
    public void PriorityQueue_MergeQueues_WithExplicitComparer_Regression()
    {
        // A descending (max-first) queue...
        var descending = new IntStringQueue(
            Comparer<int>.Create((x, y) => y.CompareTo(x))
        );
        descending.Enqueue(1, "a1");
        descending.Enqueue(3, "a3");
        descending.Enqueue(5, "a5");

        // ...and an ascending queue.
        var ascending = new IntStringQueue(Comparer<int>.Default);
        ascending.Enqueue(2, "b2");
        ascending.Enqueue(4, "b4");

        // Merging with an explicit ascending comparer must produce a queue that
        // dequeues in ascending priority order regardless of the source comparers.
        var merged = IntStringQueue.MergeQueues(
            descending,
            ascending,
            Comparer<int>.Default
        );

        Assert.Equal(5, merged.Count);

        var priorities = new List<int>();
        while (!merged.IsEmpty)
            priorities.Add(merged.Dequeue().Key);

        Assert.Equal(new[] { 1, 2, 3, 4, 5 }, priorities);
    }

    [Fact]
    public void PriorityQueue_MergeQueues_EqualComparers()
    {
        var q1 = new IntIntQueue(Comparer<int>.Default);
        q1.Enqueue(1, 1);
        q1.Enqueue(3, 3);

        var q2 = new IntIntQueue(Comparer<int>.Default);
        q2.Enqueue(2, 2);

        var merged = IntIntQueue.MergeQueues(q1, q2);

        Assert.Equal(
            new[] { 1, 2, 3 },
            new[] { merged.DequeueValue(), merged.DequeueValue(), merged.DequeueValue() }
        );
    }

    [Fact]
    public void PriorityQueue_MergeQueues_DifferentComparersWithoutExplicitComparerThrows()
    {
        var q1 = new IntIntQueue(Comparer<int>.Default);
        var q2 = new IntIntQueue(
            Comparer<int>.Create((x, y) => y.CompareTo(x))
        );

        Assert.Throws<InvalidOperationException>(
            () => IntIntQueue.MergeQueues(q1, q2)
        );
    }

    [Fact]
    public void PriorityQueue_ConstructorFromDataHeapifies()
    {
        var data = new[]
        {
            new KeyValuePair<int, string>(5, "e"),
            new KeyValuePair<int, string>(1, "a"),
            new KeyValuePair<int, string>(3, "c")
        };

        var queue = new IntStringQueue(data);

        Assert.Equal("a", queue.DequeueValue());
        Assert.Equal("c", queue.DequeueValue());
        Assert.Equal("e", queue.DequeueValue());
    }

    [Fact]
    public void SetQueue_DeduplicatesWhileQueued()
    {
        var queue = new SetQueue<string>();

        queue.Enqueue("a");
        queue.Enqueue("b");
        queue.Enqueue("a");
        queue.Enqueue("c");
        queue.Enqueue("b");

        Assert.Equal(3, queue.Count);
        Assert.False(queue.IsEmpty);
    }

    [Fact]
    public void SetQueue_DequeuesInFifoOrder()
    {
        var queue = new SetQueue<int>();

        queue.Enqueue(3);
        queue.Enqueue(1);
        queue.Enqueue(3);
        queue.Enqueue(2);

        Assert.Equal(3, queue.Peek());

        Assert.Equal(3, queue.Dequeue());
        Assert.Equal(1, queue.Dequeue());
        Assert.Equal(2, queue.Dequeue());
        Assert.True(queue.IsEmpty);
    }

    [Fact]
    public void SetQueue_AllowsReenqueueAfterDequeue()
    {
        var queue = new SetQueue<string>();

        queue.Enqueue("a");
        queue.Enqueue("a");
        Assert.Equal(1, queue.Count);

        Assert.Equal("a", queue.Dequeue());

        // After dequeuing, the value is no longer considered a duplicate.
        queue.Enqueue("a");
        Assert.Equal(1, queue.Count);
        Assert.Equal("a", queue.Peek());
    }

    [Fact]
    public void SetQueue_Clear()
    {
        var queue = new SetQueue<int>();

        queue.Enqueue(1);
        queue.Enqueue(2);
        queue.Clear();

        Assert.True(queue.IsEmpty);
        Assert.Equal(0, queue.Count);

        // A cleared queue accepts values again.
        queue.Enqueue(1);
        Assert.Equal(1, queue.Count);
    }
}
