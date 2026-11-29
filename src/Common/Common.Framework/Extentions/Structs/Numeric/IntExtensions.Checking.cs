using System.Runtime.CompilerServices;

namespace Common.Framework.Extentions.Structs.Numeric;

/// <summary>
/// Provides extension methods for checking and constraining integer values.
/// </summary>
public static partial class IntExtensions
{
    /// <summary>
    /// Determines whether the number is strictly between the specified boundaries.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsBetween(this int number, int min, int max) => number > min && number < max;

    /// <summary>
    /// Restricts the number to the specified inclusive range.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int Clamp(this int number, int min, int max) => Math.Clamp(number, min, max);

    /// <summary>
    /// Cycles the number within the specified inclusive range.
    /// </summary>
    public static int Cycle(this int number, int min, int max)
    {
        int range = max - min + 1;

        if (range <= 0)
            throw new ArgumentException("Max must be greater than or equal to Min.");

        int result = (number - min) % range;

        return result < 0 ? result + max : result + min;
    }

    /// <summary>
    /// Determines whether the number is even.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsEven(this int number) => (number & 1) == 0;

    /// <summary>
    /// Determines whether the number is odd.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsOdd(this int number) => (number & 1) != 0;

    /// <summary>
    /// Determines whether the number is a power of two.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsPowerOfTwo(this int number) => number > 0 && (number & (number - 1)) == 0;

    /// <summary>
    /// Determines whether the number is a prime number.
    /// </summary>
    public static bool IsPrime(this int number)
    {
        if (number <= 1)
            return false;

        if (number <= 3)
            return true;

        if (number % 2 == 0 || number % 3 == 0)
            return false;

        for (int i = 5; i * i <= number; i += 6)
            if (number % i == 0 || number % (i + 2) == 0)
                return false;

        return true;
    }

    /// <summary>
    /// Restricts the number to the specified inclusive range.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int TruncateToRange(this int number, int min, int max) => number.Clamp(min, max);

    /// <summary>
    /// Wraps the number within the specified inclusive range.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int Wrap(this int number, int min, int max) => number.Cycle(min, max);
}