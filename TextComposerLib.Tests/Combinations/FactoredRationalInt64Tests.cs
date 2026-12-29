using System.Reflection;
using TextComposerLib.Structures.Combinations;

namespace TextComposerLib.Tests.Combinations;

public class FactoredRationalInt64Tests
{
    private static void InvokeSetPrimeFactorPower(FactoredRationalInt64 target, ulong prime, int power)
    {
        var method = typeof(FactoredRationalInt64).GetMethod(
            "SetPrimeFactorPower",
            BindingFlags.NonPublic | BindingFlags.Instance);

        Assert.NotNull(method);
        method!.Invoke(target, new object[] { prime, power });
    }

    [Fact]
    public void Create_StartsAtOne()
    {
        var r = FactoredRationalInt64.Create();

        Assert.Equal(0, r.Count);
        Assert.Equal(1L, r.Sign);
        Assert.Equal(1L, r.ToInt64());
        Assert.Equal(1UL, r.ToUInt64());
    }

    [Fact]
    public void TimesValue_AccumulatesPrimeFactors()
    {
        var r = FactoredRationalInt64.Create()
            .TimesValue(12)   // 2^2 * 3
            .TimesValue(10);  // * 2 * 5

        Assert.Equal(120L, r.ToInt64());
        Assert.Equal(3, r.Count);
        Assert.Equal(3, r[2]);
        Assert.Equal(1, r[3]);
        Assert.Equal(1, r[5]);
        Assert.Equal(new[] { 2UL, 3UL, 5UL }, r.Keys);
    }

    [Fact]
    public void TimesValue_NegativeValue_FlipsSign()
    {
        var r = FactoredRationalInt64.Create().TimesValue(-6);

        Assert.Equal(-1L, r.Sign);
        Assert.Equal(-6, r.ToInt32());
        Assert.Equal(-6L, r.ToInt64());
    }

    [Fact]
    public void DivideValue_ProducesNegativePowers()
    {
        var r = FactoredRationalInt64.Create()
            .TimesValue(12)
            .DivideValue(8); // 12 / 8 = 3 / 2

        Assert.Equal(1, r[3]);
        Assert.Equal(-1, r[2]);
        Assert.Equal(1.5d, r.ToFloat64(), 12);
        Assert.Throws<InvalidOperationException>(() => r.ToInt32());
    }

    [Fact]
    public void TimesCombination_ComputesBinomialCoefficient()
    {
        var r = FactoredRationalInt64.Create().TimesCombination(10, 5);

        Assert.Equal(252L, r.ToInt64());
    }

    [Fact]
    public void TimesFactorial_And_DivideFactorial()
    {
        var r = FactoredRationalInt64.Create().TimesFactorial(5);

        Assert.Equal(120L, r.ToInt64());

        r.DivideFactorial(4); // 120 / 24 = 5

        Assert.Equal(5L, r.ToInt64());
    }

    [Fact]
    public void SetPrimeFactorPower_ZeroPower_RemovesFactor()
    {
        // Regression: the power == 0 branch removed the key but then re-added
        // it with power 0.
        var r = FactoredRationalInt64.Create().TimesValue(12); // {2: 2, 3: 1}

        InvokeSetPrimeFactorPower(r, 2UL, 0);

        Assert.False(r.ContainsKey(2));
        Assert.Equal(0, r[2]);
        Assert.Single(r.Keys);
        Assert.Equal(3L, r.ToInt64());
    }

    [Fact]
    public void SetPrimeFactorPower_ZeroPowerOnAbsentFactor_DoesNotAddEntry()
    {
        var r = FactoredRationalInt64.Create();

        InvokeSetPrimeFactorPower(r, 7UL, 0);

        Assert.Equal(0, r.Count);
        Assert.False(r.ContainsKey(7));
    }

    [Fact]
    public void ToInt32_MinValueIsRepresentable()
    {
        // Regression: -(int)2147483648UL used to throw OverflowException although
        // int.MinValue is representable.
        var r = FactoredRationalInt64.Create()
            .TimesPower(2, 31)
            .SetNegativeSign(true);

        Assert.Equal(int.MinValue, r.ToInt32());
        Assert.Throws<OverflowException>(() => r.SetNegativeSign(false).ToInt32());
    }

    [Fact]
    public void ToInt64_MinValueIsRepresentable()
    {
        var r = FactoredRationalInt64.Create()
            .TimesPower(2, 63)
            .SetNegativeSign(true);

        Assert.Equal(long.MinValue, r.ToInt64());
        Assert.Throws<OverflowException>(() => r.SetNegativeSign(false).ToInt64());
    }

    [Fact]
    public void TryToInt32_SucceedsForRepresentableValues()
    {
        var ok = FactoredRationalInt64.Create().TimesValue(5).TryToInt32();

        Assert.True(ok.Item1);
        Assert.Equal(5, ok.Item2);

        var tooBig = FactoredRationalInt64.Create().TimesValue(3000000000L).TryToInt32();

        Assert.False(tooBig.Item1);
    }

    [Fact]
    public void ToUInt32_RejectsNegativeValues()
    {
        var r = FactoredRationalInt64.Create().TimesValue(5).SetNegativeSign(true);

        Assert.Throws<InvalidOperationException>(() => r.ToUInt32());
    }

    [Fact]
    public void GetCopy_IsIndependent()
    {
        var r = FactoredRationalInt64.Create().TimesValue(6);
        var copy = r.GetCopy();

        r.TimesValue(5);

        Assert.Equal(6L, copy.ToInt64());
        Assert.Equal(30L, r.ToInt64());
    }
}
