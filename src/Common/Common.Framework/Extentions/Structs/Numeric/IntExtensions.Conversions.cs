namespace Common.Framework.Extentions.Structs.Numeric;

/// <summary>
/// Provides string and digit conversion extension methods for integer values.
/// </summary>
public static partial class IntExtensions
{
    /// <summary>
    /// Reverses the digits of an integer while preserving its sign.
    /// </summary>
    public static int ReverseDigits(this int number)
    {
        int sign = Math.Sign(number);
        number = number.Abs();

        long reversed = 0;

        while (number > 0)
        {
            reversed = reversed * 10 + (number % 10);
            number /= 10;
        }

        if (reversed > int.MaxValue)
            throw new OverflowException("Reversed number exceeds the maximum value of an int.");

        return (int)reversed * sign;
    }

    /// <summary>
    /// Returns the integer value or zero when the nullable value is null.
    /// </summary>
    public static int RealValue(this int? number) => number ?? 0;

    /// <summary>
    /// Converts the integer into a 32-character binary string.
    /// </summary>
    public static string ToBinaryStringPadded(this int number) => Convert.ToString(number, 2).PadLeft(32, '0');

    /// <summary>
    /// Converts the integer into an eight-character hexadecimal string.
    /// </summary>
    public static string ToHexStringPadded(this int number) => number.ToString("X8");

    /// <summary>
    /// Converts the integer into an octal string.
    /// </summary>
    public static string ToOctalString(this int number) => Convert.ToString(number, 8);
}