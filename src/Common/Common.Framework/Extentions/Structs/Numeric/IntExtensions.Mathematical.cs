using System.Runtime.CompilerServices;

namespace Common.Framework.Extentions.Structs.Numeric;

/// <summary>
/// Provides mathematical extension methods for integer values.
/// </summary>
public static partial class IntExtensions
{
    /// <summary>
    /// Returns the absolute value of the specified integer.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int Abs(this int number) => Math.Abs(number);

    /// <summary>
    /// Calculates the factorial of a non-negative integer.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the input is negative.
    /// </exception>
    /// <exception cref="OverflowException">
    /// Thrown when the result exceeds the maximum value of a long.
    /// </exception>
    public static long Factorial(this int n)
    {
        if (n < 0)
            throw new ArgumentOutOfRangeException(nameof(n), "Factorial is not defined for negative numbers.");

        if (n > 20)
            throw new OverflowException("Result exceeds the maximum value of a long.");

        long result = 1;

        for (int i = 2; i <= n; i++)
            result *= i;

        return result;
    }

    /// <summary>
    /// Returns the modulo result adjusted according to the specified divisor.
    /// </summary>
    public static int Mod(this int a, int n)
    {
        int result = a % n;
        return result < 0 ? result + n : result;
    }

    /// <summary>
    /// Returns the sign of the specified integer: -1, 0, or 1.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int Sign(this int number) => Math.Sign(number);

    /// <summary>
    /// Calculates the integer square root by rounding down.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the input is negative.
    /// </exception>
    public static int SqrtInt(this int n)
    {
        if (n < 0)
            throw new ArgumentOutOfRangeException(nameof(n), "Square root is not defined for negative numbers.");

        return (int)Math.Floor(Math.Sqrt(n));
    }
}