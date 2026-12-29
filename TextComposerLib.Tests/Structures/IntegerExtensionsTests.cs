using TextComposerLib.Structures.Extensions;

namespace TextComposerLib.Tests.Structures;

/// <summary>
/// Regression tests for IntegerExtensions: power-of-two helpers, integer powers,
/// prime factoring, GCD/LCM, and factor queries.
/// </summary>
public class IntegerExtensionsTests
{
    [Fact]
    public void Power2Ceiling_Long_Regression()
    {
        Assert.Equal(1L << 35, ((1L << 34) + 1).Power2Ceiling());
        Assert.Equal(1L << 34, (1L << 34).Power2Ceiling());
        Assert.Equal(1L << 62, ((1L << 61) + 1).Power2Ceiling());
        Assert.Equal(1L, 1L.Power2Ceiling());
        //The smallest power of 2 that is >= 3 is 4
        Assert.Equal(4L, 3L.Power2Ceiling());
    }

    [Fact]
    public void Power2Ceiling_Int_Values()
    {
        Assert.Equal(1, 1.Power2Ceiling());
        Assert.Equal(2, 2.Power2Ceiling());
        Assert.Equal(8, 5.Power2Ceiling());
        Assert.Equal(8, 8.Power2Ceiling());
        Assert.Equal(16, 13.Power2Ceiling());
        Assert.Equal(1024, 1000.Power2Ceiling());
    }

    [Fact]
    public void IsPowerOf2_Int()
    {
        Assert.True(1.IsPowerOf2());
        Assert.True(2.IsPowerOf2());
        Assert.True(1024.IsPowerOf2());
        Assert.False(0.IsPowerOf2());
        Assert.False(3.IsPowerOf2());
        Assert.False((-4).IsPowerOf2());
    }

    [Fact]
    public void IsPowerOf2_Long()
    {
        Assert.True((1L << 40).IsPowerOf2());
        Assert.False(((1L << 40) + 1).IsPowerOf2());
        Assert.False(0L.IsPowerOf2());
    }

    [Fact]
    public void IntegerPower_Basics()
    {
        Assert.Equal(1024L, 2.IntegerPower(10));
        Assert.Equal(81L, 3.IntegerPower(4));
        Assert.Equal(1L, 5.IntegerPower(0));
        Assert.Equal(7L, 7.IntegerPower(1));
        Assert.Equal(-8L, (-2).IntegerPower(3));
        Assert.Equal(16L, (-2).IntegerPower(4));
        Assert.Equal(1L << 62, 2.IntegerPower(62));
    }

    [Fact]
    public void IntegerPower_OverflowThrows()
    {
        Assert.Throws<OverflowException>(() => 10.IntegerPower(19));
        Assert.Throws<OverflowException>(() => 2.IntegerPower(63));
    }

    [Fact]
    public void IntegerPower_NegativeExponentThrows()
    {
        Assert.Throws<ArgumentException>(() => 2.IntegerPower(-1));
    }

    [Fact]
    public void Power_UIntAndLongAndULong()
    {
        Assert.Equal(1024UL, 2u.Power(10));
        Assert.Equal(243UL, 3u.Power(5));
        Assert.Equal(1UL << 63, 2u.Power(63));

        Assert.Equal(1024L, 2L.Power(10));
        Assert.Equal(-8L, (-2L).Power(3));
        Assert.Throws<OverflowException>(() => 2L.Power(63));

        Assert.Equal(1024UL, 2ul.Power(10));
        Assert.Equal(1UL << 63, 2ul.Power(63));
    }

    [Fact]
    public void PrimeFactoringSerial_360()
    {
        Assert.Equal(
            new List<long> { 2, 2, 2, 3, 3, 5 },
            360L.PrimeFactoringSerial()
        );
    }

    [Fact]
    public void PrimeFactoringSerial_OtherValues()
    {
        Assert.Equal(new List<long> { 13 }, 13L.PrimeFactoringSerial());
        Assert.Equal(new List<long> { 2, 2, 5, 5 }, 100L.PrimeFactoringSerial());
        Assert.Empty(1L.PrimeFactoringSerial());
        Assert.Equal(new List<long> { 2 }, 2L.PrimeFactoringSerial());
    }

    [Fact]
    public void PrimeFactoringSerial_InvalidInputThrows()
    {
        Assert.Throws<ArgumentException>(() => 0L.PrimeFactoringSerial());
        Assert.Throws<ArgumentException>(() => (-5L).PrimeFactoringSerial());
    }

    [Fact]
    public void GetFirstFactorParallel_SmallComposites()
    {
        Assert.Equal(2, 12L.GetFirstFactorParallel());
        Assert.Equal(3, 15L.GetFirstFactorParallel());
        Assert.Equal(1, 13L.GetFirstFactorParallel());
    }

    [Fact]
    public void Gcd_And_Lcm()
    {
        Assert.Equal(6, 12.Gcd(18));
        Assert.Equal(6, 18.Gcd(12));
        Assert.Equal(5, 0.Gcd(5));
        Assert.Equal(12, 12.Gcd(0));

        Assert.Equal(12, 4.Lcm(6));
        Assert.Equal(0, 0.Lcm(5));
        Assert.Equal(0, 4.Lcm(0));
        Assert.Equal(12, (-4).Lcm(6));
    }

    [Fact]
    public void Gcd_And_Lcm_Aggregates()
    {
        Assert.Equal(12, new[] { 24, 36 }.Gcd());
        Assert.Equal(2, new[] { 2, 4, 8 }.Gcd());

        Assert.Equal(12, new[] { 4, 6 }.Lcm());
        Assert.Equal(60, new[] { 4, 6, 10 }.Lcm());
        Assert.Equal(0, Array.Empty<int>().Lcm());
    }

    [Fact]
    public void Abs_Int()
    {
        Assert.Equal(5, 5.Abs());
        Assert.Equal(5, (-5).Abs());
        Assert.Equal(0, 0.Abs());
    }
}
