using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace TextComposerLib.Structures.BitManipulation;

/// <summary>
/// A three-valued logic value that can be True (1), False (-1), or Undecided (0).
/// Arithmetic and logic operators follow Kleene three-valued logic semantics.
/// </summary>
public readonly struct TriStateValue :
    IEquatable<TriStateValue>,
    IComparable<TriStateValue>
{
    /// <summary>
    /// The true value (stored as +1)
    /// </summary>
    public static TriStateValue True { get; }
        = new TriStateValue(1);

    /// <summary>
    /// The false value (stored as -1)
    /// </summary>
    public static TriStateValue False { get; }
        = new TriStateValue(-1);

    /// <summary>
    /// The undecided value (stored as 0)
    /// </summary>
    public static TriStateValue Undecided { get; }
        = new TriStateValue(0);


    /// <summary>
    /// Create a tri-state value from a 32-bit integer: positive maps to True,
    /// negative maps to False, and zero maps to Undecided
    /// </summary>
    /// <param name="valueValue">The integer value</param>
    /// <returns>The corresponding tri-state value</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TriStateValue CreateFromInt32(int valueValue)
    {
        return valueValue switch
        {
            > 0 => True,
            < 0 => False,
            _ => Undecided
        };
    }

    //[MethodImpl(MethodImplOptions.AggressiveInlining)]
    //public static implicit operator TriStateValue(int valueValue)
    //{
    //    return valueValue switch
    //    {
    //        > 0 => Positive,
    //        < 0 => Negative,
    //        _ => Zero
    //    };
    //}

    //[MethodImpl(MethodImplOptions.AggressiveInlining)]
    //public static implicit operator int(TriStateValue value)
    //{
    //    return value.Value;
    //}

    
    /// <summary>
    /// Equality comparison based on the stored integer values
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(TriStateValue operand1, TriStateValue operand2)
    {
        return operand1.Value == operand2.Value;
    }

    /// <summary>
    /// Inequality comparison based on the stored integer values
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(TriStateValue operand1, TriStateValue operand2)
    {
        return operand1.Value != operand2.Value;
    }

    /// <summary>
    /// Greater-than comparison based on the stored integer values
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(TriStateValue operand1, TriStateValue operand2)
    {
        return operand1.Value > operand2.Value;
    }

    /// <summary>
    /// Less-than comparison based on the stored integer values
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(TriStateValue operand1, TriStateValue operand2)
    {
        return operand1.Value < operand2.Value;
    }

    /// <summary>
    /// Greater-than-or-equal comparison based on the stored integer values
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(TriStateValue operand1, TriStateValue operand2)
    {
        return operand1.Value >= operand2.Value;
    }

    /// <summary>
    /// Less-than-or-equal comparison based on the stored integer values
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(TriStateValue operand1, TriStateValue operand2)
    {
        return operand1.Value <= operand2.Value;
    }


    /// <summary>
    /// Unary plus; returns the value unchanged
    /// </summary>
    /// <param name="value">The operand</param>
    /// <returns>The operand itself</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TriStateValue operator +(TriStateValue value)
    {
        return value;
    }

    /// <summary>
    /// Unary minus (logical negation): True becomes False, False becomes True,
    /// and Undecided stays Undecided
    /// </summary>
    /// <param name="value">The operand</param>
    /// <returns>The negated tri-state value</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TriStateValue operator -(TriStateValue value)
    {
        return value.Value switch
        {
            > 0 => False,
            < 0 => True,
            _ => Undecided
        };
    }

    /// <summary>
    /// Kleene three-valued logical OR-like addition: an undecided operand propagates,
    /// while True + False is Undecided
    /// </summary>
    /// <param name="value1">The first operand</param>
    /// <param name="value2">The second operand</param>
    /// <returns>The resulting tri-state value</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TriStateValue operator +(TriStateValue value1, TriStateValue value2)
    {
        if (value1.IsTrue)
            return value2.IsFalse ? Undecided : True;

        if (value1.IsFalse)
            return value2.IsTrue ? Undecided : False;

        return value2.IsUndecided ? Undecided : value2;
    }

    /// <summary>
    /// Kleene three-valued subtraction: an undecided operand propagates,
    /// while True - True and False - False are Undecided
    /// </summary>
    /// <param name="value1">The first operand</param>
    /// <param name="value2">The second operand</param>
    /// <returns>The resulting tri-state value</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TriStateValue operator -(TriStateValue value1, TriStateValue value2)
    {
        if (value1.IsTrue)
            return value2.IsTrue ? Undecided : True;

        if (value1.IsFalse)
            return value2.IsFalse ? Undecided : False;

        return value2.IsUndecided ? Undecided : -value2;
    }

    /// <summary>
    /// Multiply a tri-state value (interpreted as +1, 0, or -1) by a 16-bit integer;
    /// an undecided value or a zero number yields 0
    /// </summary>
    /// <param name="value">The tri-state operand</param>
    /// <param name="number">The numeric operand</param>
    /// <returns>The signed product</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static short operator *(TriStateValue value, short number)
    {
        if (value.IsUndecided || number == 0)
            return 0;

        return (short)(value.IsTrue ? number : -number);
    }

    /// <summary>
    /// Multiply a 16-bit integer by a tri-state value (interpreted as +1, 0, or -1);
    /// an undecided value or a zero number yields 0
    /// </summary>
    /// <param name="number">The numeric operand</param>
    /// <param name="value">The tri-state operand</param>
    /// <returns>The signed product</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static short operator *(short number, TriStateValue value)
    {
        if (value.IsUndecided || number == 0)
            return 0;

        return (short)(value.IsTrue ? number : -number);
    }

    /// <summary>
    /// Multiply a tri-state value (interpreted as +1, 0, or -1) by a 32-bit integer;
    /// an undecided value or a zero number yields 0
    /// </summary>
    /// <param name="value">The tri-state operand</param>
    /// <param name="number">The numeric operand</param>
    /// <returns>The signed product</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int operator *(TriStateValue value, int number)
    {
        if (value.IsUndecided || number == 0)
            return 0;

        return value.IsTrue ? number : -number;
    }

    /// <summary>
    /// Multiply a 32-bit integer by a tri-state value (interpreted as +1, 0, or -1);
    /// an undecided value or a zero number yields 0
    /// </summary>
    /// <param name="number">The numeric operand</param>
    /// <param name="value">The tri-state operand</param>
    /// <returns>The signed product</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int operator *(int number, TriStateValue value)
    {
        if (value.IsUndecided || number == 0)
            return 0;

        return value.IsTrue ? number : -number;
    }

    /// <summary>
    /// Multiply a tri-state value (interpreted as +1, 0, or -1) by a 64-bit integer;
    /// an undecided value or a zero number yields 0
    /// </summary>
    /// <param name="value">The tri-state operand</param>
    /// <param name="number">The numeric operand</param>
    /// <returns>The signed product</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long operator *(TriStateValue value, long number)
    {
        if (value.IsUndecided || number == 0)
            return 0;

        return value.IsTrue ? number : -number;
    }

    /// <summary>
    /// Multiply a 64-bit integer by a tri-state value (interpreted as +1, 0, or -1);
    /// an undecided value or a zero number yields 0
    /// </summary>
    /// <param name="number">The numeric operand</param>
    /// <param name="value">The tri-state operand</param>
    /// <returns>The signed product</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long operator *(long number, TriStateValue value)
    {
        if (value.IsUndecided || number == 0)
            return 0;

        return value.IsTrue ? number : -number;
    }

    /// <summary>
    /// Multiply a tri-state value (interpreted as +1, 0, or -1) by a single-precision number;
    /// an undecided value or a zero number yields 0
    /// </summary>
    /// <param name="value">The tri-state operand</param>
    /// <param name="number">The numeric operand</param>
    /// <returns>The signed product</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float operator *(TriStateValue value, float number)
    {
        if (value.IsUndecided || number == 0)
            return 0;

        return value.IsTrue ? number : -number;
    }

    /// <summary>
    /// Multiply a single-precision number by a tri-state value (interpreted as +1, 0, or -1);
    /// an undecided value or a zero number yields 0
    /// </summary>
    /// <param name="number">The numeric operand</param>
    /// <param name="value">The tri-state operand</param>
    /// <returns>The signed product</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float operator *(float number, TriStateValue value)
    {
        if (value.IsUndecided || number == 0)
            return 0;

        return value.IsTrue ? number : -number;
    }

    /// <summary>
    /// Multiply a tri-state value (interpreted as +1, 0, or -1) by a double-precision number;
    /// an undecided value or a zero number yields 0
    /// </summary>
    /// <param name="value">The tri-state operand</param>
    /// <param name="number">The numeric operand</param>
    /// <returns>The signed product</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double operator *(TriStateValue value, double number)
    {
        if (value.IsUndecided || number == 0)
            return 0;

        return value.IsTrue ? number : -number;
    }

    /// <summary>
    /// Multiply a double-precision number by a tri-state value (interpreted as +1, 0, or -1);
    /// an undecided value or a zero number yields 0
    /// </summary>
    /// <param name="number">The numeric operand</param>
    /// <param name="value">The tri-state operand</param>
    /// <returns>The signed product</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double operator *(double number, TriStateValue value)
    {
        if (value.IsUndecided || number == 0)
            return 0;

        return value.IsTrue ? number : -number;
    }

    /// <summary>
    /// Multiply a tri-state value (interpreted as +1, 0, or -1) by a complex number;
    /// an undecided value or a zero number yields Complex.Zero
    /// </summary>
    /// <param name="value">The tri-state operand</param>
    /// <param name="number">The numeric operand</param>
    /// <returns>The signed product</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Complex operator *(TriStateValue value, Complex number)
    {
        if (value.IsUndecided || number is { Real: 0, Imaginary: 0 })
            return Complex.Zero;

        return value.IsTrue ? number : -number;
    }

    /// <summary>
    /// Multiply a complex number by a tri-state value (interpreted as +1, 0, or -1);
    /// an undecided value or a zero number yields Complex.Zero
    /// </summary>
    /// <param name="number">The numeric operand</param>
    /// <param name="value">The tri-state operand</param>
    /// <returns>The signed product</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Complex operator *(Complex number, TriStateValue value)
    {
        if (value.IsUndecided || number is { Real: 0, Imaginary: 0 })
            return Complex.Zero;

        return value.IsTrue ? number : -number;
    }

    /// <summary>
    /// Multiply two tri-state values: an undecided operand yields Undecided,
    /// while equal decided operands yield True and opposite operands yield False
    /// </summary>
    /// <param name="value1">The first operand</param>
    /// <param name="value2">The second operand</param>
    /// <returns>The resulting tri-state value</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TriStateValue operator *(TriStateValue value1, TriStateValue value2)
    {
        if (value1.IsUndecided || value2.IsUndecided)
            return Undecided;

        return value1.Value == value2.Value
            ? True
            : False;
    }

    /// <summary>
    /// Logical NOT: True becomes False, False becomes True, and Undecided stays Undecided
    /// </summary>
    /// <param name="value">The operand</param>
    /// <returns>The negated tri-state value</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TriStateValue operator !(TriStateValue value)
    {
        return value.Value switch
        {
            > 0 => False,
            < 0 => True,
            _ => Undecided
        };
    }

    /// <summary>
    /// Bitwise complement; equivalent to logical NOT for this type
    /// </summary>
    /// <param name="value">The operand</param>
    /// <returns>The negated tri-state value</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TriStateValue operator ~(TriStateValue value)
    {
        return value.Value switch
        {
            > 0 => False,
            < 0 => True,
            _ => Undecided
        };
    }

    /// <summary>
    /// Kleene three-valued logical AND: False dominates, True AND True is True,
    /// any combination with Undecided (and no False) is Undecided
    /// </summary>
    /// <param name="value1">The first operand</param>
    /// <param name="value2">The second operand</param>
    /// <returns>The resulting tri-state value</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TriStateValue operator &(TriStateValue value1, TriStateValue value2)
    {
        if (value1.IsFalse || value2.IsFalse)
            return False;

        if (value1.IsTrue && value2.IsTrue)
            return True;

        return Undecided;
    }

    /// <summary>
    /// Kleene three-valued logical OR: True dominates, False OR False is False,
    /// any combination with Undecided (and no True) is Undecided
    /// </summary>
    /// <param name="value1">The first operand</param>
    /// <param name="value2">The second operand</param>
    /// <returns>The resulting tri-state value</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TriStateValue operator |(TriStateValue value1, TriStateValue value2)
    {
        if (value1.IsTrue || value2.IsTrue)
            return True;

        if (value1.IsFalse && value2.IsFalse)
            return False;

        return Undecided;
    }

    /// <summary>
    /// Kleene three-valued logical XOR: an undecided operand yields Undecided,
    /// equal decided operands yield False, and opposite operands yield True
    /// </summary>
    /// <param name="value1">The first operand</param>
    /// <param name="value2">The second operand</param>
    /// <returns>The resulting tri-state value</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TriStateValue operator ^(TriStateValue value1, TriStateValue value2)
    {
        if (value1.IsUndecided || value2.IsUndecided)
            return Undecided;

        return value1.Value == value2.Value
            ? False
            : True;
    }


    /// <summary>
    /// The internal integer storage: +1 for True, -1 for False, and 0 for Undecided
    /// </summary>
    public int Value { get; }

    /// <summary>
    /// True if this value equals True
    /// </summary>
    public bool IsTrue
        => Value > 0;

    /// <summary>
    /// True if this value equals False
    /// </summary>
    public bool IsFalse
        => Value < 0;

    /// <summary>
    /// True if this value is either True or False (i.e. decided)
    /// </summary>
    public bool IsTrueOrFalse
        => Value != 0;

    /// <summary>
    /// True if this value equals Undecided
    /// </summary>
    public bool IsUndecided
        => Value == 0;

    /// <summary>
    /// True if this value is either True or Undecided
    /// </summary>
    public bool IsTrueOrUndecided
        => Value >= 0;

    /// <summary>
    /// True if this value is either False or Undecided
    /// </summary>
    public bool IsFalseOrUndecided
        => Value <= 0;


    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private TriStateValue(int value)
    {
        Debug.Assert(value is -1 or 0 or 1);

        Value = value;
    }


    /// <summary>
    /// Convert this value to its 32-bit integer representation (+1, 0, or -1)
    /// </summary>
    /// <returns>The integer representation</returns>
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
    /// Convert this value to its 64-bit integer representation (+1, 0, or -1)
    /// </summary>
    /// <returns>The integer representation</returns>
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
    /// Convert this value to its single-precision representation (+1, 0, or -1)
    /// </summary>
    /// <returns>The floating point representation</returns>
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
    /// Convert this value to its double-precision representation (+1, 0, or -1)
    /// </summary>
    /// <returns>The floating point representation</returns>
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
    /// Raise this value to an integer power. Any value raised to the power 0 is True.
    /// True raised to any power is True; False depends on the parity of the power;
    /// Undecided raised to a positive power is Undecided, while a negative power of
    /// Undecided is undefined and throws an exception
    /// </summary>
    /// <param name="powerValue">The integer exponent</param>
    /// <returns>The resulting tri-state value</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TriStateValue Power(int powerValue)
    {
        if (powerValue == 0)
            return True;

        return Value switch
        {
            > 0 => True,
            < 0 => (powerValue & 1) == 0 ? True : False,
            _ => powerValue > 0
                ? Undecided
                : throw new InvalidOperationException()
        };
    }

    /// <summary>
    /// Compare this value with another based on the stored integer values
    /// (False &lt; Undecided &lt; True)
    /// </summary>
    /// <param name="other">The other value</param>
    /// <returns>-1, 0, or 1 depending on the relative order</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(TriStateValue other)
    {
        if (Value < other.Value) return -1;
        if (Value > other.Value) return 1;

        return 0;
    }

    /// <summary>
    /// Get the string representation of the stored integer value (+1, 0, or -1)
    /// </summary>
    /// <returns>The string representation</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override string ToString()
    {
        return Value.ToString();
    }

    /// <summary>
    /// Compare this value with another for equality based on the stored integer values
    /// </summary>
    /// <param name="other">The other value</param>
    /// <returns>True if the two values are equal</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(TriStateValue other)
    {
        return Value == other.Value;
    }

    /// <summary>
    /// Compare this value with an arbitrary object for equality
    /// </summary>
    /// <param name="obj">The object to compare with</param>
    /// <returns>True if the object is an equal tri-state value</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(object? obj)
    {
        return obj is TriStateValue other && Equals(other);
    }

    /// <summary>
    /// Compute the hash code of the stored integer value
    /// </summary>
    /// <returns>The hash code</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetHashCode()
    {
        return Value;
    }
}