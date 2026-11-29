namespace Common.Framework.Helpers.Structs.Numeric;

/// <summary>
/// Provides arithmetic helper methods for integer values.
/// </summary>
public static partial class IntHelper
{
    /// <summary>
    /// Adds two integers and clamps the result to the integer range on overflow.
    /// </summary>
    public static int AddClamped(int a, int b)
    {
        try
        {
            return checked(a + b);
        }
        catch (OverflowException)
        {
            return (a > 0 && b > 0) ? int.MaxValue : int.MinValue;
        }
    }

    /// <summary>
    /// Divides two integers and rounds the result upward.
    /// </summary>
    public static int DivideRoundUp(int dividend, int divisor)
    {
        if (divisor == 0)
            throw new DivideByZeroException();

        if (divisor < 0)
            return DivideRoundUp(-dividend, -divisor);

        return (dividend + divisor - 1) / divisor;
    }

    /// <summary>
    /// Calculates the greatest common divisor of two integers.
    /// </summary>
    public static int Gcd(int a, int b)
    {
        a = Math.Abs(a);
        b = Math.Abs(b);

        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }

        return a;
    }

    /// <summary>
    /// Calculates the least common multiple of two integers.
    /// </summary>
    public static long Lcm(int a, int b)
    {
        if (a == 0 || b == 0)
            return 0;

        return Math.Abs((long)a * b) / Gcd(a, b);
    }

    /// <summary>
    /// Multiplies two integers and clamps the result to the integer range on overflow.
    /// </summary>
    public static int MultiplyClamped(int a, int b)
    {
        try
        {
            return checked(a * b);
        }
        catch (OverflowException)
        {
            return ((a > 0 && b > 0) || (a < 0 && b < 0)) ? int.MaxValue : int.MinValue;
        }
    }

    /// <summary>
    /// Calculates the integer power of a base using the specified exponent.
    /// Returns zero when the exponent is negative.
    /// </summary>
    public static long Pow(int @base, int exponent)
    {
        if (exponent < 0)
            return 0;

        return (long)Math.Pow(@base, exponent);
    }

    /// <summary>
    /// Subtracts two integers and clamps the result to the integer range on overflow.
    /// </summary>
    public static int SubtractClamped(int a, int b)
    {
        try
        {
            return checked(a - b);
        }
        catch (OverflowException)
        {
            return (b < 0) ? int.MaxValue : int.MinValue;
        }
    }

    /// <summary>
    /// Swaps the values of two integer variables without using a temporary variable.
    /// </summary>
    public static void Swap(ref int a, ref int b)
    {
        a = a ^ b;
        b = a ^ b;
        a = a ^ b;
    }
}