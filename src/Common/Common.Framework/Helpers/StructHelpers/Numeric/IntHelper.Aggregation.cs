namespace Common.Framework.Helpers.Structs.Numeric;

/// <summary>
/// Provides aggregation and array helper methods for integer values.
/// </summary>
public static partial class IntHelper
{
    /// <summary>
    /// Calculates the integer average of the specified numbers without intermediate integer overflow.
    /// Returns zero when the array is null or empty.
    /// </summary>
    public static int Average(params int[] numbers)
    {
        if (numbers == null || numbers.Length == 0)
            return 0;

        long sum = 0;

        foreach (var num in numbers)
            sum += num;

        return (int)(sum / numbers.Length);
    }

    /// <summary>
    /// Returns the maximum value in the specified array.
    /// </summary>
    public static int Max(params int[] numbers)
    {
        if (numbers == null || numbers.Length == 0)
            throw new ArgumentException("Array cannot be empty.", nameof(numbers));

        return numbers.Max();
    }

    /// <summary>
    /// Returns the minimum value in the specified array.
    /// </summary>
    public static int Min(params int[] numbers)
    {
        if (numbers == null || numbers.Length == 0)
            throw new ArgumentException("Array cannot be empty.", nameof(numbers));

        return numbers.Min();
    }

    /// <summary>
    /// Calculates the sum of all values in the specified array using a long accumulator.
    /// Returns zero when the array is null.
    /// </summary>
    public static long SumArray(params int[] numbers)
    {
        if (numbers == null)
            return 0;

        long sum = 0;

        foreach (var num in numbers)
            sum += num;

        return sum;
    }

    /// <summary>
    /// Converts the specified integer array into a comma-separated string.
    /// Returns an empty string when the array is null.
    /// </summary>
    public static string ToCommaSeparatedString(params int[] numbers)
    {
        if (numbers == null)
            return string.Empty;

        return string.Join(", ", numbers);
    }
}