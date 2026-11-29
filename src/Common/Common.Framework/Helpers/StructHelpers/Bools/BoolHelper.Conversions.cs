namespace Common.Framework.Helpers.Structs.Bools;

/// <summary>
/// Provides helper methods for converting values to boolean representations.
/// </summary>
public static partial class BoolHelper
{
    /// <summary>
    /// Converts an integer to a boolean value.
    /// Returns false for zero and true for any non-zero value.
    /// </summary>
    public static bool FromInt(int value) => value != 0;

    /// <summary>
    /// Parses common boolean representations such as
    /// true, false, 1, 0, yes, no, y, n, on, and off.
    /// </summary>
    public static bool ParseLenient(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return false;

        var normalized = input.Trim();

        return normalized.Equals("true", StringComparison.OrdinalIgnoreCase)
            || normalized == "1"
            || normalized.Equals("yes", StringComparison.OrdinalIgnoreCase)
            || normalized.Equals("y", StringComparison.OrdinalIgnoreCase)
            || normalized.Equals("on", StringComparison.OrdinalIgnoreCase);
    }
}