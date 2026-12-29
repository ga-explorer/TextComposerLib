using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using MathNet.Numerics;
using TextComposerLib.Structures.BitManipulation;

namespace TextComposerLib.Structures.Tuples;

/// <summary>
/// A readonly record struct representing an integer sign restricted to the values -1, 0, and +1.
/// It is comparable, implicitly convertible to int, and supports sign arithmetic
/// (negation, products of a sign with numbers and with other signs).
/// </summary>
public readonly record struct IntegerSign : 
    IComparable<IntegerSign>
{
    /// <summary>
    /// The positive sign (+1).
    /// </summary>
    public static IntegerSign Positive { get; } 
        = new IntegerSign(1);

    /// <summary>
    /// The negative sign (-1).
    /// </summary>
    public static IntegerSign Negative { get; } 
        = new IntegerSign(-1);

    /// <summary>
    /// The zero sign (0).
    /// </summary>
    public static IntegerSign Zero { get; } 
        = new IntegerSign(0);


    /// <summary>
    /// Maps any 32-bit integer to its matching sign: positive for values &gt; 0,
    /// negative for values &lt; 0, and zero for 0.
    /// </summary>
    /// <param name="signValue">The integer whose sign is required.</param>
    /// <returns>The sign of <paramref name="signValue"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IntegerSign CreateFromInt32(int signValue)
    {
        return signValue switch
        {
            > 0 => Positive,
            < 0 => Negative,
            _ => Zero
        };
    }

    //[MethodImpl(MethodImplOptions.AggressiveInlining)]
    //public static implicit operator IntegerSign(int signValue)
    //{
    //    return signValue switch
    //    {
    //        > 0 => Positive,
    //        < 0 => Negative,
    //        _ => Zero
    //    };
    //}

    /// <summary>
    /// Implicitly converts a sign to its underlying integer value (-1, 0, or 1).
    /// </summary>
    /// <param name="sign">The sign to convert.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator int(IntegerSign sign)
    {
        return sign.Value;
    }


    /// <summary>
    /// Indicates whether the first sign is greater than the second.
    /// </summary>
    /// <param name="operand1">The left operand.</param>
    /// <param name="operand2">The right operand.</param>
    /// <returns>True if <paramref name="operand1"/> has a larger value than <paramref name="operand2"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(IntegerSign operand1, IntegerSign operand2)
    {
        return operand1.Value > operand2.Value;
    }

    /// <summary>
    /// Indicates whether the first sign is less than the second.
    /// </summary>
    /// <param name="operand1">The left operand.</param>
    /// <param name="operand2">The right operand.</param>
    /// <returns>True if <paramref name="operand1"/> has a smaller value than <paramref name="operand2"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(IntegerSign operand1, IntegerSign operand2)
    {
        return operand1.Value < operand2.Value;
    }

    /// <summary>
    /// Indicates whether the first sign is greater than or equal to the second.
    /// </summary>
    /// <param name="operand1">The left operand.</param>
    /// <param name="operand2">The right operand.</param>
    /// <returns>True if <paramref name="operand1"/> has a value greater than or equal to <paramref name="operand2"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(IntegerSign operand1, IntegerSign operand2)
    {
        return operand1.Value >= operand2.Value;
    }

    /// <summary>
    /// Indicates whether the first sign is less than or equal to the second.
    /// </summary>
    /// <param name="operand1">The left operand.</param>
    /// <param name="operand2">The right operand.</param>
    /// <returns>True if <paramref name="operand1"/> has a value less than or equal to <paramref name="operand2"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(IntegerSign operand1, IntegerSign operand2)
    {
        return operand1.Value <= operand2.Value;
    }


    /// <summary>
    /// Unary plus: returns the sign unchanged.
    /// </summary>
    /// <param name="sign">The operand.</param>
    /// <returns>The same sign.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IntegerSign operator +(IntegerSign sign)
    {
        return sign;
    }
    
    /// <summary>
    /// Unary minus: negates the sign (Positive becomes Negative, Negative becomes Positive, Zero stays Zero).
    /// </summary>
    /// <param name="sign">The operand.</param>
    /// <returns>The negated sign.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IntegerSign operator -(IntegerSign sign)
    {
        return sign.Value switch
        {
            > 0 => Negative,
            < 0 => Positive,
            _ => Zero
        };
    }
    
    /// <summary>
    /// Multiplies a sign by a 16-bit integer: returns 0 if either operand is zero,
    /// otherwise the number with the sign applied.
    /// </summary>
    /// <param name="sign">The sign operand.</param>
    /// <param name="number">The numeric operand.</param>
    /// <returns>The signed number, or 0 if either operand is zero.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static short operator *(IntegerSign sign, short number)
    {
        if (sign.IsZero || number == 0) 
            return 0;

        return (short)(sign.IsPositive ? number : -number);
    }
    
    /// <summary>
    /// Multiplies a 16-bit integer by a sign: returns 0 if either operand is zero,
    /// otherwise the number with the sign applied.
    /// </summary>
    /// <param name="number">The numeric operand.</param>
    /// <param name="sign">The sign operand.</param>
    /// <returns>The signed number, or 0 if either operand is zero.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static short operator *(short number, IntegerSign sign)
    {
        if (sign.IsZero || number == 0) 
            return 0;

        return (short)(sign.IsPositive ? number : -number);
    }

    /// <summary>
    /// Multiplies a sign by a 32-bit integer: returns 0 if either operand is zero,
    /// otherwise the number with the sign applied.
    /// </summary>
    /// <param name="sign">The sign operand.</param>
    /// <param name="number">The numeric operand.</param>
    /// <returns>The signed number, or 0 if either operand is zero.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int operator *(IntegerSign sign, int number)
    {
        if (sign.IsZero || number == 0) 
            return 0;

        return sign.IsPositive ? number : -number;
    }
    
    /// <summary>
    /// Multiplies a 32-bit integer by a sign: returns 0 if either operand is zero,
    /// otherwise the number with the sign applied.
    /// </summary>
    /// <param name="number">The numeric operand.</param>
    /// <param name="sign">The sign operand.</param>
    /// <returns>The signed number, or 0 if either operand is zero.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int operator *(int number, IntegerSign sign)
    {
        if (sign.IsZero || number == 0) 
            return 0;

        return sign.IsPositive ? number : -number;
    }
    
    /// <summary>
    /// Multiplies a sign by a 64-bit integer: returns 0 if either operand is zero,
    /// otherwise the number with the sign applied.
    /// </summary>
    /// <param name="sign">The sign operand.</param>
    /// <param name="number">The numeric operand.</param>
    /// <returns>The signed number, or 0 if either operand is zero.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long operator *(IntegerSign sign, long number)
    {
        if (sign.IsZero || number == 0) 
            return 0;

        return sign.IsPositive ? number : -number;
    }
    
    /// <summary>
    /// Multiplies a 64-bit integer by a sign: returns 0 if either operand is zero,
    /// otherwise the number with the sign applied.
    /// </summary>
    /// <param name="number">The numeric operand.</param>
    /// <param name="sign">The sign operand.</param>
    /// <returns>The signed number, or 0 if either operand is zero.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long operator *(long number, IntegerSign sign)
    {
        if (sign.IsZero || number == 0) 
            return 0;

        return sign.IsPositive ? number : -number;
    }

    /// <summary>
    /// Multiplies a sign by a single-precision number: returns 0 if either operand is zero,
    /// otherwise the number with the sign applied.
    /// </summary>
    /// <param name="sign">The sign operand.</param>
    /// <param name="number">The numeric operand.</param>
    /// <returns>The signed number, or 0 if either operand is zero.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float operator *(IntegerSign sign, float number)
    {
        if (sign.IsZero || number == 0) 
            return 0;

        return sign.IsPositive ? number : -number;
    }
    
    /// <summary>
    /// Multiplies a single-precision number by a sign: returns 0 if either operand is zero,
    /// otherwise the number with the sign applied.
    /// </summary>
    /// <param name="number">The numeric operand.</param>
    /// <param name="sign">The sign operand.</param>
    /// <returns>The signed number, or 0 if either operand is zero.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float operator *(float number, IntegerSign sign)
    {
        if (sign.IsZero || number == 0) 
            return 0;

        return sign.IsPositive ? number : -number;
    }

    /// <summary>
    /// Multiplies a sign by a double-precision number: returns 0 if either operand is zero,
    /// otherwise the number with the sign applied.
    /// </summary>
    /// <param name="sign">The sign operand.</param>
    /// <param name="number">The numeric operand.</param>
    /// <returns>The signed number, or 0 if either operand is zero.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double operator *(IntegerSign sign, double number)
    {
        if (sign.IsZero || number == 0) 
            return 0;

        return sign.IsPositive ? number : -number;
    }
    
    /// <summary>
    /// Multiplies a double-precision number by a sign: returns 0 if either operand is zero,
    /// otherwise the number with the sign applied.
    /// </summary>
    /// <param name="number">The numeric operand.</param>
    /// <param name="sign">The sign operand.</param>
    /// <returns>The signed number, or 0 if either operand is zero.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double operator *(double number, IntegerSign sign)
    {
        if (sign.IsZero || number == 0) 
            return 0;

        return sign.IsPositive ? number : -number;
    }
    
    /// <summary>
    /// Multiplies a sign by a complex number: returns zero if either operand is zero,
    /// otherwise the number with the sign applied.
    /// </summary>
    /// <param name="sign">The sign operand.</param>
    /// <param name="number">The complex operand.</param>
    /// <returns>The signed complex number, or zero if either operand is zero.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Complex operator *(IntegerSign sign, Complex number)
    {
        if (sign.IsZero || number.IsZero()) 
            return Complex.Zero;

        return sign.IsPositive ? number : -number;
    }
    
    /// <summary>
    /// Multiplies a complex number by a sign: returns zero if either operand is zero,
    /// otherwise the number with the sign applied.
    /// </summary>
    /// <param name="number">The complex operand.</param>
    /// <param name="sign">The sign operand.</param>
    /// <returns>The signed complex number, or zero if either operand is zero.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Complex operator *(Complex number, IntegerSign sign)
    {
        if (sign.IsZero || number.IsZero()) 
            return Complex.Zero;

        return sign.IsPositive ? number : -number;
    }

    /// <summary>
    /// Multiplies two signs: the result is Zero if either operand is Zero,
    /// Positive if the operands are equal, and Negative otherwise.
    /// </summary>
    /// <param name="sign1">The first sign.</param>
    /// <param name="sign2">The second sign.</param>
    /// <returns>The product of the two signs.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IntegerSign operator *(IntegerSign sign1, IntegerSign sign2)
    {
        if (sign1.IsZero || sign2.IsZero) 
            return Zero;

        return sign1.Value == sign2.Value
            ? Positive 
            : Negative;
    }


    /// <summary>
    /// The underlying integer value of the sign: -1, 0, or 1.
    /// </summary>
    public int Value { get; }

    /// <summary>
    /// True when the value is +1.
    /// </summary>
    public bool IsPositive 
        => Value > 0;
    
    /// <summary>
    /// True when the value is -1.
    /// </summary>
    public bool IsNegative 
        => Value < 0;

    /// <summary>
    /// True when the value is 0.
    /// </summary>
    public bool IsZero 
        => Value == 0;
    
    /// <summary>
    /// True when the value is 0 or -1.
    /// </summary>
    public bool IsNotPositive 
        => Value <= 0;

    /// <summary>
    /// True when the value is 0 or +1.
    /// </summary>
    public bool IsNotNegative 
        => Value >= 0;
    
    /// <summary>
    /// True when the value is not 0, i.e. it is +1 or -1.
    /// </summary>
    public bool IsNotZero 
        => Value != 0;

    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IntegerSign(int value)
    {
        Debug.Assert(value is -1 or 0 or 1);

        Value = value;
    }


    /// <summary>
    /// Returns the negation of this sign (Positive becomes Negative, Negative becomes Positive, Zero stays Zero).
    /// </summary>
    /// <returns>The negated sign.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IntegerSign GetNegative()
    {
        return Value switch
        {
            > 0 => Negative,
            < 0 => Positive,
            _ => Zero
        };
    }
    
    /// <summary>
    /// Converts this sign to a 32-bit integer (-1, 0, or 1).
    /// </summary>
    /// <returns>The integer value of the sign.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int ToInt32()
    {
        return Value switch
        {
            > 0 => 1,
            < 0 => -1,
            _ => 0
        };
    }
    
    /// <summary>
    /// Converts this sign to a 64-bit integer (-1, 0, or 1).
    /// </summary>
    /// <returns>The integer value of the sign.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public long ToInt64()
    {
        return Value switch
        {
            > 0 => 1L,
            < 0 => -1L,
            _ => 0L
        };
    }
    
    /// <summary>
    /// Converts this sign to a single-precision number (-1, 0, or 1).
    /// </summary>
    /// <returns>The floating-point value of the sign.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float ToFloat32()
    {
        return Value switch
        {
            > 0 => 1f,
            < 0 => -1f,
            _ => 0f
        };
    }

    /// <summary>
    /// Converts this sign to a double-precision number (-1, 0, or 1).
    /// </summary>
    /// <returns>The floating-point value of the sign.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double ToFloat64()
    {
        return Value switch
        {
            > 0 => 1d,
            < 0 => -1d,
            _ => 0d
        };
    }

    /// <summary>
    /// Raises this sign to the given integer power: Positive always yields Positive,
    /// Negative yields Positive for even powers and Negative for odd powers, and Zero
    /// yields Zero for positive powers.
    /// </summary>
    /// <param name="powerValue">The exponent.</param>
    /// <returns>This sign raised to <paramref name="powerValue"/>.</returns>
    /// <exception cref="InvalidOperationException">Thrown when this sign is Zero and the power is zero or negative.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IntegerSign Power(int powerValue)
    {
        return Value switch
        {
            > 0 => Positive,
            < 0 => Int32BitUtils.IsEven(powerValue) ? Positive : Negative,
            _ => powerValue > 0 ? Zero : throw new InvalidOperationException()
        };
    }

    /// <summary>
    /// Compares this sign with <paramref name="other"/> by their underlying values.
    /// </summary>
    /// <param name="other">The other sign.</param>
    /// <returns>A negative value, zero, or a positive value as this sign is before, equal to, or after the other.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(IntegerSign other)
    {
        if (Value < other.Value) return -1;
        if (Value > other.Value) return 1;
        return 0;
    }
    
    /// <summary>
    /// Returns the underlying value of the sign as text.
    /// </summary>
    /// <returns>The string form of Value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override string ToString()
    {
        return Value.ToString();
    }
}