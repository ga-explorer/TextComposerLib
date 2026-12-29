using System.Collections;
using System.Runtime.CompilerServices;
using Open.Numeric.Primes;
using PeterO.Numbers;
using TextComposerLib.Structures.Extensions;

namespace TextComposerLib.Structures.Combinations;

/// <summary>
/// This class represents a rational number stored internally using
/// a product of powers of primes. This is useful for automatically
/// simplifying expressions involving products of factorials, permutations,
/// and combinations.
/// </summary>
public sealed class FactoredRationalInt64 :
    IReadOnlyDictionary<ulong, int>
{
    /// <summary>
    /// Creates a new instance representing the value +1.
    /// </summary>
    /// <returns>A new factored rational equal to 1.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static FactoredRationalInt64 Create()
    {
        return new FactoredRationalInt64();
    }


    private bool _negativeSign;
    private readonly SortedDictionary<ulong, int> _primePowerDictionary
        = new SortedDictionary<ulong, int>();


    /// <summary>-1 when the value is negative; +1 otherwise.</summary>
    public long Sign 
        => _negativeSign ? -1L : 1L;

        
    /// <summary>The number of distinct prime factors.</summary>
    public int Count 
        => _primePowerDictionary.Count;
        
    /// <summary>The prime factors, in increasing order.</summary>
    public IEnumerable<ulong> Keys 
        => _primePowerDictionary.Keys;

    /// <summary>The powers of the prime factors, matching the order of <see cref="Keys"/>.</summary>
    public IEnumerable<int> Values 
        => _primePowerDictionary.Values;

    /// <summary>
    /// Gets the power of the given prime factor.
    /// </summary>
    /// <param name="key">The prime factor.</param>
    /// <returns>The power of the prime (0 when absent).</returns>
    /// <exception cref="ArgumentException">Thrown when key is not a prime number.</exception>
    public int this[ulong key]
    {
        get
        {
            if (!Number.IsPrime(key))
                throw new ArgumentException($"{key} is not a prime number!");

            return GetPrimeFactorPower(key);
        }
    }


    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private FactoredRationalInt64()
    {
    }


    /// <summary>
    /// Returns an independent copy of this rational number.
    /// </summary>
    /// <returns>A deep copy.</returns>
    public FactoredRationalInt64 GetCopy()
    {
        var rational = new FactoredRationalInt64
        {
            _negativeSign = _negativeSign
        };

        foreach (var (a, b) in _primePowerDictionary)
            rational._primePowerDictionary.Add(a, b);

        return rational;
    }

    /// <summary>
    /// Sets or clears the negative sign.
    /// </summary>
    /// <param name="isNegative">Whether the value should be negative.</param>
    /// <returns>This instance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public FactoredRationalInt64 SetNegativeSign(bool isNegative)
    {
        _negativeSign = isNegative;

        return this;
    }

    /// <summary>
    /// Toggles the negative sign.
    /// </summary>
    /// <returns>This instance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public FactoredRationalInt64 SetNegative()
    {
        _negativeSign = !_negativeSign;

        return this;
    }

    /// <summary>
    /// Resets this rational to the given integer value.
    /// </summary>
    /// <param name="n">The new value; must be non-zero.</param>
    /// <returns>This instance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public FactoredRationalInt64 SetValue(long n)
    {
        Clear();
        return TimesValue(n);
    }

    /// <summary>
    /// Resets this rational to +1 (clears all prime factors and the negative sign).
    /// </summary>
    /// <returns>This instance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public FactoredRationalInt64 Clear()
    {
        _negativeSign = false;
        _primePowerDictionary.Clear();

        return this;
    }

    /// <summary>
    /// Removes the given prime factor.
    /// </summary>
    /// <param name="primeFactor">The prime factor to remove.</param>
    /// <returns>True when the factor was present.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Remove(ulong primeFactor)
    {
        return _primePowerDictionary.Remove(primeFactor);
    }

    /// <summary>
    /// Determines whether the given prime factor is present.
    /// </summary>
    /// <param name="key">The prime factor.</param>
    /// <returns>True when present.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool ContainsKey(ulong key)
    {
        return _primePowerDictionary.ContainsKey(key);
    }

    /// <summary>
    /// Attempts to get the power of the given prime factor.
    /// </summary>
    /// <param name="key">The prime factor.</param>
    /// <param name="value">Receives the power; 0 when absent.</param>
    /// <returns>True when the factor is present.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryGetValue(ulong key, out int value)
    {
        return _primePowerDictionary.TryGetValue(key, out value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private int GetPrimeFactorPower(ulong primeFactor)
    {
        return _primePowerDictionary.TryGetValue(primeFactor, out var power)
            ? power 
            : 0;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void SetPrimeFactorPower(ulong primeFactor, int power)
    {
        if (power == 0)
        {
            _primePowerDictionary.Remove(primeFactor);
            return;
        }

        if (_primePowerDictionary.ContainsKey(primeFactor))
            _primePowerDictionary[primeFactor] = power;
        else
            _primePowerDictionary.Add(primeFactor, power);
    }
        
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void AddPrimeFactorPower(ulong primeFactor, int power)
    {
        if (_primePowerDictionary.TryGetValue(primeFactor, out var powerOld))
        {
            power += powerOld;

            if (power == 0)
                _primePowerDictionary.Remove(primeFactor);
            else
                _primePowerDictionary[primeFactor] = power;
        }
        else if (power != 0)
            _primePowerDictionary.Add(primeFactor, power);
    }
        

    /// <summary>
    /// Multiplies this rational by the given int value.
    /// </summary>
    /// <param name="n">The multiplier; must be non-zero.</param>
    /// <returns>This instance.</returns>
    /// <exception cref="ArgumentException">Thrown when n is zero.</exception>
    public FactoredRationalInt64 TimesValue(int n)
    {
        if (n == 0)
            throw new ArgumentException(nameof(n));

        var nUnsigned = (uint) (n < 0 ? -n : n);

        if (n < 0) _negativeSign = !_negativeSign;

        if (nUnsigned == 1)
            return this;

        var primeFactors = 
            nUnsigned.GetFactors().Where(f => f > 1);

        foreach (var factor in primeFactors) 
            AddPrimeFactorPower(factor, 1);

        return this;
    }
        
    /// <summary>
    /// Multiplies this rational by the given uint value.
    /// </summary>
    /// <param name="n">The multiplier; must be non-zero.</param>
    /// <returns>This instance.</returns>
    /// <exception cref="ArgumentException">Thrown when n is zero.</exception>
    public FactoredRationalInt64 TimesValue(uint n)
    {
        if (n == 0)
            throw new ArgumentException(nameof(n));
            
        if (n == 1)
            return this;

        var primeFactors = 
            n.GetFactors().Where(f => f > 1);

        foreach (var factor in primeFactors) 
            AddPrimeFactorPower(factor, 1);

        return this;
    }

    /// <summary>
    /// Multiplies this rational by the given long value.
    /// </summary>
    /// <param name="n">The multiplier; must be non-zero.</param>
    /// <returns>This instance.</returns>
    /// <exception cref="ArgumentException">Thrown when n is zero.</exception>
    public FactoredRationalInt64 TimesValue(long n)
    {
        if (n == 0)
            throw new ArgumentException(nameof(n));

        var nUnsigned = (ulong) (n < 0 ? -n : n);

        if (n < 0) _negativeSign = !_negativeSign;
            
        if (nUnsigned == 1)
            return this;

        var primeFactors = 
            nUnsigned.GetFactors().Where(f => f > 1);

        foreach (var factor in primeFactors) 
            AddPrimeFactorPower(factor, 1);

        return this;
    }

    /// <summary>
    /// Multiplies this rational by the given ulong value.
    /// </summary>
    /// <param name="n">The multiplier; must be non-zero.</param>
    /// <returns>This instance.</returns>
    /// <exception cref="ArgumentException">Thrown when n is zero.</exception>
    public FactoredRationalInt64 TimesValue(ulong n)
    {
        if (n == 0)
            throw new ArgumentException(nameof(n));
            
        if (n == 1)
            return this;

        var primeFactors = 
            n.GetFactors().Where(f => f > 1);

        foreach (var factor in primeFactors) 
            AddPrimeFactorPower(factor, 1);

        return this;
    }
        

    /// <summary>
    /// Divides this rational by the given int value.
    /// </summary>
    /// <param name="n">The divisor; must be non-zero.</param>
    /// <returns>This instance.</returns>
    /// <exception cref="ArgumentException">Thrown when n is zero.</exception>
    public FactoredRationalInt64 DivideValue(int n)
    {
        if (n == 0)
            throw new ArgumentException(nameof(n));

        var nUnsigned = (uint) (n < 0 ? -n : n);

        if (n < 0) _negativeSign = !_negativeSign;
            
        if (nUnsigned == 1)
            return this;

        var primeFactors = 
            nUnsigned.GetFactors().Where(f => f > 1);

        foreach (var factor in primeFactors) 
            AddPrimeFactorPower(factor, -1);

        return this;
    }
        
    /// <summary>
    /// Divides this rational by the given uint value.
    /// </summary>
    /// <param name="n">The divisor; must be non-zero.</param>
    /// <returns>This instance.</returns>
    /// <exception cref="ArgumentException">Thrown when n is zero.</exception>
    public FactoredRationalInt64 DivideValue(uint n)
    {
        if (n == 0)
            throw new ArgumentException(nameof(n));
            
        if (n == 1)
            return this;

        var primeFactors = 
            n.GetFactors().Where(f => f > 1);

        foreach (var factor in primeFactors) 
            AddPrimeFactorPower(factor, -1);

        return this;
    }

    /// <summary>
    /// Divides this rational by the given long value.
    /// </summary>
    /// <param name="n">The divisor; must be non-zero.</param>
    /// <returns>This instance.</returns>
    /// <exception cref="ArgumentException">Thrown when n is zero.</exception>
    public FactoredRationalInt64 DivideValue(long n)
    {
        if (n == 0)
            throw new ArgumentException(nameof(n));

        var nUnsigned = (ulong) (n < 0 ? -n : n);

        if (n < 0) _negativeSign = !_negativeSign;
            
        if (nUnsigned == 1)
            return this;

        var primeFactors = 
            nUnsigned.GetFactors().Where(f => f > 1);

        foreach (var factor in primeFactors) 
            AddPrimeFactorPower(factor, -1);

        return this;
    }

    /// <summary>
    /// Divides this rational by the given ulong value.
    /// </summary>
    /// <param name="n">The divisor; must be non-zero.</param>
    /// <returns>This instance.</returns>
    /// <exception cref="ArgumentException">Thrown when n is zero.</exception>
    public FactoredRationalInt64 DivideValue(ulong n)
    {
        if (n == 0)
            throw new ArgumentException(nameof(n));
            
        if (n == 1)
            return this;

        var primeFactors = 
            n.GetFactors().Where(f => f > 1);

        foreach (var factor in primeFactors) 
            AddPrimeFactorPower(factor, -1);

        return this;
    }


    /// <summary>
    /// Multiplies this rational by all values of an enumerable of int.
    /// </summary>
    /// <param name="nValues">The multipliers; none may be zero.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 TimesValues(IEnumerable<int> nValues)
    {
        foreach (var n in nValues)
            TimesValue(n);

        return this;
    }
        
    /// <summary>
    /// Multiplies this rational by all values of an enumerable of uint.
    /// </summary>
    /// <param name="nValues">The multipliers; none may be zero.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 TimesValues(IEnumerable<uint> nValues)
    {
        foreach (var n in nValues)
            TimesValue(n);

        return this;
    }
        
    /// <summary>
    /// Multiplies this rational by all values of an enumerable of long.
    /// </summary>
    /// <param name="nValues">The multipliers; none may be zero.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 TimesValues(IEnumerable<long> nValues)
    {
        foreach (var n in nValues)
            TimesValue(n);

        return this;
    }
        
    /// <summary>
    /// Multiplies this rational by all values of an enumerable of ulong.
    /// </summary>
    /// <param name="nValues">The multipliers; none may be zero.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 TimesValues(IEnumerable<ulong> nValues)
    {
        foreach (var n in nValues)
            TimesValue(n);

        return this;
    }


    /// <summary>
    /// Divides this rational by all values of an enumerable of int.
    /// </summary>
    /// <param name="nValues">The divisors; none may be zero.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 DivideValues(IEnumerable<int> nValues)
    {
        foreach (var n in nValues)
            DivideValue(n);

        return this;
    }
        
    /// <summary>
    /// Divides this rational by all values of an enumerable of uint.
    /// </summary>
    /// <param name="nValues">The divisors; none may be zero.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 DivideValues(IEnumerable<uint> nValues)
    {
        foreach (var n in nValues)
            DivideValue(n);

        return this;
    }
        
    /// <summary>
    /// Divides this rational by all values of an enumerable of long.
    /// </summary>
    /// <param name="nValues">The divisors; none may be zero.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 DivideValues(IEnumerable<long> nValues)
    {
        foreach (var n in nValues)
            DivideValue(n);

        return this;
    }
        
    /// <summary>
    /// Divides this rational by all values of an enumerable of ulong.
    /// </summary>
    /// <param name="nValues">The divisors; none may be zero.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 DivideValues(IEnumerable<ulong> nValues)
    {
        foreach (var n in nValues)
            DivideValue(n);

        return this;
    }


    /// <summary>
    /// Multiplies this rational by all given int values.
    /// </summary>
    /// <param name="nValues">The multipliers; none may be zero.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 TimesValues(params int[] nValues)
    {
        foreach (var n in nValues)
            TimesValue(n);

        return this;
    }
        
    /// <summary>
    /// Multiplies this rational by all given uint values.
    /// </summary>
    /// <param name="nValues">The multipliers; none may be zero.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 TimesValues(params uint[] nValues)
    {
        foreach (var n in nValues)
            TimesValue(n);

        return this;
    }
        
    /// <summary>
    /// Multiplies this rational by all given long values.
    /// </summary>
    /// <param name="nValues">The multipliers; none may be zero.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 TimesValues(params long[] nValues)
    {
        foreach (var n in nValues)
            TimesValue(n);

        return this;
    }
        
    /// <summary>
    /// Multiplies this rational by all given ulong values.
    /// </summary>
    /// <param name="nValues">The multipliers; none may be zero.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 TimesValues(params ulong[] nValues)
    {
        foreach (var n in nValues)
            TimesValue(n);

        return this;
    }


    /// <summary>
    /// Divides this rational by all given int values.
    /// </summary>
    /// <param name="nValues">The divisors; none may be zero.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 DivideValues(params int[] nValues)
    {
        foreach (var n in nValues)
            DivideValue(n);

        return this;
    }
        
    /// <summary>
    /// Divides this rational by all given uint values.
    /// </summary>
    /// <param name="nValues">The divisors; none may be zero.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 DivideValues(params uint[] nValues)
    {
        foreach (var n in nValues)
            DivideValue(n);

        return this;
    }
        
    /// <summary>
    /// Divides this rational by all given long values.
    /// </summary>
    /// <param name="nValues">The divisors; none may be zero.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 DivideValues(params long[] nValues)
    {
        foreach (var n in nValues)
            DivideValue(n);

        return this;
    }
        
    /// <summary>
    /// Divides this rational by all given ulong values.
    /// </summary>
    /// <param name="nValues">The divisors; none may be zero.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 DivideValues(params ulong[] nValues)
    {
        foreach (var n in nValues)
            DivideValue(n);

        return this;
    }

        
    /// <summary>
    /// Multiplies this rational by n raised to the given power.
    /// </summary>
    /// <param name="n">The base; must be non-zero.</param>
    /// <param name="power">The exponent.</param>
    /// <returns>This instance.</returns>
    /// <exception cref="ArgumentException">Thrown when n is zero.</exception>
    public FactoredRationalInt64 TimesPower(int n, int power)
    {
        if (n == 0)
            throw new ArgumentException(nameof(n));

        var nUnsigned = (uint) (n < 0 ? -n : n);

        if (n < 0) _negativeSign = !_negativeSign;

        if (nUnsigned == 1)
            return this;

        var primeFactors = 
            nUnsigned.GetFactors().Where(f => f > 1);

        foreach (var factor in primeFactors) 
            AddPrimeFactorPower(factor, power);

        return this;
    }
        
    /// <summary>
    /// Multiplies this rational by n raised to the given power.
    /// </summary>
    /// <param name="n">The base; must be non-zero.</param>
    /// <param name="power">The exponent.</param>
    /// <returns>This instance.</returns>
    /// <exception cref="ArgumentException">Thrown when n is zero.</exception>
    public FactoredRationalInt64 TimesPower(uint n, int power)
    {
        if (n == 0)
            throw new ArgumentException(nameof(n));
            
        if (n == 1)
            return this;

        var primeFactors = 
            n.GetFactors().Where(f => f > 1);

        foreach (var factor in primeFactors) 
            AddPrimeFactorPower(factor, power);

        return this;
    }

    /// <summary>
    /// Multiplies this rational by n raised to the given power.
    /// </summary>
    /// <param name="n">The base; must be non-zero.</param>
    /// <param name="power">The exponent.</param>
    /// <returns>This instance.</returns>
    /// <exception cref="ArgumentException">Thrown when n is zero.</exception>
    public FactoredRationalInt64 TimesPower(long n, int power)
    {
        if (n == 0)
            throw new ArgumentException(nameof(n));

        var nUnsigned = (ulong) (n < 0 ? -n : n);

        if (n < 0) _negativeSign = !_negativeSign;
            
        if (nUnsigned == 1)
            return this;

        var primeFactors = 
            nUnsigned.GetFactors().Where(f => f > 1);

        foreach (var factor in primeFactors) 
            AddPrimeFactorPower(factor, power);

        return this;
    }

    /// <summary>
    /// Multiplies this rational by n raised to the given power.
    /// </summary>
    /// <param name="n">The base; must be non-zero.</param>
    /// <param name="power">The exponent.</param>
    /// <returns>This instance.</returns>
    /// <exception cref="ArgumentException">Thrown when n is zero.</exception>
    public FactoredRationalInt64 TimesPower(ulong n, int power)
    {
        if (n == 0)
            throw new ArgumentException(nameof(n));
            
        if (n == 1)
            return this;

        var primeFactors = 
            n.GetFactors().Where(f => f > 1);

        foreach (var factor in primeFactors) 
            AddPrimeFactorPower(factor, power);

        return this;
    }

        
    /// <summary>
    /// Divides this rational by n raised to the given power.
    /// </summary>
    /// <param name="n">The base; must be non-zero.</param>
    /// <param name="power">The exponent.</param>
    /// <returns>This instance.</returns>
    /// <exception cref="ArgumentException">Thrown when n is zero.</exception>
    public FactoredRationalInt64 DividePower(int n, int power)
    {
        if (n == 0)
            throw new ArgumentException(nameof(n));

        var nUnsigned = (uint) (n < 0 ? -n : n);

        if (n < 0) _negativeSign = !_negativeSign;

        if (nUnsigned == 1)
            return this;

        var primeFactors = 
            nUnsigned.GetFactors().Where(f => f > 1);

        foreach (var factor in primeFactors) 
            AddPrimeFactorPower(factor, -power);

        return this;
    }
        
    /// <summary>
    /// Divides this rational by n raised to the given power.
    /// </summary>
    /// <param name="n">The base; must be non-zero.</param>
    /// <param name="power">The exponent.</param>
    /// <returns>This instance.</returns>
    /// <exception cref="ArgumentException">Thrown when n is zero.</exception>
    public FactoredRationalInt64 DividePower(uint n, int power)
    {
        if (n == 0)
            throw new ArgumentException(nameof(n));
            
        if (n == 1)
            return this;

        var primeFactors = 
            n.GetFactors().Where(f => f > 1);

        foreach (var factor in primeFactors) 
            AddPrimeFactorPower(factor, -power);

        return this;
    }

    /// <summary>
    /// Divides this rational by n raised to the given power.
    /// </summary>
    /// <param name="n">The base; must be non-zero.</param>
    /// <param name="power">The exponent.</param>
    /// <returns>This instance.</returns>
    /// <exception cref="ArgumentException">Thrown when n is zero.</exception>
    public FactoredRationalInt64 DividePower(long n, int power)
    {
        if (n == 0)
            throw new ArgumentException(nameof(n));

        var nUnsigned = (ulong) (n < 0 ? -n : n);

        if (n < 0) _negativeSign = !_negativeSign;
            
        if (nUnsigned == 1)
            return this;

        var primeFactors = 
            nUnsigned.GetFactors().Where(f => f > 1);

        foreach (var factor in primeFactors) 
            AddPrimeFactorPower(factor, -power);

        return this;
    }

    /// <summary>
    /// Divides this rational by n raised to the given power.
    /// </summary>
    /// <param name="n">The base; must be non-zero.</param>
    /// <param name="power">The exponent.</param>
    /// <returns>This instance.</returns>
    /// <exception cref="ArgumentException">Thrown when n is zero.</exception>
    public FactoredRationalInt64 DividePower(ulong n, int power)
    {
        if (n == 0)
            throw new ArgumentException(nameof(n));
            
        if (n == 1)
            return this;

        var primeFactors = 
            n.GetFactors().Where(f => f > 1);

        foreach (var factor in primeFactors) 
            AddPrimeFactorPower(factor, -power);

        return this;
    }
        

    /// <summary>
    /// Multiplies this rational by n! (n factorial).
    /// </summary>
    /// <param name="n">The factorial argument; must be non-negative.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 TimesFactorial(int n)
    {
        if (n < 0)
            throw new ArgumentException(nameof(n));

        if (n == 0) return this;

        while (n > 1)
        {
            TimesValue(n);

            n--;
        }

        return this;
    }
        
    /// <summary>
    /// Multiplies this rational by n! (n factorial).
    /// </summary>
    /// <param name="n">The factorial argument; must be non-negative.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 TimesFactorial(uint n)
    {
        if (n == 0) return this;

        while (n > 1)
        {
            TimesValue(n);

            n--;
        }

        return this;
    }
        
    /// <summary>
    /// Multiplies this rational by n! (n factorial).
    /// </summary>
    /// <param name="n">The factorial argument; must be non-negative.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 TimesFactorial(long n)
    {
        if (n < 0)
            throw new ArgumentException(nameof(n));

        if (n == 0) return this;

        while (n > 1)
        {
            TimesValue(n);

            n--;
        }

        return this;
    }
        
    /// <summary>
    /// Multiplies this rational by n! (n factorial).
    /// </summary>
    /// <param name="n">The factorial argument; must be non-negative.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 TimesFactorial(ulong n)
    {
        if (n == 0) return this;

        while (n > 1)
        {
            TimesValue(n);

            n--;
        }

        return this;
    }


    /// <summary>
    /// Divides this rational by n! (n factorial).
    /// </summary>
    /// <param name="n">The factorial argument; must be non-negative.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 DivideFactorial(int n)
    {
        if (n < 0)
            throw new ArgumentException(nameof(n));

        if (n == 0) return this;

        while (n > 1)
        {
            DivideValue(n);

            n--;
        }

        return this;
    }
        
    /// <summary>
    /// Divides this rational by n! (n factorial).
    /// </summary>
    /// <param name="n">The factorial argument; must be non-negative.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 DivideFactorial(uint n)
    {
        if (n == 0) return this;

        while (n > 1)
        {
            DivideValue(n);

            n--;
        }

        return this;
    }
        
    /// <summary>
    /// Divides this rational by n! (n factorial).
    /// </summary>
    /// <param name="n">The factorial argument; must be non-negative.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 DivideFactorial(long n)
    {
        if (n < 0)
            throw new ArgumentException(nameof(n));

        if (n == 0) return this;

        while (n > 1)
        {
            DivideValue(n);

            n--;
        }

        return this;
    }
        
    /// <summary>
    /// Divides this rational by n! (n factorial).
    /// </summary>
    /// <param name="n">The factorial argument; must be non-negative.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 DivideFactorial(ulong n)
    {
        if (n == 0) return this;

        while (n > 1)
        {
            DivideValue(n);

            n--;
        }

        return this;
    }


    /// <summary>
    /// Multiplies this rational by the permutation count P(n, k) = n!/(n-k)!.
    /// </summary>
    /// <param name="n">The number of items; must be non-negative.</param>
    /// <param name="k">The selection size; must satisfy 0 &lt;= k &lt;= n.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 TimesPermutation(int n, int k)
    {
        if (n < 0)
            throw new ArgumentException(nameof(n));

        if (k < 0 || k > n)
            throw new ArgumentException(nameof(k));

        if (n == 0) return this;

        while (k > 0)
        {
            TimesValue(n);
                
            n--;
            k--;
        }

        return this;
    }
        
    /// <summary>
    /// Multiplies this rational by the permutation count P(n, k) = n!/(n-k)!.
    /// </summary>
    /// <param name="n">The number of items; must be non-negative.</param>
    /// <param name="k">The selection size; must satisfy 0 &lt;= k &lt;= n.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 TimesPermutation(uint n, uint k)
    {
        if (k > n)
            throw new ArgumentException(nameof(k));

        if (n == 0) return this;

        while (k > 0)
        {
            TimesValue(n);

            n--;
            k--;
        }

        return this;
    }
        
    /// <summary>
    /// Multiplies this rational by the permutation count P(n, k) = n!/(n-k)!.
    /// </summary>
    /// <param name="n">The number of items; must be non-negative.</param>
    /// <param name="k">The selection size; must satisfy 0 &lt;= k &lt;= n.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 TimesPermutation(long n, long k)
    {
        if (n < 0)
            throw new ArgumentException(nameof(n));

        if (k < 0 || k > n)
            throw new ArgumentException(nameof(k));

        if (n == 0) return this;

        while (k > 0)
        {
            TimesValue(n);

            n--;
            k--;
        }

        return this;
    }
        
    /// <summary>
    /// Multiplies this rational by the permutation count P(n, k) = n!/(n-k)!.
    /// </summary>
    /// <param name="n">The number of items; must be non-negative.</param>
    /// <param name="k">The selection size; must satisfy 0 &lt;= k &lt;= n.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 TimesPermutation(ulong n, ulong k)
    {
        if (k > n)
            throw new ArgumentException(nameof(k));

        if (n == 0) return this;

        while (k > 0)
        {
            TimesValue(n);

            n--;
            k--;
        }

        return this;
    }


    /// <summary>
    /// Divides this rational by the permutation count P(n, k) = n!/(n-k)!.
    /// </summary>
    /// <param name="n">The number of items; must be non-negative.</param>
    /// <param name="k">The selection size; must satisfy 0 &lt;= k &lt;= n.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 DividePermutation(int n, int k)
    {
        if (n < 0)
            throw new ArgumentException(nameof(n));

        if (k < 0 || k > n)
            throw new ArgumentException(nameof(k));

        if (n == 0) return this;

        while (k > 0)
        {
            DivideValue(n);
                
            n--;
            k--;
        }

        return this;
    }
        
    /// <summary>
    /// Divides this rational by the permutation count P(n, k) = n!/(n-k)!.
    /// </summary>
    /// <param name="n">The number of items; must be non-negative.</param>
    /// <param name="k">The selection size; must satisfy 0 &lt;= k &lt;= n.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 DividePermutation(uint n, uint k)
    {
        if (k > n)
            throw new ArgumentException(nameof(k));

        if (n == 0) return this;

        while (k > 0)
        {
            DivideValue(n);

            n--;
            k--;
        }

        return this;
    }
        
    /// <summary>
    /// Divides this rational by the permutation count P(n, k) = n!/(n-k)!.
    /// </summary>
    /// <param name="n">The number of items; must be non-negative.</param>
    /// <param name="k">The selection size; must satisfy 0 &lt;= k &lt;= n.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 DividePermutation(long n, long k)
    {
        if (n < 0)
            throw new ArgumentException(nameof(n));

        if (k < 0 || k > n)
            throw new ArgumentException(nameof(k));

        if (n == 0) return this;

        while (k > 0)
        {
            DivideValue(n);

            n--;
            k--;
        }

        return this;
    }
        
    /// <summary>
    /// Divides this rational by the permutation count P(n, k) = n!/(n-k)!.
    /// </summary>
    /// <param name="n">The number of items; must be non-negative.</param>
    /// <param name="k">The selection size; must satisfy 0 &lt;= k &lt;= n.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 DividePermutation(ulong n, ulong k)
    {
        if (k > n)
            throw new ArgumentException(nameof(k));

        if (n == 0) return this;

        while (k > 0)
        {
            DivideValue(n);

            n--;
            k--;
        }

        return this;
    }
        

    /// <summary>
    /// Multiplies this rational by the binomial coefficient C(n, k).
    /// </summary>
    /// <param name="n">The number of items; must be non-negative.</param>
    /// <param name="k">The selection size; must satisfy 0 &lt;= k &lt;= n.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 TimesCombination(int n, int k)
    {
        if (n < 0)
            throw new ArgumentException(nameof(n));

        if (k < 0 || k > n)
            throw new ArgumentException(nameof(k));

        if (n == 0) return this;

        if (k >= n / 2) 
            k = n - k;

        while (k > 0)
        {
            TimesValue(n);
            DivideValue(k);

            n--;
            k--;
        }

        return this;
    }
        
    /// <summary>
    /// Multiplies this rational by the binomial coefficient C(n, k).
    /// </summary>
    /// <param name="n">The number of items; must be non-negative.</param>
    /// <param name="k">The selection size; must satisfy 0 &lt;= k &lt;= n.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 TimesCombination(uint n, uint k)
    {
        if (k > n)
            throw new ArgumentException(nameof(k));

        if (n == 0) return this;

        if (k >= n / 2) 
            k = n - k;

        while (k > 0)
        {
            TimesValue(n);
            DivideValue(k);

            n--;
            k--;
        }

        return this;
    }

    /// <summary>
    /// Multiplies this rational by the binomial coefficient C(n, k).
    /// </summary>
    /// <param name="n">The number of items; must be non-negative.</param>
    /// <param name="k">The selection size; must satisfy 0 &lt;= k &lt;= n.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 TimesCombination(long n, long k)
    {
        if (n < 0)
            throw new ArgumentException(nameof(n));

        if (k < 0 || k > n)
            throw new ArgumentException(nameof(k));

        if (n == 0) return this;

        if (k >= n / 2) 
            k = n - k;

        while (k > 0)
        {
            TimesValue(n);
            DivideValue(k);

            n--;
            k--;
        }

        return this;
    }
        
    /// <summary>
    /// Multiplies this rational by the binomial coefficient C(n, k).
    /// </summary>
    /// <param name="n">The number of items; must be non-negative.</param>
    /// <param name="k">The selection size; must satisfy 0 &lt;= k &lt;= n.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 TimesCombination(ulong n, ulong k)
    {
        if (k > n)
            throw new ArgumentException(nameof(k));

        if (n == 0) return this;

        if (k >= n / 2) 
            k = n - k;

        while (k > 0)
        {
            TimesValue(n);
            DivideValue(k);

            n--;
            k--;
        }

        return this;
    }
        

    /// <summary>
    /// Divides this rational by the binomial coefficient C(n, k).
    /// </summary>
    /// <param name="n">The number of items; must be non-negative.</param>
    /// <param name="k">The selection size; must satisfy 0 &lt;= k &lt;= n.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 DivideCombination(int n, int k)
    {
        if (n < 0)
            throw new ArgumentException(nameof(n));

        if (k < 0 || k > n)
            throw new ArgumentException(nameof(k));

        if (n == 0) return this;

        if (k >= n / 2) 
            k = n - k;

        while (k > 0)
        {
            DivideValue(n);
            DivideValue(k);

            n--;
            k--;
        }

        return this;
    }
        
    /// <summary>
    /// Divides this rational by the binomial coefficient C(n, k).
    /// </summary>
    /// <param name="n">The number of items; must be non-negative.</param>
    /// <param name="k">The selection size; must satisfy 0 &lt;= k &lt;= n.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 DivideCombination(uint n, uint k)
    {
        if (k > n)
            throw new ArgumentException(nameof(k));

        if (n == 0) return this;

        if (k >= n / 2) 
            k = n - k;

        while (k > 0)
        {
            DivideValue(n);
            DivideValue(k);

            n--;
            k--;
        }

        return this;
    }

    /// <summary>
    /// Divides this rational by the binomial coefficient C(n, k).
    /// </summary>
    /// <param name="n">The number of items; must be non-negative.</param>
    /// <param name="k">The selection size; must satisfy 0 &lt;= k &lt;= n.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 DivideCombination(long n, long k)
    {
        if (n < 0)
            throw new ArgumentException(nameof(n));

        if (k < 0 || k > n)
            throw new ArgumentException(nameof(k));

        if (n == 0) return this;

        if (k >= n / 2) 
            k = n - k;

        while (k > 0)
        {
            DivideValue(n);
            DivideValue(k);

            n--;
            k--;
        }

        return this;
    }
        
    /// <summary>
    /// Divides this rational by the binomial coefficient C(n, k).
    /// </summary>
    /// <param name="n">The number of items; must be non-negative.</param>
    /// <param name="k">The selection size; must satisfy 0 &lt;= k &lt;= n.</param>
    /// <returns>This instance.</returns>
    public FactoredRationalInt64 DivideCombination(ulong n, ulong k)
    {
        if (k > n)
            throw new ArgumentException(nameof(k));

        if (n == 0) return this;

        if (k >= n / 2) 
            k = n - k;

        while (k > 0)
        {
            DivideValue(n);
            DivideValue(k);

            n--;
            k--;
        }

        return this;
    }


    /// <summary>
    /// Attempts to convert this rational to a 32-bit signed integer.
    /// </summary>
    /// <returns>(true, value) on success; (false, 0) when the conversion fails.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Tuple<bool, int> TryToInt32()
    {
        try
        {
            return new Tuple<bool, int>(true, ToInt32());
        }
        catch
        {
            return Tuple.Create(false, 0);
        }
    }
        
    /// <summary>
    /// Attempts to convert this rational to a 32-bit unsigned integer.
    /// </summary>
    /// <returns>(true, value) on success; (false, 0u) when the conversion fails.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Tuple<bool, uint> TryToUInt32()
    {
        try
        {
            return new Tuple<bool, uint>(true, ToUInt32());
        }
        catch
        {
            return Tuple.Create(false, 0u);
        }
    }

    /// <summary>
    /// Attempts to convert this rational to a 64-bit signed integer.
    /// </summary>
    /// <returns>(true, value) on success; (false, 0L) when the conversion fails.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Tuple<bool, long> TryToInt64()
    {
        try
        {
            return new Tuple<bool, long>(true, ToInt64());
        }
        catch
        {
            return Tuple.Create(false, 0L);
        }
    }
        
    /// <summary>
    /// Attempts to convert this rational to a 64-bit unsigned integer.
    /// </summary>
    /// <returns>(true, value) on success; (false, 0UL) when the conversion fails.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Tuple<bool, ulong> TryToUInt64()
    {
        try
        {
            return new Tuple<bool, ulong>(true, ToUInt64());
        }
        catch
        {
            return Tuple.Create(false, 0UL);
        }
    }
        
    /// <summary>
    /// Attempts to convert this rational to a single-precision floating-point value.
    /// </summary>
    /// <returns>(true, value) on success; (false, 0f) when the conversion fails.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Tuple<bool, float> TryToFloat32()
    {
        try
        {
            return new Tuple<bool, float>(true, ToFloat32());
        }
        catch
        {
            return Tuple.Create(false, 0f);
        }
    }
        
    /// <summary>
    /// Attempts to convert this rational to a double-precision floating-point value.
    /// </summary>
    /// <returns>(true, value) on success; (false, 0d) when the conversion fails.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Tuple<bool, double> TryToFloat64()
    {
        try
        {
            return new Tuple<bool, double>(true, ToFloat64());
        }
        catch
        {
            return Tuple.Create(false, 0d);
        }
    }
        
    /// <summary>
    /// Attempts to convert this rational to an arbitrary-precision float.
    /// </summary>
    /// <returns>(true, value) on success; (false, EFloat.Zero) when the conversion fails.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Tuple<bool, EFloat> TryToEFloat()
    {
        try
        {
            return new Tuple<bool, EFloat>(true, ToEFloat());
        }
        catch
        {
            return Tuple.Create(false, EFloat.Zero);
        }
    }
        
    /// <summary>
    /// Attempts to convert this rational to an arbitrary-precision decimal.
    /// </summary>
    /// <returns>(true, value) on success; (false, EDecimal.Zero) when the conversion fails.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Tuple<bool, EDecimal> TryToEDecimal()
    {
        try
        {
            return new Tuple<bool, EDecimal>(true, ToEDecimal());
        }
        catch
        {
            return Tuple.Create(false, EDecimal.Zero);
        }
    }
        
    /// <summary>
    /// Attempts to convert this rational to an arbitrary-precision integer.
    /// </summary>
    /// <returns>(true, value) on success; (false, EInteger.Zero) when the conversion fails.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Tuple<bool, EInteger> TryToEInteger()
    {
        try
        {
            return new Tuple<bool, EInteger>(true, ToEInteger());
        }
        catch
        {
            return Tuple.Create(false, EInteger.Zero);
        }
    }


    /// <summary>
    /// Converts this rational to a 32-bit signed integer.
    /// </summary>
    /// <returns>The integer value; int.MinValue is representable.</returns>
    /// <exception cref="InvalidOperationException">Thrown when any prime power is negative.</exception>
    /// <exception cref="OverflowException">Thrown when the value does not fit in 32 bits.</exception>
    public int ToInt32()
    {
        var value = 1UL;

        foreach (var (primeFactor, power) in _primePowerDictionary)
        {
            if (power < 0)
                throw new InvalidOperationException();

            checked
            {
                value *= primeFactor.Power(power);
            }
        }
            
        checked
        {
            if (_negativeSign)
                return value == 2147483648UL ? int.MinValue : -(int)value;

            return (int)value;
        }
    }
        
    /// <summary>
    /// Converts this rational to a 32-bit unsigned integer.
    /// </summary>
    /// <returns>The integer value.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the value is negative or any prime power is negative.</exception>
    /// <exception cref="OverflowException">Thrown when the value does not fit in 32 bits.</exception>
    public uint ToUInt32()
    {
        if (_negativeSign)
            throw new InvalidOperationException();

        var value = 1UL;

        foreach (var (primeFactor, power) in _primePowerDictionary)
        {
            if (power < 0)
                throw new InvalidOperationException();

            checked
            {
                value *= primeFactor.Power(power);
            }
        }

        checked
        {
            return (uint)value;
        }
    }

    /// <summary>
    /// Converts this rational to a 64-bit signed integer.
    /// </summary>
    /// <returns>The integer value; long.MinValue is representable.</returns>
    /// <exception cref="InvalidOperationException">Thrown when any prime power is negative.</exception>
    /// <exception cref="OverflowException">Thrown when the value does not fit in 64 bits.</exception>
    public long ToInt64()
    {
        var value = 1UL;

        foreach (var (primeFactor, power) in _primePowerDictionary)
        {
            if (power < 0)
                throw new InvalidOperationException();

            checked
            {
                value *= primeFactor.Power(power);
            }
        }

        checked
        {
            if (_negativeSign)
                return value == 9223372036854775808UL ? long.MinValue : -(long)value;

            return (long)value;
        }
    }
        
    /// <summary>
    /// Converts this rational to a 64-bit unsigned integer.
    /// </summary>
    /// <returns>The integer value.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the value is negative or any prime power is negative.</exception>
    public ulong ToUInt64()
    {
        if (_negativeSign)
            throw new InvalidOperationException();

        var value = 1UL;

        foreach (var (primeFactor, power) in _primePowerDictionary)
        {
            if (power < 0)
                throw new InvalidOperationException();

            checked
            {
                value *= primeFactor.Power(power);
            }
        }
            
        return value;
    }

    /// <summary>
    /// Converts this rational to a single-precision floating-point value (possibly inexact).
    /// </summary>
    /// <returns>The converted value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float ToFloat32()
    {
        return (float)ToFloat64();
    }

    /// <summary>
    /// Converts this rational to a double-precision floating-point value (possibly inexact).
    /// </summary>
    /// <returns>The converted value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double ToFloat64()
    {
        return ToEFloat().ToDouble();

        //var value = 1d;

        //foreach (var (prime, power) in _primePowerDictionary)
        //{
        //    value *= Math.Pow(prime, power);

        //    if (double.IsNaN(value))
        //        throw new InvalidOperationException();
        //}

        //return _negativeSign ? -value : value;
    }
        
    /// <summary>
    /// Converts this rational to an arbitrary-precision integer.
    /// </summary>
    /// <returns>The exact integer value.</returns>
    /// <exception cref="InvalidOperationException">Thrown when any prime power is negative.</exception>
    public EInteger ToEInteger()
    {
        var value = _negativeSign ? -EInteger.One : EInteger.One;

        foreach (var (prime, power) in _primePowerDictionary)
        {
            if (power < 0)
                throw new InvalidOperationException();

            value *= EInteger.FromUInt64(prime).Pow(power);
        }

        return value;
    }

    /// <summary>
    /// Converts this rational to an arbitrary-precision float.
    /// </summary>
    /// <returns>The converted value.</returns>
    public EFloat ToEFloat()
    {
        var value = _negativeSign ? -EFloat.One : EFloat.One;

        foreach (var (prime, power) in _primePowerDictionary)
        {
            //EFloat.Pow returns NaN for negative exponents, so negative prime
            //powers (non-integer rationals) must be computed by division
            var p = EFloat.FromUInt64(prime);

            value *= power >= 0
                ? p.Pow(power)
                : EFloat.One / p.Pow(-power);
        }

        return value;
    }
        
    /// <summary>
    /// Converts this rational to an arbitrary-precision decimal.
    /// </summary>
    /// <returns>The converted value.</returns>
    public EDecimal ToEDecimal()
    {
        var value = _negativeSign ? -EDecimal.One : EDecimal.One;

        foreach (var (prime, power) in _primePowerDictionary)
        {
            //EDecimal.Pow returns NaN for negative exponents, so negative prime
            //powers (non-integer rationals) must be computed by division
            var p = EDecimal.FromUInt64(prime);

            value *= power >= 0
                ? p.Pow(power)
                : EDecimal.One / p.Pow(-power);
        }

        return value;
    }


    /// <summary>
    /// Enumerates the prime-factor/power pairs in increasing order of the primes.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerator<KeyValuePair<ulong, int>> GetEnumerator()
    {
        return _primePowerDictionary.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}