using System.Runtime.CompilerServices;

namespace TextComposerLib.Structures.Tuples;

/// <summary>
/// Extension and static utility methods for tuples of two to six items
/// (pairs, triplets, quads, quints, and hexads) and for sequences of System.Tuple items.
/// </summary>
public static class TupleUtils
{
    /// <summary>
    /// Find the modulus of a over b assuming b is a positive integer
    /// See this for more details:
    /// https://blogs.msdn.microsoft.com/ericlippert/2011/12/05/whats-the-difference-remainder-vs-modulus/
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int Mod(this int a, int b)
    {
        var r = a % b;
        return (r < 0) ? (r + b) : r;

        //This is slower by about 33%
        //return (a % b + b) % b;
    }

    /// <summary>
    /// Computes the modulus of m over n, always returning a non-negative result for a positive divisor.
    /// </summary>
    /// <param name="m">The dividend.</param>
    /// <param name="n">The divisor, assumed to be positive.</param>
    /// <returns>The non-negative modulus of m over n.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long Mod(this long m, long n)
    {
        var k = m % n;
        return (k < 0) ? (k + n) : k;
    }


    /// <summary>
    /// Swaps the two items of each System.Tuple in the sequence.
    /// </summary>
    /// <param name="tupleList">The sequence of tuples.</param>
    /// <returns>A sequence of tuples with the two items swapped.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<Tuple<T2, T1>> SwapItem12<T1, T2>(this IEnumerable<Tuple<T1, T2>> tupleList)
    {
        return tupleList.Select(t => new Tuple<T2, T1>(
            t.Item2,
            t.Item1
        ));
    }

    /// <summary>
    /// Maps only the first item of each System.Tuple in the sequence, leaving the second item unchanged.
    /// </summary>
    /// <param name="tupleList">The sequence of tuples.</param>
    /// <param name="itemMapping">The mapping applied to the first item of each tuple.</param>
    /// <returns>A sequence of tuples with mapped first items.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<Tuple<T3, T2>> MapItem1<T1, T2, T3>(this IEnumerable<Tuple<T1, T2>> tupleList, Func<T1, T3> itemMapping)
    {
        return tupleList.Select(t => new Tuple<T3, T2>(
            itemMapping(t.Item1),
            t.Item2
        ));
    }
        
    /// <summary>
    /// Maps only the first item of each System.Tuple in the sequence, leaving the second item unchanged.
    /// The mapping receives the other (second) item of each tuple as its second argument.
    /// </summary>
    /// <param name="tupleList">The sequence of tuples.</param>
    /// <param name="itemMapping">The mapping applied to the first item of each tuple; its second argument is the tuple's second item.</param>
    /// <returns>A sequence of tuples with mapped first items.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<Tuple<T3, T2>> MapItem1<T1, T2, T3>(this IEnumerable<Tuple<T1, T2>> tupleList, Func<T1, T2, T3> itemMapping)
    {
        return tupleList.Select(t => new Tuple<T3, T2>(
            itemMapping(t.Item1, t.Item2),
            t.Item2
        ));
    }

    /// <summary>
    /// Maps only the second item of each System.Tuple in the sequence, leaving the first item unchanged.
    /// </summary>
    /// <param name="tupleList">The sequence of tuples.</param>
    /// <param name="itemMapping">The mapping applied to the second item of each tuple.</param>
    /// <returns>A sequence of tuples with mapped second items.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<Tuple<T1, T3>> MapItem2<T1, T2, T3>(this IEnumerable<Tuple<T1, T2>> tupleList, Func<T2, T3> itemMapping)
    {
        return tupleList.Select(t => new Tuple<T1, T3>(
            t.Item1,
            itemMapping(t.Item2)
        ));
    }

    /// <summary>
    /// Maps only the second item of each System.Tuple in the sequence, leaving the first item unchanged.
    /// The mapping receives the other (first) item of each tuple as its first argument.
    /// </summary>
    /// <param name="tupleList">The sequence of tuples.</param>
    /// <param name="itemMapping">The mapping applied to the second item of each tuple; its first argument is the tuple's first item.</param>
    /// <returns>A sequence of tuples with mapped second items.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<Tuple<T1, T3>> MapItem2<T1, T2, T3>(this IEnumerable<Tuple<T1, T2>> tupleList, Func<T1, T2, T3> itemMapping)
    {
        return tupleList.Select(t => new Tuple<T1, T3>(
            t.Item1,
            itemMapping(t.Item1, t.Item2)
        ));
    }


    /// <summary>
    /// Yields the two items of the pair in order.
    /// </summary>
    /// <param name="pair">The pair.</param>
    /// <returns>The pair's items in order.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<T> GetItems<T>(this IPair<T> pair)
    {
        yield return pair.Item1;
        yield return pair.Item2;
    }
        
    /// <summary>
    /// Gets the item of the pair at the given zero-based index.
    /// Throws IndexOutOfRangeException if the index is not 0 or 1.
    /// </summary>
    /// <param name="pair">The pair.</param>
    /// <param name="index">The zero-based item index.</param>
    /// <returns>The item at the given index.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T GetItem<T>(this IPair<T> pair, int index)
    {
        return index switch
        {
            0 => pair.Item1,
            1 => pair.Item2,
            _ => throw new IndexOutOfRangeException()
        };
    }

    /// <summary>
    /// Returns the two items of the pair as a new array.
    /// </summary>
    /// <param name="pair">The pair.</param>
    /// <returns>A new array containing the pair's items in order.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T[] GetItemArray<T>(this IPair<T> pair)
    {
        return
        [
            pair.Item1, 
            pair.Item2
        ];
    }


    /// <summary>
    /// Applies the mapping to the items of each pair in the sequence, yielding one result per pair.
    /// </summary>
    /// <param name="tupleList">The sequence of pairs.</param>
    /// <param name="itemMapping">The mapping applied to each pair's items.</param>
    /// <returns>A sequence of one mapped result per pair.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<T2> MapTuples<T, T2>(this IEnumerable<IPair<T>> tupleList, Func<T, T, T2> itemMapping)
    {
        return tupleList.Select(t => 
            itemMapping(t.Item1, t.Item2)
        );
    }
    
    /// <summary>
    /// Applies the mapping to the items of each triplet in the sequence, yielding one result per triplet.
    /// </summary>
    /// <param name="tupleList">The sequence of triplets.</param>
    /// <param name="itemMapping">The mapping applied to each triplet's items.</param>
    /// <returns>A sequence of one mapped result per triplet.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<T2> MapTuples<T, T2>(this IEnumerable<ITriplet<T>> tupleList, Func<T, T, T, T2> itemMapping)
    {
        return tupleList.Select(t => 
            itemMapping(t.Item1, t.Item2, t.Item3)
        );
    }
    
    /// <summary>
    /// Applies the mapping to the items of each quad in the sequence, yielding one result per quad.
    /// </summary>
    /// <param name="tupleList">The sequence of quads.</param>
    /// <param name="itemMapping">The mapping applied to each quad's items.</param>
    /// <returns>A sequence of one mapped result per quad.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<T2> MapTuples<T, T2>(this IEnumerable<IQuad<T>> tupleList, Func<T, T, T, T, T2> itemMapping)
    {
        return tupleList.Select(t => 
            itemMapping(t.Item1, t.Item2, t.Item3, t.Item4)
        );
    }
    
    /// <summary>
    /// Applies the mapping to the items of each quint in the sequence, yielding one result per quint.
    /// </summary>
    /// <param name="tupleList">The sequence of quints.</param>
    /// <param name="itemMapping">The mapping applied to each quint's items.</param>
    /// <returns>A sequence of one mapped result per quint.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<T2> MapTuples<T, T2>(this IEnumerable<IQuint<T>> tupleList, Func<T, T, T, T, T, T2> itemMapping)
    {
        return tupleList.Select(t => 
            itemMapping(t.Item1, t.Item2, t.Item3, t.Item4, t.Item5)
        );
    }
    
    /// <summary>
    /// Applies the mapping to the items of each hexad in the sequence, yielding one result per hexad.
    /// </summary>
    /// <param name="tupleList">The sequence of hexads.</param>
    /// <param name="itemMapping">The mapping applied to each hexad's items.</param>
    /// <returns>A sequence of one mapped result per hexad.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<T2> MapTuples<T, T2>(this IEnumerable<IHexad<T>> tupleList, Func<T, T, T, T, T, T, T2> itemMapping)
    {
        return tupleList.Select(t => 
            itemMapping(t.Item1, t.Item2, t.Item3, t.Item4, t.Item5, t.Item6)
        );
    }


    /// <summary>
    /// Applies the mapping to each item of the pair, returning a new pair of mapped items.
    /// </summary>
    /// <param name="pair">The pair.</param>
    /// <param name="itemMapping">The mapping applied to each item.</param>
    /// <returns>A new pair of mapped items.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Pair<T2> MapItems<T, T2>(this IPair<T> pair, Func<T, T2> itemMapping)
    {
        return new Pair<T2>(
            itemMapping(pair.Item1), 
            itemMapping(pair.Item2)
        );
    }

    /// <summary>
    /// Applies the mapping to each item of the pair, returning a new pair of mapped items.
    /// The mapping receives the zero-based item index as its first argument.
    /// </summary>
    /// <param name="pair">The pair.</param>
    /// <param name="itemMapping">The mapping applied to each item; its first argument is the zero-based item index.</param>
    /// <returns>A new pair of mapped items.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Pair<T2> MapItems<T, T2>(this IPair<T> pair, Func<int, T, T2> itemMapping)
    {
        return new Pair<T2>(
            itemMapping(0, pair.Item1), 
            itemMapping(1, pair.Item2)
        );
    }

    /// <summary>
    /// Folds the pair's items left-to-right into a single value, starting from the given initial value.
    /// </summary>
    /// <param name="pair">The pair.</param>
    /// <param name="initialValue">The initial accumulator value.</param>
    /// <param name="itemMapping">The function combining the accumulator with each item, in left-to-right order.</param>
    /// <returns>The final accumulated value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T2 LeftFoldItems<T, T2>(this IPair<T> pair, T2 initialValue, Func<T2, T, T2> itemMapping)
    {
        return 
            itemMapping(
                itemMapping(
                    initialValue,
                    pair.Item1
                ),
                pair.Item2
            );
    }
        
    /// <summary>
    /// Like LeftFoldItems, but yields every intermediate accumulator value, starting with the initial value.
    /// </summary>
    /// <param name="pair">The pair.</param>
    /// <param name="initialValue">The initial accumulator value.</param>
    /// <param name="itemMapping">The function combining the accumulator with each item, in left-to-right order.</param>
    /// <returns>The sequence of intermediate accumulator values, initial value first.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<T2> LeftScanItems<T, T2>(this IPair<T> pair, T2 initialValue, Func<T2, T, T2> itemMapping)
    {
        var item = initialValue;
        yield return item;

        item = itemMapping(item, pair.Item1);
        yield return item;

        item = itemMapping(item, pair.Item2);
        yield return item;
    }

    /// <summary>
    /// Folds the pair's items right-to-left into a single value, starting from the given initial value.
    /// </summary>
    /// <param name="pair">The pair.</param>
    /// <param name="initialValue">The initial accumulator value.</param>
    /// <param name="itemMapping">The function combining each item with the accumulator, in right-to-left order.</param>
    /// <returns>The final accumulated value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T2 RightFoldItems<T, T2>(this IPair<T> pair, T2 initialValue, Func<T, T2, T2> itemMapping)
    {
        return 
            itemMapping(
                pair.Item1, 
                itemMapping(
                    pair.Item2, 
                    initialValue
                )
            );
    }
        
    /// <summary>
    /// Like RightFoldItems, but yields every intermediate accumulator value, starting with the initial value;
    /// the items are consumed in reverse order.
    /// </summary>
    /// <param name="pair">The pair.</param>
    /// <param name="initialValue">The initial accumulator value.</param>
    /// <param name="itemMapping">The function combining each item with the accumulator, in reverse item order.</param>
    /// <returns>The sequence of intermediate accumulator values, initial value first.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<T2> RightScanItems<T, T2>(this IPair<T> pair, T2 initialValue, Func<T, T2, T2> itemMapping)
    {
        var item = initialValue;
        yield return item;

        item = itemMapping(pair.Item2, item);
        yield return item;

        item = itemMapping(pair.Item1, item);
        yield return item;
    }

    /// <summary>
    /// Applies the mapping to both items of the pair at once and returns its result.
    /// </summary>
    /// <param name="pair">The pair.</param>
    /// <param name="itemMapping">The mapping applied to the pair's two items.</param>
    /// <returns>The result of the mapping.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T2 ReduceItems<T, T2>(this IPair<T> pair, Func<T, T, T2> itemMapping)
    {
        return itemMapping(pair.Item1, pair.Item2);
    }

    /// <summary>
    /// Returns a new pair containing (pair.Item2, nextItem)
    /// </summary>
    /// <param name="pair"></param>
    /// <param name="nextItem"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Pair<T> NextPair<T>(this IPair<T> pair, T nextItem)
    {
        return new Pair<T>(pair.Item2, nextItem);
    }

    /// <summary>
    /// Returns a new pair containing (previousItem, pair.Item1)
    /// </summary>
    /// <param name="pair"></param>
    /// <param name="previousItem"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Pair<T> PreviousPair<T>(this IPair<T> pair, T previousItem)
    {
        return new Pair<T>(previousItem, pair.Item1);
    }

    /// <summary>
    /// Returns a new pair containing (pair.Item2, pair.Item1)
    /// </summary>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Pair<T> SwapItems<T>(this IPair<T> pair)
    {
        return new Pair<T>(pair.Item2, pair.Item1);
    }
    
        
    /// <summary>
    /// Gets the item of the triplet at the given zero-based index.
    /// Throws IndexOutOfRangeException if the index is not 0, 1, or 2.
    /// </summary>
    /// <param name="triplet">The triplet.</param>
    /// <param name="index">The zero-based item index.</param>
    /// <returns>The item at the given index.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T GetItem<T>(this ITriplet<T> triplet, int index)
    {
        return index switch
        {
            0 => triplet.Item1,
            1 => triplet.Item2,
            2 => triplet.Item3,
            _ => throw new IndexOutOfRangeException()
        };
    }

    /// <summary>
    /// Yields the three items of the triplet in order.
    /// </summary>
    /// <param name="triplet">The triplet.</param>
    /// <returns>The triplet's items in order.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<T> GetItems<T>(this ITriplet<T> triplet)
    {
        yield return triplet.Item1;
        yield return triplet.Item2;
        yield return triplet.Item3;
    }
        
    /// <summary>
    /// Returns the three items of the triplet as a new array.
    /// </summary>
    /// <param name="triplet">The triplet.</param>
    /// <returns>A new array containing the triplet's items in order.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T[] GetItemArray<T>(this ITriplet<T> triplet)
    {
        return
        [
            triplet.Item1, 
            triplet.Item2,
            triplet.Item3
        ];
    }

    /// <summary>
    /// Applies the mapping to each item of the triplet, returning a new triplet of mapped items.
    /// </summary>
    /// <param name="triplet">The triplet.</param>
    /// <param name="itemMapping">The mapping applied to each item.</param>
    /// <returns>A new triplet of mapped items.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Triplet<T2> MapItems<T, T2>(this ITriplet<T> triplet, Func<T, T2> itemMapping)
    {
        return new Triplet<T2>(
            itemMapping(triplet.Item1), 
            itemMapping(triplet.Item2), 
            itemMapping(triplet.Item3)
        );
    }

    /// <summary>
    /// Applies the mapping to each item of the triplet, returning a new triplet of mapped items.
    /// The mapping receives the zero-based item index as its first argument.
    /// </summary>
    /// <param name="triplet">The triplet.</param>
    /// <param name="itemMapping">The mapping applied to each item; its first argument is the zero-based item index.</param>
    /// <returns>A new triplet of mapped items.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Triplet<T2> MapItems<T, T2>(this ITriplet<T> triplet, Func<int, T, T2> itemMapping)
    {
        return new Triplet<T2>(
            itemMapping(0, triplet.Item1), 
            itemMapping(1, triplet.Item2), 
            itemMapping(2, triplet.Item3)
        );
    }

    /// <summary>
    /// Reduces the triplet's items into a single value by applying the binary mapping left-associatively, without an initial value.
    /// </summary>
    /// <param name="triplet">The triplet.</param>
    /// <param name="itemMapping">The binary function combining items left-to-right.</param>
    /// <returns>The reduced value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T LeftReduceItems<T>(this ITriplet<T> triplet, Func<T, T, T> itemMapping)
    {
        return itemMapping(itemMapping(triplet.Item1, triplet.Item2), triplet.Item3);
    }

    /// <summary>
    /// Folds the triplet's items left-to-right into a single value, starting from the given initial value.
    /// </summary>
    /// <param name="triplet">The triplet.</param>
    /// <param name="initialValue">The initial accumulator value.</param>
    /// <param name="itemMapping">The function combining the accumulator with each item, in left-to-right order.</param>
    /// <returns>The final accumulated value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T2 LeftFoldItems<T, T2>(this ITriplet<T> triplet, T2 initialValue, Func<T2, T, T2> itemMapping)
    {
        return 
            itemMapping(
                itemMapping(
                    itemMapping(
                        initialValue,
                        triplet.Item1
                    ),
                    triplet.Item2
                ), 
                triplet.Item3
            );
    }
        
    /// <summary>
    /// Like LeftFoldItems, but yields every intermediate accumulator value, starting with the initial value.
    /// </summary>
    /// <param name="triplet">The triplet.</param>
    /// <param name="initialValue">The initial accumulator value.</param>
    /// <param name="itemMapping">The function combining the accumulator with each item, in left-to-right order.</param>
    /// <returns>The sequence of intermediate accumulator values, initial value first.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<T2> LeftScanItems<T, T2>(this ITriplet<T> triplet, T2 initialValue, Func<T2, T, T2> itemMapping)
    {
        var item = initialValue;
        yield return item;

        item = itemMapping(item, triplet.Item1);
        yield return item;

        item = itemMapping(item, triplet.Item2);
        yield return item;

        item = itemMapping(item, triplet.Item3);
        yield return item;
    }

    /// <summary>
    /// Reduces the triplet's items into a single value by applying the binary mapping right-associatively, without an initial value.
    /// </summary>
    /// <param name="triplet">The triplet.</param>
    /// <param name="itemMapping">The binary function combining items right-to-left.</param>
    /// <returns>The reduced value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T RightReduceItems<T>(this ITriplet<T> triplet, Func<T, T, T> itemMapping)
    {
        return itemMapping(triplet.Item1, itemMapping(triplet.Item2, triplet.Item3));
    }

    /// <summary>
    /// Folds the triplet's items right-to-left into a single value, starting from the given initial value.
    /// </summary>
    /// <param name="triplet">The triplet.</param>
    /// <param name="initialValue">The initial accumulator value.</param>
    /// <param name="itemMapping">The function combining each item with the accumulator, in right-to-left order.</param>
    /// <returns>The final accumulated value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T2 RightFoldItems<T, T2>(this ITriplet<T> triplet, T2 initialValue, Func<T, T2, T2> itemMapping)
    {
        return 
            itemMapping(
                triplet.Item1, 
                itemMapping(
                    triplet.Item2, 
                    itemMapping(
                        triplet.Item3, 
                        initialValue
                    )
                )
            );
    }
        
    /// <summary>
    /// Like RightFoldItems, but yields every intermediate accumulator value, starting with the initial value;
    /// the items are consumed in reverse order.
    /// </summary>
    /// <param name="triplet">The triplet.</param>
    /// <param name="initialValue">The initial accumulator value.</param>
    /// <param name="itemMapping">The function combining each item with the accumulator, in reverse item order.</param>
    /// <returns>The sequence of intermediate accumulator values, initial value first.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<T2> RightScanItems<T, T2>(this ITriplet<T> triplet, T2 initialValue, Func<T, T2, T2> itemMapping)
    {
        var item = initialValue;
        yield return item;

        item = itemMapping(triplet.Item3, item);
        yield return item;

        item = itemMapping(triplet.Item2, item);
        yield return item;

        item = itemMapping(triplet.Item1, item);
        yield return item;
    }

    /// <summary>
    /// Applies the mapping to all three items of the triplet at once and returns its result.
    /// </summary>
    /// <param name="triplet">The triplet.</param>
    /// <param name="itemMapping">The mapping applied to the triplet's three items.</param>
    /// <returns>The result of the mapping.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T2 ReduceItems<T, T2>(this ITriplet<T> triplet, Func<T, T, T, T2> itemMapping)
    {
        return itemMapping(triplet.Item1, triplet.Item2, triplet.Item3);
    }

    /// <summary>
    /// Returns a new triplet containing (this.Item2, nextItem)
    /// </summary>
    /// <param name="triplet"></param>
    /// <param name="nextItem"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Triplet<T> NextTriplet<T>(this ITriplet<T> triplet, T nextItem)
    {
        return new Triplet<T>(triplet.Item2, triplet.Item3, nextItem);
    }

    /// <summary>
    /// Returns a new triplet containing (previousItem, this.Item1)
    /// </summary>
    /// <param name="triplet"></param>
    /// <param name="previousItem"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Triplet<T> PreviousTriplet<T>(this ITriplet<T> triplet, T previousItem)
    {
        return new Triplet<T>(previousItem, triplet.Item1, triplet.Item2);
    }

    /// <summary>
    /// Returns a new triplet with the items rotated forward: (Item3, Item1, Item2).
    /// </summary>
    /// <param name="triplet">The triplet.</param>
    /// <returns>The rotated triplet.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Triplet<T> RotateForward<T>(this ITriplet<T> triplet)
    {
        return new Triplet<T>(triplet.Item3, triplet.Item1, triplet.Item2);
    }

    /// <summary>
    /// Returns a new triplet with the items rotated backward: (Item2, Item3, Item1).
    /// </summary>
    /// <param name="triplet">The triplet.</param>
    /// <returns>The rotated triplet.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Triplet<T> RotateBackward<T>(this ITriplet<T> triplet)
    {
        return new Triplet<T>(triplet.Item2, triplet.Item3, triplet.Item1);
    }

        
    /// <summary>
    /// Gets the item of the quad at the given zero-based index.
    /// Throws IndexOutOfRangeException if the index is not 0, 1, 2, or 3.
    /// </summary>
    /// <param name="quad">The quad.</param>
    /// <param name="index">The zero-based item index.</param>
    /// <returns>The item at the given index.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T GetItem<T>(this IQuad<T> quad, int index)
    {
        return index switch
        {
            0 => quad.Item1,
            1 => quad.Item2,
            2 => quad.Item3,
            3 => quad.Item4,
            _ => throw new IndexOutOfRangeException()
        };
    }

    /// <summary>
    /// Yields the four items of the quad in order.
    /// </summary>
    /// <param name="quad">The quad.</param>
    /// <returns>The quad's items in order.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<T> GetItems<T>(this IQuad<T> quad)
    {
        yield return quad.Item1;
        yield return quad.Item2;
        yield return quad.Item3;
        yield return quad.Item4;
    }
        
    /// <summary>
    /// Returns the four items of the quad as a new array.
    /// </summary>
    /// <param name="quad">The quad.</param>
    /// <returns>A new array containing the quad's items in order.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T[] GetItemArray<T>(this IQuad<T> quad)
    {
        return
        [
            quad.Item1, 
            quad.Item2,
            quad.Item3,
            quad.Item4
        ];
    }

    /// <summary>
    /// Applies the mapping to each item of the quad, returning a new quad of mapped items.
    /// </summary>
    /// <param name="quad">The quad.</param>
    /// <param name="itemMapping">The mapping applied to each item.</param>
    /// <returns>A new quad of mapped items.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Quad<T2> MapItems<T, T2>(this IQuad<T> quad, Func<T, T2> itemMapping)
    {
        return new Quad<T2>(
            itemMapping(quad.Item1), 
            itemMapping(quad.Item2), 
            itemMapping(quad.Item3),
            itemMapping(quad.Item4)
        );
    }

    /// <summary>
    /// Applies the mapping to each item of the quad, returning a new quad of mapped items.
    /// The mapping receives the zero-based item index as its first argument.
    /// </summary>
    /// <param name="quad">The quad.</param>
    /// <param name="itemMapping">The mapping applied to each item; its first argument is the zero-based item index.</param>
    /// <returns>A new quad of mapped items.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Quad<T2> MapItems<T, T2>(this IQuad<T> quad, Func<int, T, T2> itemMapping)
    {
        return new Quad<T2>(
            itemMapping(0, quad.Item1),
            itemMapping(1, quad.Item2),
            itemMapping(2, quad.Item3),
            itemMapping(3, quad.Item4)
        );
    }

    /// <summary>
    /// Reduces the quad's items into a single value by applying the binary mapping left-associatively, without an initial value.
    /// </summary>
    /// <param name="quad">The quad.</param>
    /// <param name="itemMapping">The binary function combining items left-to-right.</param>
    /// <returns>The reduced value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T LeftReduceItems<T>(this IQuad<T> quad, Func<T, T, T> itemMapping)
    {
        return itemMapping(itemMapping(itemMapping(quad.Item1, quad.Item2), quad.Item3), quad.Item4);
    }

    /// <summary>
    /// Folds the quad's items left-to-right into a single value, starting from the given initial value.
    /// </summary>
    /// <param name="quad">The quad.</param>
    /// <param name="initialValue">The initial accumulator value.</param>
    /// <param name="itemMapping">The function combining the accumulator with each item, in left-to-right order.</param>
    /// <returns>The final accumulated value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T2 LeftFoldItems<T, T2>(this IQuad<T> quad, T2 initialValue, Func<T2, T, T2> itemMapping)
    {
        return 
            itemMapping(
                itemMapping(
                    itemMapping(
                        itemMapping(
                            initialValue,
                            quad.Item1
                        ),
                        quad.Item2
                    ), 
                    quad.Item3
                ), 
                quad.Item4
            );
    }

    /// <summary>
    /// Like LeftFoldItems, but yields every intermediate accumulator value, starting with the initial value.
    /// </summary>
    /// <param name="quad">The quad.</param>
    /// <param name="initialValue">The initial accumulator value.</param>
    /// <param name="itemMapping">The function combining the accumulator with each item, in left-to-right order.</param>
    /// <returns>The sequence of intermediate accumulator values, initial value first.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<T2> LeftScanItems<T, T2>(this IQuad<T> quad, T2 initialValue, Func<T2, T, T2> itemMapping)
    {
        var item = initialValue;
        yield return item;

        item = itemMapping(item, quad.Item1);
        yield return item;

        item = itemMapping(item, quad.Item2);
        yield return item;

        item = itemMapping(item, quad.Item3);
        yield return item;

        item = itemMapping(item, quad.Item4);
        yield return item;
    }

    /// <summary>
    /// Reduces the quad's items into a single value by applying the binary mapping right-associatively, without an initial value.
    /// </summary>
    /// <param name="quad">The quad.</param>
    /// <param name="itemMapping">The binary function combining items right-to-left.</param>
    /// <returns>The reduced value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T RightReduceItems<T>(this IQuad<T> quad, Func<T, T, T> itemMapping)
    {
        return itemMapping(quad.Item1, itemMapping(quad.Item2, itemMapping(quad.Item3, quad.Item4)));
    }

    /// <summary>
    /// Folds the quad's items right-to-left into a single value, starting from the given initial value.
    /// </summary>
    /// <param name="quad">The quad.</param>
    /// <param name="initialValue">The initial accumulator value.</param>
    /// <param name="itemMapping">The function combining each item with the accumulator, in right-to-left order.</param>
    /// <returns>The final accumulated value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T2 RightFoldItems<T, T2>(this IQuad<T> quad, T2 initialValue, Func<T, T2, T2> itemMapping)
    {
        return 
            itemMapping(
                quad.Item1, 
                itemMapping(
                    quad.Item2, 
                    itemMapping(
                        quad.Item3, 
                        itemMapping(
                            quad.Item4, 
                            initialValue
                        )
                    )
                )
            );
    }
        
    /// <summary>
    /// Like RightFoldItems, but yields every intermediate accumulator value, starting with the initial value;
    /// the items are consumed in reverse order.
    /// </summary>
    /// <param name="quad">The quad.</param>
    /// <param name="initialValue">The initial accumulator value.</param>
    /// <param name="itemMapping">The function combining each item with the accumulator, in reverse item order.</param>
    /// <returns>The sequence of intermediate accumulator values, initial value first.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<T2> RightScanItems<T, T2>(this IQuad<T> quad, T2 initialValue, Func<T, T2, T2> itemMapping)
    {
        var item = initialValue;
        yield return item;

        item = itemMapping(quad.Item4, item);
        yield return item;

        item = itemMapping(quad.Item3, item);
        yield return item;

        item = itemMapping(quad.Item2, item);
        yield return item;

        item = itemMapping(quad.Item1, item);
        yield return item;
    }

    /// <summary>
    /// Applies the mapping to all four items of the quad at once and returns its result.
    /// </summary>
    /// <param name="quad">The quad.</param>
    /// <param name="itemMapping">The mapping applied to the quad's four items.</param>
    /// <returns>The result of the mapping.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T2 ReduceItems<T, T2>(this IQuad<T> quad, Func<T, T, T, T, T2> itemMapping)
    {
        return itemMapping(quad.Item1, quad.Item2, quad.Item3, quad.Item4);
    }

    /// <summary>
    /// Returns a new quad containing (this.Item2, nextItem)
    /// </summary>
    /// <param name="quad"></param>
    /// <param name="nextItem"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Quad<T> NextQuad<T>(this IQuad<T> quad, T nextItem)
    {
        return new Quad<T>(quad.Item2, quad.Item3, quad.Item4, nextItem);
    }

    /// <summary>
    /// Returns a new quad containing (previousItem, this.Item1)
    /// </summary>
    /// <param name="quad"></param>
    /// <param name="previousItem"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Quad<T> PreviousQuad<T>(this IQuad<T> quad, T previousItem)
    {
        return new Quad<T>(previousItem, quad.Item1, quad.Item2, quad.Item3);
    }

    /// <summary>
    /// Returns a new quad with the items rotated forward: (Item4, Item1, Item2, Item3).
    /// </summary>
    /// <param name="quad">The quad.</param>
    /// <returns>The rotated quad.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Quad<T> RotateForward<T>(this IQuad<T> quad)
    {
        return new Quad<T>(quad.Item4, quad.Item1, quad.Item2, quad.Item3);
    }

    /// <summary>
    /// Returns a new quad with the items rotated backward: (Item2, Item3, Item4, Item1).
    /// </summary>
    /// <param name="quad">The quad.</param>
    /// <returns>The rotated quad.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Quad<T> RotateBackward<T>(this IQuad<T> quad)
    {
        return new Quad<T>(quad.Item2, quad.Item3, quad.Item4, quad.Item1);
    }

        
    /// <summary>
    /// Gets the item of the quint at the given zero-based index.
    /// Throws IndexOutOfRangeException if the index is not between 0 and 4.
    /// </summary>
    /// <param name="quint">The quint.</param>
    /// <param name="index">The zero-based item index.</param>
    /// <returns>The item at the given index.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T GetItem<T>(this IQuint<T> quint, int index)
    {
        return index switch
        {
            0 => quint.Item1,
            1 => quint.Item2,
            2 => quint.Item3,
            3 => quint.Item4,
            4 => quint.Item5,
            _ => throw new IndexOutOfRangeException()
        };
    }

    /// <summary>
    /// Yields the five items of the quint in order.
    /// </summary>
    /// <param name="quint">The quint.</param>
    /// <returns>The quint's items in order.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<T> GetItems<T>(this IQuint<T> quint)
    {
        yield return quint.Item1;
        yield return quint.Item2;
        yield return quint.Item3;
        yield return quint.Item4;
        yield return quint.Item5;
    }
        
    /// <summary>
    /// Returns the five items of the quint as a new array.
    /// </summary>
    /// <param name="quint">The quint.</param>
    /// <returns>A new array containing the quint's items in order.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T[] GetItemArray<T>(this IQuint<T> quint)
    {
        return
        [
            quint.Item1, 
            quint.Item2,
            quint.Item3,
            quint.Item4,
            quint.Item5
        ];
    }

        
    /// <summary>
    /// Gets the item of the hexad at the given zero-based index.
    /// Throws IndexOutOfRangeException if the index is not between 0 and 5.
    /// </summary>
    /// <param name="hexad">The hexad.</param>
    /// <param name="index">The zero-based item index.</param>
    /// <returns>The item at the given index.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T GetItem<T>(this IHexad<T> hexad, int index)
    {
        return index switch
        {
            0 => hexad.Item1,
            1 => hexad.Item2,
            2 => hexad.Item3,
            3 => hexad.Item4,
            4 => hexad.Item5,
            5 => hexad.Item6,
            _ => throw new IndexOutOfRangeException()
        };
    }

    /// <summary>
    /// Yields the six items of the hexad in order.
    /// </summary>
    /// <param name="hexad">The hexad.</param>
    /// <returns>The hexad's items in order.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<T> GetItems<T>(this IHexad<T> hexad)
    {
        yield return hexad.Item1;
        yield return hexad.Item2;
        yield return hexad.Item3;
        yield return hexad.Item4;
        yield return hexad.Item5;
        yield return hexad.Item6;
    }
        
    /// <summary>
    /// Returns the six items of the hexad as a new array.
    /// </summary>
    /// <param name="hexad">The hexad.</param>
    /// <returns>A new array containing the hexad's items in order.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T[] GetItemArray<T>(this IHexad<T> hexad)
    {
        return
        [
            hexad.Item1, 
            hexad.Item2,
            hexad.Item3,
            hexad.Item4,
            hexad.Item5,
            hexad.Item6
        ];
    }


    /// <summary>
    /// Converts the pair to a Pair record, returning the same instance if it already is one.
    /// </summary>
    /// <param name="pair">The pair.</param>
    /// <returns>The equivalent Pair record.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Pair<T> ToPair<T>(this IPair<T> pair)
    {
        return pair is Pair<T> p
            ? p
            : new Pair<T>(pair.Item1, pair.Item2);
    }

    /// <summary>
    /// Converts the pair to an equivalent System.Tuple of two items.
    /// </summary>
    /// <param name="pair">The pair.</param>
    /// <returns>The equivalent System.Tuple.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Tuple<T, T> ToTuple<T>(this IPair<T> pair)
    {
        return new Tuple<T, T>(pair.Item1, pair.Item2);
    }

    /// <summary>
    /// Converts the triplet to an equivalent System.Tuple of three items.
    /// </summary>
    /// <param name="triplet">The triplet.</param>
    /// <returns>The equivalent System.Tuple.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Tuple<T, T, T> ToTuple<T>(this ITriplet<T> triplet)
    {
        return new Tuple<T, T, T>(triplet.Item1, triplet.Item2, triplet.Item3);
    }

    /// <summary>
    /// Converts the quad to an equivalent System.Tuple of four items.
    /// </summary>
    /// <param name="quad">The quad.</param>
    /// <returns>The equivalent System.Tuple.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Tuple<T, T, T, T> ToTuple<T>(this IQuad<T> quad)
    {
        return new Tuple<T, T, T, T>(quad.Item1, quad.Item2, quad.Item3, quad.Item4);
    }

    /// <summary>
    /// Converts a System.Tuple of two items to an equivalent Pair record.
    /// </summary>
    /// <param name="tuple">The System.Tuple.</param>
    /// <returns>The equivalent Pair record.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IPair<T> ToPair<T>(this Tuple<T, T> tuple)
    {
        return new Pair<T>(tuple.Item1, tuple.Item2);
    }

    /// <summary>
    /// Converts the triplet to a Triplet record, returning the same instance if it already is one.
    /// </summary>
    /// <param name="triplet">The triplet.</param>
    /// <returns>The equivalent Triplet record.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Triplet<T> ToTriplet<T>(this ITriplet<T> triplet)
    {
        return triplet is Triplet<T> t
            ? t
            : new Triplet<T>(triplet.Item1, triplet.Item2, triplet.Item3);
    }

    /// <summary>
    /// Converts a System.Tuple of three items to an equivalent Triplet record.
    /// </summary>
    /// <param name="tuple">The System.Tuple.</param>
    /// <returns>The equivalent Triplet record.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ITriplet<T> ToTriplet<T>(this Tuple<T, T, T> tuple)
    {
        return new Triplet<T>(tuple.Item1, tuple.Item2, tuple.Item3);
    }

    /// <summary>
    /// Converts the quad to a Quad record, returning the same instance if it already is one.
    /// </summary>
    /// <param name="quad">The quad.</param>
    /// <returns>The equivalent Quad record.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Quad<T> ToQuad<T>(this IQuad<T> quad)
    {
        return quad is Quad<T> q
            ? q
            : new Quad<T>(quad.Item1, quad.Item2, quad.Item3, quad.Item4);
    }

    /// <summary>
    /// Converts a System.Tuple of four items to an equivalent Quad record.
    /// </summary>
    /// <param name="tuple">The System.Tuple.</param>
    /// <returns>The equivalent Quad record.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IQuad<T> ToQuad<T>(this Tuple<T, T, T, T> tuple)
    {
        return new Quad<T>(tuple.Item1, tuple.Item2, tuple.Item3, tuple.Item4);
    }

    /// <summary>
    /// Convert a sequence of items into pairs.
    /// For example, having the sequence 0, 1, 2, 3 this returns pairs
    /// (0, 1), (1, 2), (2, 3)
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="itemsList"></param>
    /// <returns></returns>
    public static IEnumerable<Pair<T>> GetPairsChain<T>(this IEnumerable<T> itemsList)
    {
        var firstItemSkipped = false;
        T firstItem = default!;

        foreach (var nextItem in itemsList)
        {
            if (!firstItemSkipped)
            {
                firstItem = nextItem;
                firstItemSkipped = true;
                continue;
            }

            yield return new Pair<T>(firstItem, nextItem);

            firstItem = nextItem;
        }
    }

    /// <summary>
    /// Convert an even sequence of items into pairs.
    /// For example, having the sequence 0, 1, 2, 3 this returns pairs
    /// (0, 1), (2, 3)
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="itemsList"></param>
    /// <returns></returns>
    public static IEnumerable<Pair<T>> GetPairsSequence<T>(this IEnumerable<T> itemsList)
    {
        var firstItemSkipped = false;
        T firstItem = default!;

        foreach (var nextItem in itemsList)
        {
            if (!firstItemSkipped)
            {
                firstItem = nextItem;
                firstItemSkipped = true;
                continue;
            }

            yield return new Pair<T>(firstItem, nextItem);

            firstItemSkipped = false;
            firstItem = default!;
        }

        //For an odd number of items the last pending item is paired with the default value
        if (firstItemSkipped)
            yield return new Pair<T>(firstItem, default!);
    }


    /// <summary>
    /// Converts the 2D pair to a Pair2D record, returning the same instance if it already is one.
    /// </summary>
    /// <param name="pair2D">The 2D pair.</param>
    /// <returns>The equivalent Pair2D record.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Pair2D<T> ToPair2D<T>(this IPair2D<T> pair2D)
    {
        return pair2D as Pair2D<T> 
               ?? new Pair2D<T>(
                   pair2D.Item11, 
                   pair2D.Item12, 
                   pair2D.Item21, 
                   pair2D.Item22
                );
    }

    /// <summary>
    /// Returns the first row of the 2D pair as a Pair: (Item11, Item12).
    /// </summary>
    /// <param name="pair2D">The 2D pair.</param>
    /// <returns>The first row as a pair.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Pair<T> GetPair1_<T>(this IPair2D<T> pair2D)
    {
        return new Pair<T>(pair2D.Item11, pair2D.Item12);
    }

    /// <summary>
    /// Returns the second row of the 2D pair as a Pair: (Item21, Item22).
    /// </summary>
    /// <param name="pair2D">The 2D pair.</param>
    /// <returns>The second row as a pair.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Pair<T> GetPair2_<T>(this IPair2D<T> pair2D)
    {
        return new Pair<T>(pair2D.Item21, pair2D.Item22);
    }

    /// <summary>
    /// Returns the first column of the 2D pair as a Pair: (Item11, Item21).
    /// </summary>
    /// <param name="pair2D">The 2D pair.</param>
    /// <returns>The first column as a pair.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Pair<T> GetPair_1<T>(this IPair2D<T> pair2D)
    {
        return new Pair<T>(pair2D.Item11, pair2D.Item21);
    }

    /// <summary>
    /// Returns the second column of the 2D pair as a Pair: (Item12, Item22).
    /// </summary>
    /// <param name="pair2D">The 2D pair.</param>
    /// <returns>The second column as a pair.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Pair<T> GetPair_2<T>(this IPair2D<T> pair2D)
    {
        return new Pair<T>(pair2D.Item12, pair2D.Item22);
    }
        
    /// <summary>
    /// Formats the pair's items as a string of the form "(a, b)".
    /// </summary>
    /// <param name="pair">The pair.</param>
    /// <returns>The formatted string.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string ToText<T>(this IPair<T> pair)
    {
        return $"({pair.Item1}, {pair.Item2})";
    }
        
    /// <summary>
    /// Formats the triplet's items as a string of the form "(a, b, c)".
    /// </summary>
    /// <param name="triplet">The triplet.</param>
    /// <returns>The formatted string.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string ToText<T>(this ITriplet<T> triplet)
    {
        return $"({triplet.Item1}, {triplet.Item2}, {triplet.Item3})";
    }
        
    /// <summary>
    /// Formats the quad's items as a string of the form "(a, b, c, d)".
    /// </summary>
    /// <param name="quad">The quad.</param>
    /// <returns>The formatted string.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string ToText<T>(this IQuad<T> quad)
    {
        return $"({quad.Item1}, {quad.Item2}, {quad.Item3}, {quad.Item4})";
    }

    
    /// <summary>
    /// https://bertdobbelaere.github.io/sorting_networks_extended.html
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="item1"></param>
    /// <param name="item2"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Pair<T> SortItems<T>(T item1, T item2)
        where T : IComparable
    {
        return item1.CompareTo(item2) <= 0
            ? new Pair<T>(item1, item2)
            : new Pair<T>(item2, item1);
    }
    
    /// <summary>
    /// https://bertdobbelaere.github.io/sorting_networks_extended.html
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="pair"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Pair<T> SortItems<T>(this IPair<T> pair)
        where T : IComparable
    {
        /* https://bertdobbelaere.github.io/sorting_networks_extended.html
           [(0,1)]
        */

        return SortItems(pair.Item1, pair.Item2);
    }

    /// <summary>
    /// https://bertdobbelaere.github.io/sorting_networks_extended.html
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="triplet"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Triplet<T> SortItems<T>(this ITriplet<T> triplet) 
        where T : IComparable
    {
        var i0 = triplet.Item1;
        var i1 = triplet.Item2;
        var i2 = triplet.Item3;

        /* https://bertdobbelaere.github.io/sorting_networks_extended.html
           [(0,2)]
           [(0,1)]
           [(1,2)]
        */

        (i0, i2) = SortItems(i0, i2);
        (i0, i1) = SortItems(i0, i1);
        (i1, i2) = SortItems(i1, i2);

        return new Triplet<T>(i0, i1, i2);
    }
    
    /// <summary>
    /// https://bertdobbelaere.github.io/sorting_networks_extended.html
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="quad"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Quad<T> SortItems<T>(this IQuad<T> quad) 
        where T : IComparable
    {
        var i0 = quad.Item1;
        var i1 = quad.Item2;
        var i2 = quad.Item3;
        var i3 = quad.Item4;

        /* https://bertdobbelaere.github.io/sorting_networks_extended.html
           [(0,2),(1,3)]
           [(0,1),(2,3)]
           [(1,2)]
        */

        (i0, i2) = SortItems(i0, i2);
        (i1, i3) = SortItems(i1, i3);

        (i0, i1) = SortItems(i0, i1);
        (i2, i3) = SortItems(i2, i3);

        (i1, i2) = SortItems(i1, i2);

        return new Quad<T>(i0, i1, i2, i3);
    }
    
    /// <summary>
    /// https://bertdobbelaere.github.io/sorting_networks_extended.html
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="quint"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Quint<T> SortItems<T>(this IQuint<T> quint) 
        where T : IComparable
    {
        var i0 = quint.Item1;
        var i1 = quint.Item2;
        var i2 = quint.Item3;
        var i3 = quint.Item4;
        var i4 = quint.Item5;

        /* https://bertdobbelaere.github.io/sorting_networks_extended.html
           [(0,3),(1,4)]
           [(0,2),(1,3)]
           [(0,1),(2,4)]
           [(1,2),(3,4)]
           [(2,3)]
        */

        (i0, i3) = SortItems(i0, i3);
        (i1, i4) = SortItems(i1, i4);
        
        (i0, i2) = SortItems(i0, i2);
        (i1, i3) = SortItems(i1, i3);

        (i0, i1) = SortItems(i0, i1);
        (i2, i4) = SortItems(i2, i4);

        (i1, i2) = SortItems(i1, i2);
        (i3, i4) = SortItems(i3, i4);

        (i2, i3) = SortItems(i2, i3);

        return new Quint<T>(i0, i1, i2, i3, i4);
    }
    
    /// <summary>
    /// https://bertdobbelaere.github.io/sorting_networks_extended.html
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="hexad"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Hexad<T> SortItems<T>(this IHexad<T> hexad) 
        where T : IComparable
    {
        var i0 = hexad.Item1;
        var i1 = hexad.Item2;
        var i2 = hexad.Item3;
        var i3 = hexad.Item4;
        var i4 = hexad.Item5;
        var i5 = hexad.Item6;

        /* https://bertdobbelaere.github.io/sorting_networks_extended.html
           [(0,5),(1,3),(2,4)]
           [(1,2),(3,4)]
           [(0,3),(2,5)]
           [(0,1),(2,3),(4,5)]
           [(1,2),(3,4)]
        */
        
        (i0, i5) = SortItems(i0, i5);
        (i1, i3) = SortItems(i1, i3);
        (i2, i4) = SortItems(i2, i4);
        
        (i1, i2) = SortItems(i1, i2);
        (i3, i4) = SortItems(i3, i4);

        (i0, i3) = SortItems(i0, i3);
        (i2, i5) = SortItems(i2, i5);

        (i0, i1) = SortItems(i0, i1);
        (i2, i3) = SortItems(i2, i3);
        (i4, i5) = SortItems(i4, i5);
        
        (i1, i2) = SortItems(i1, i2);
        (i3, i4) = SortItems(i3, i4);

        return new Hexad<T>(i0, i1, i2, i3, i4, i5);
    }

    
    /// <summary>
    /// Returns a new pair with the items in reverse order.
    /// </summary>
    /// <param name="pair">The pair.</param>
    /// <returns>The reversed pair.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Pair<T> ReverseItems<T>(this IPair<T> pair)
    {
        return new Pair<T>(
            pair.Item2,
            pair.Item1
        );
    }

    /// <summary>
    /// Returns a new triplet with the items in reverse order.
    /// </summary>
    /// <param name="triplet">The triplet.</param>
    /// <returns>The reversed triplet.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Triplet<T> ReverseItems<T>(this ITriplet<T> triplet)
    {
        return new Triplet<T>(
            triplet.Item3,
            triplet.Item2,
            triplet.Item1
        );
    }
    
    /// <summary>
    /// Returns a new quad with the items in reverse order.
    /// </summary>
    /// <param name="quad">The quad.</param>
    /// <returns>The reversed quad.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Quad<T> ReverseItems<T>(this IQuad<T> quad)
    {
        return new Quad<T>(
            quad.Item4,
            quad.Item3,
            quad.Item2,
            quad.Item1
        );
    }
    
    /// <summary>
    /// Returns a new quint with the items in reverse order.
    /// </summary>
    /// <param name="quint">The quint.</param>
    /// <returns>The reversed quint.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Quint<T> ReverseItems<T>(this IQuint<T> quint)
    {
        return new Quint<T>(
            quint.Item5,
            quint.Item4,
            quint.Item3,
            quint.Item2,
            quint.Item1
        );
    }
    
    /// <summary>
    /// Returns a new hexad with the items in reverse order.
    /// </summary>
    /// <param name="hexad">The hexad.</param>
    /// <returns>The reversed hexad.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Hexad<T> ReverseItems<T>(this IHexad<T> hexad)
    {
        return new Hexad<T>(
            hexad.Item6,
            hexad.Item5,
            hexad.Item4,
            hexad.Item3,
            hexad.Item2,
            hexad.Item1
        );
    }


    /// <summary>
    /// Returns the smallest of the pair's items.
    /// </summary>
    /// <param name="pair">The pair.</param>
    /// <returns>The smallest item.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T Min<T>(this IPair<T> pair)
        where T : IComparable
    {
        if (pair.Item1.CompareTo(pair.Item2) <= 0) return pair.Item1;

        return pair.Item2;
    }

    /// <summary>
    /// Returns the largest of the pair's items.
    /// </summary>
    /// <param name="pair">The pair.</param>
    /// <returns>The largest item.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T Max<T>(this IPair<T> pair)
        where T : IComparable
    {
        var item = pair.Item1;

        if (item.CompareTo(pair.Item2) < 0) item = pair.Item2;

        return item;
    }

    /// <summary>
    /// Returns the smallest of the triplet's items.
    /// </summary>
    /// <param name="triplet">The triplet.</param>
    /// <returns>The smallest item.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T Min<T>(this ITriplet<T> triplet)
        where T : IComparable
    {
        var item = triplet.Item1;

        if (item.CompareTo(triplet.Item2) > 0) item = triplet.Item2;
        if (item.CompareTo(triplet.Item3) > 0) item = triplet.Item3;

        return item;
    }
    
    /// <summary>
    /// Returns the largest of the triplet's items.
    /// </summary>
    /// <param name="triplet">The triplet.</param>
    /// <returns>The largest item.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T Max<T>(this ITriplet<T> triplet)
        where T : IComparable
    {
        var item = triplet.Item1;

        if (item.CompareTo(triplet.Item2) < 0) item = triplet.Item2;
        if (item.CompareTo(triplet.Item3) < 0) item = triplet.Item3;

        return item;
    }
        
    /// <summary>
    /// Returns the smallest of the quad's items.
    /// </summary>
    /// <param name="quad">The quad.</param>
    /// <returns>The smallest item.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T Min<T>(this IQuad<T> quad)
        where T : IComparable
    {
        var item = quad.Item1;

        if (item.CompareTo(quad.Item2) > 0) item = quad.Item2;
        if (item.CompareTo(quad.Item3) > 0) item = quad.Item3;
        if (item.CompareTo(quad.Item4) > 0) item = quad.Item4;

        return item;
    }
        
    /// <summary>
    /// Returns the largest of the quad's items.
    /// </summary>
    /// <param name="quad">The quad.</param>
    /// <returns>The largest item.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T Max<T>(this IQuad<T> quad)
        where T : IComparable
    {
        var item = quad.Item1;

        if (item.CompareTo(quad.Item2) < 0) item = quad.Item2;
        if (item.CompareTo(quad.Item3) < 0) item = quad.Item3;
        if (item.CompareTo(quad.Item4) < 0) item = quad.Item4;

        return item;
    }
    
    /// <summary>
    /// Returns the smallest of the quint's items.
    /// </summary>
    /// <param name="quint">The quint.</param>
    /// <returns>The smallest item.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T Min<T>(this IQuint<T> quint)
        where T : IComparable
    {
        var item = quint.Item1;

        if (item.CompareTo(quint.Item2) > 0) item = quint.Item2;
        if (item.CompareTo(quint.Item3) > 0) item = quint.Item3;
        if (item.CompareTo(quint.Item4) > 0) item = quint.Item4;
        if (item.CompareTo(quint.Item5) > 0) item = quint.Item5;

        return item;
    }
    
    /// <summary>
    /// Returns the largest of the quint's items.
    /// </summary>
    /// <param name="quint">The quint.</param>
    /// <returns>The largest item.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T Max<T>(this IQuint<T> quint)
        where T : IComparable
    {
        var item = quint.Item1;

        if (item.CompareTo(quint.Item2) < 0) item = quint.Item2;
        if (item.CompareTo(quint.Item3) < 0) item = quint.Item3;
        if (item.CompareTo(quint.Item4) < 0) item = quint.Item4;
        if (item.CompareTo(quint.Item5) < 0) item = quint.Item5;

        return item;
    }
    
    /// <summary>
    /// Returns the smallest of the hexad's items.
    /// </summary>
    /// <param name="hexad">The hexad.</param>
    /// <returns>The smallest item.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T Min<T>(this IHexad<T> hexad)
        where T : IComparable
    {
        var item = hexad.Item1;

        if (item.CompareTo(hexad.Item2) > 0) item = hexad.Item2;
        if (item.CompareTo(hexad.Item3) > 0) item = hexad.Item3;
        if (item.CompareTo(hexad.Item4) > 0) item = hexad.Item4;
        if (item.CompareTo(hexad.Item5) > 0) item = hexad.Item5;
        if (item.CompareTo(hexad.Item6) > 0) item = hexad.Item6;

        return item;
    }
    
    /// <summary>
    /// Returns the largest of the hexad's items.
    /// </summary>
    /// <param name="hexad">The hexad.</param>
    /// <returns>The largest item.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T Max<T>(this IHexad<T> hexad)
        where T : IComparable
    {
        var item = hexad.Item1;

        if (item.CompareTo(hexad.Item2) < 0) item = hexad.Item2;
        if (item.CompareTo(hexad.Item3) < 0) item = hexad.Item3;
        if (item.CompareTo(hexad.Item4) < 0) item = hexad.Item4;
        if (item.CompareTo(hexad.Item5) < 0) item = hexad.Item5;
        if (item.CompareTo(hexad.Item6) < 0) item = hexad.Item6;

        return item;
    }


    /// <summary>
    /// Returns a pair of two consecutive items from the list starting at the given index.
    /// </summary>
    /// <param name="itemArray">The list of items.</param>
    /// <param name="index">The zero-based start index.</param>
    /// <returns>A pair of the consecutive items.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Pair<T> GetItemPair<T>(this IReadOnlyList<T> itemArray, int index)
    {
        return new Pair<T>(
            itemArray[index],
            itemArray[index + 1]
        );
    }
        
    /// <summary>
    /// Returns a triplet of three consecutive items from the list starting at the given index.
    /// </summary>
    /// <param name="itemArray">The list of items.</param>
    /// <param name="index">The zero-based start index.</param>
    /// <returns>A triplet of the consecutive items.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Triplet<T> GetItemTriplet<T>(this IReadOnlyList<T> itemArray, int index)
    {
        return new Triplet<T>(
            itemArray[index],
            itemArray[index + 1],
            itemArray[index + 2]
        );
    }

    /// <summary>
    /// Returns a quad of four consecutive items from the list starting at the given index.
    /// </summary>
    /// <param name="itemArray">The list of items.</param>
    /// <param name="index">The zero-based start index.</param>
    /// <returns>A quad of the consecutive items.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Quad<T> GetItemQuad<T>(this IReadOnlyList<T> itemArray, int index)
    {
        return new Quad<T>(
            itemArray[index],
            itemArray[index + 1],
            itemArray[index + 2],
            itemArray[index + 3]
        );
    }

    /// <summary>
    /// Returns a quint of five consecutive items from the list starting at the given index.
    /// </summary>
    /// <param name="itemArray">The list of items.</param>
    /// <param name="index">The zero-based start index.</param>
    /// <returns>A quint of the consecutive items.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Quint<T> GetItemQuint<T>(this IReadOnlyList<T> itemArray, int index)
    {
        return new Quint<T>(
            itemArray[index],
            itemArray[index + 1],
            itemArray[index + 2],
            itemArray[index + 3],
            itemArray[index + 4]
        );
    }

    /// <summary>
    /// Returns a hexad of six consecutive items from the list starting at the given index.
    /// </summary>
    /// <param name="itemArray">The list of items.</param>
    /// <param name="index">The zero-based start index.</param>
    /// <returns>A hexad of the consecutive items.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Hexad<T> GetItemHexad<T>(this IReadOnlyList<T> itemArray, int index)
    {
        return new Hexad<T>(
            itemArray[index],
            itemArray[index + 1],
            itemArray[index + 2],
            itemArray[index + 3],
            itemArray[index + 4],
            itemArray[index + 5]
        );
    }
}