using System.Globalization;
using System.Numerics;
using System.Text;

namespace TextComposerLib
{
    /// <summary>
    /// Extension methods for appending complex numbers to a <see cref="StringBuilder"/>
    /// using invariant-culture formatting and explicit separators between the
    /// real and imaginary parts.
    /// </summary>
    public static class StringBuilderExtensions
    {
        /// <summary>
        /// Append a complex number in the form "a + b i" (with the sign of the
        /// imaginary part determining '+' or '-'). Parts equal to zero are omitted;
        /// a number with both parts zero appends "0".
        /// </summary>
        /// <param name="s">The string builder</param>
        /// <param name="number">The complex number</param>
        /// <returns>The same string builder</returns>
        public static StringBuilder Append(this StringBuilder s, Complex number)
        {
            return s.AppendComplexNumber(number.Real, number.Imaginary, "G");
        }

        /// <summary>
        /// Append a complex number using the given numeric format string for both parts.
        /// Parts equal to zero are omitted; a number with both parts zero appends "0".
        /// </summary>
        /// <param name="s">The string builder</param>
        /// <param name="number">The complex number</param>
        /// <param name="doubleFormatString">A standard .NET numeric format string</param>
        /// <returns>The same string builder</returns>
        public static StringBuilder Append(this StringBuilder s, Complex number, string doubleFormatString)
        {
            return s.AppendComplexNumber(number.Real, number.Imaginary, doubleFormatString);
        }

        /// <summary>
        /// Append a complex number followed by a line break, using the given numeric
        /// format string for both parts.
        /// </summary>
        /// <param name="s">The string builder</param>
        /// <param name="number">The complex number</param>
        /// <param name="doubleFormatString">A standard .NET numeric format string</param>
        /// <returns>The same string builder</returns>
        public static StringBuilder AppendLine(this StringBuilder s, Complex number, string doubleFormatString)
        {
            s.AppendComplexNumber(number.Real, number.Imaginary, doubleFormatString);

            return s.AppendLine();
        }

        /// <summary>
        /// Append a complex number followed by a line break, using the general ("G")
        /// numeric format for both parts.
        /// </summary>
        /// <param name="s">The string builder</param>
        /// <param name="number">The complex number</param>
        /// <returns>The same string builder</returns>
        public static StringBuilder AppendLine(this StringBuilder s, Complex number)
        {
            s.AppendComplexNumber(number.Real, number.Imaginary, "G");

            return s.AppendLine();
        }

        /// <summary>
        /// Append a complex number with the given real and imaginary parts using the
        /// given numeric format string, in the form "a + b i" with an explicit
        /// sign separator.
        /// </summary>
        /// <param name="s">The string builder</param>
        /// <param name="numberReal">The real part</param>
        /// <param name="numberImaginary">The imaginary part</param>
        /// <param name="doubleFormatString">A standard .NET numeric format string</param>
        /// <returns>The same string builder</returns>
        public static StringBuilder AppendComplexNumber(this StringBuilder s, double numberReal, double numberImaginary, string doubleFormatString)
        {
            var hasReal = numberReal != 0;
            var hasImaginary = numberImaginary != 0;

            if (!hasReal && !hasImaginary)
                return s.Append('0');

            if (hasReal)
                s.Append(numberReal.ToString(doubleFormatString, CultureInfo.InvariantCulture));

            if (hasImaginary)
            {
                if (hasReal)
                    s.Append(numberImaginary > 0 ? " + " : " - ");

                s.Append(Math.Abs(numberImaginary).ToString(doubleFormatString, CultureInfo.InvariantCulture))
                    .Append(" i");
            }

            return s;
        }

        /// <summary>
        /// Append a complex number with the given real and imaginary parts using the
        /// general ("G") numeric format, in the form "a + b i" with an explicit
        /// sign separator.
        /// </summary>
        /// <param name="s">The string builder</param>
        /// <param name="numberReal">The real part</param>
        /// <param name="numberImaginary">The imaginary part</param>
        /// <returns>The same string builder</returns>
        public static StringBuilder AppendComplexNumber(this StringBuilder s, double numberReal, double numberImaginary)
        {
            return s.AppendComplexNumber(numberReal, numberImaginary, "G");
        }
    }
}
