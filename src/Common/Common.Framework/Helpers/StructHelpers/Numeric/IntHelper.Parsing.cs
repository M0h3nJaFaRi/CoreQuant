namespace Common.Framework.Helpers.Structs.Numeric;

/// <summary>
/// Provides integer parsing and nullable value helper methods.
/// </summary>
public static partial class IntHelper
{
    /// <summary>
    /// Parses a string into an integer or returns the specified default value when parsing fails.
    /// </summary>
    public static int ParseIntOrDefault(string s, int defaultValue = 0) => int.TryParse(s, out int result) ? result : defaultValue;

    /// <summary>
    /// Returns the integer value or zero when the nullable value is null.
    /// </summary>
    public static int GetValueOrZero(this int? value) => value ?? 0;

    /// <summary>
    /// Returns the value of a nullable struct or the specified default value.
    /// </summary>
    public static T GetValueOrDefault<T>(this T? value, T defaultValue = default) where T : struct => value ?? defaultValue;

    /// <summary>
    /// Parses a string into a nullable integer.
    /// Returns null when parsing fails.
    /// </summary>
    public static int? ParseIntOrNull(string s) => int.TryParse(s, out int result) ? (int?)result : null;
}