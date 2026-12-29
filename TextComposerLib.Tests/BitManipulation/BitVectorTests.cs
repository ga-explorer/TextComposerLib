using TextComposerLib.Structures.BitManipulation;

namespace TextComposerLib.Tests.BitManipulation;

public class BitVectorTests
{
    [Fact]
    public void Create_FromBooleans_DoesNotLeakBitsAcrossWords()
    {
        //Regression: the word accumulator was not reset after each full word,
        //so bits from the first word leaked into subsequent words
        var booleans = new bool[128];
        booleans[0] = true;
        booleans[70] = true;

        var vector = BitVector.Create(booleans);

        Assert.Equal(2, vector.WordCount);
        Assert.Equal(128, vector.Count);

        Assert.True(vector[0]);
        Assert.True(vector[70]);

        for (var i = 0; i < 128; i++)
        {
            if (i is 0 or 70) continue;

            Assert.False(vector[i], $"Position {i} should be false");
        }

        Assert.Equal(2, vector.TrueCount);
        Assert.Equal(126, vector.FalseCount);
        Assert.False(vector.IsAllTrue);
        Assert.False(vector.IsAllFalse);
    }

    [Fact]
    public void Create_FromBooleans_ExactlyOneWord()
    {
        var booleans = new bool[64];
        booleans[63] = true;

        var vector = BitVector.Create(booleans);

        Assert.Equal(1, vector.WordCount);
        Assert.True(vector[63]);
        Assert.Equal(1, vector.TrueCount);
    }

    [Fact]
    public void Create_FromBooleans_EmptySequence()
    {
        var vector = BitVector.Create(Enumerable.Empty<bool>());

        Assert.Equal(0, vector.WordCount);
        Assert.Equal(0, vector.Count);
        Assert.True(vector.IsAllFalse);
    }

    [Fact]
    public void GetTruePositions_ReturnsSetPositions()
    {
        var booleans = new bool[128];
        booleans[0] = true;
        booleans[70] = true;

        var vector = BitVector.Create(booleans);

        Assert.Equal(new[] { 0, 70 }, vector.GetTruePositions().ToArray());
    }

    [Fact]
    public void BitwiseOperators_ComputeCorrectResults()
    {
        var a = BitVector.CreateAllFalse(1);
        a[1] = true;
        a[3] = true;

        var b = BitVector.CreateAllFalse(1);
        b[3] = true;
        b[5] = true;

        var and = a & b;
        Assert.Equal(new[] { 3 }, and.GetTruePositions().ToArray());

        var or = a | b;
        Assert.True(or[1]);
        Assert.True(or[3]);
        Assert.True(or[5]);
        Assert.Equal(3, or.TrueCount);

        var xor = a ^ b;
        Assert.True(xor[1]);
        Assert.False(xor[3]);
        Assert.True(xor[5]);
        Assert.Equal(2, xor.TrueCount);

        var not = ~a;
        Assert.False(not[1]);
        Assert.True(not[0]);
        Assert.True(not[2]);
    }

    [Fact]
    public void SetAllBits_And_InPlaceNot_WorkCorrectly()
    {
        var vector = BitVector.CreateAllFalse(2);

        Assert.True(vector.SetAllBits(true).IsAllTrue);
        Assert.True(vector.InPlaceNot().IsAllFalse);
        Assert.True(vector.SetAllBits(false).IsAllFalse);
    }
}
