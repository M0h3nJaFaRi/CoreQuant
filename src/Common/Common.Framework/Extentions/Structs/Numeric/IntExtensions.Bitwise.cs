using System.Numerics;
using System.Runtime.CompilerServices;

namespace Common.Framework.Extentions.Structs.Numeric;

/// <summary>
/// Provides bitwise and binary extension methods for integer values.
/// </summary>
public static partial class IntExtensions
{
    /// <summary>
    /// Counts the number of set bits in the integer.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int BitCount(this int number) => BitOperations.PopCount((uint)number);

    /// <summary>
    /// Returns the smallest power of two greater than or equal to the specified number.
    /// Returns 1 when the input is zero or negative.
    /// </summary>
    public static int CeilToPowerOfTwo(this int n)
    {
        if (n <= 0)
            return 1;

        return (int)BitOperations.RoundUpToPowerOf2((uint)n);
    }

    /// <summary>
    /// Calculates the Hamming distance between two integers.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int HammingDistance(this int a, int b) => BitOperations.PopCount((uint)(a ^ b));

    /// <summary>
    /// Calculates the base-2 logarithm of a positive integer.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int Log2(this int number)
    {
        if (number <= 0)
            throw new ArgumentOutOfRangeException(nameof(number), "Log2 is not defined for non-positive numbers.");

        return BitOperations.Log2((uint)number);
    }

    /// <summary>
    /// Calculates the integer part of the base-10 logarithm.
    /// </summary>
    public static int Log10(this int number)
    {
        if (number <= 0)
            throw new ArgumentOutOfRangeException(nameof(number), "Log10 is not defined for non-positive numbers.");

        return (int)Math.Floor(Math.Log10(number));
    }

    /// <summary>
    /// Rotates the bits of the integer to the left.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int RotateLeft(this int value, int offset) => (int)BitOperations.RotateLeft((uint)value, offset);

    /// <summary>
    /// Rotates the bits of the integer to the right.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int RotateRight(this int value, int offset) => (int)BitOperations.RotateRight((uint)value, offset);
}