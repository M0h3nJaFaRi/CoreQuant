namespace Common.Framework.Extentions.TimeSpans;

/// <summary>
/// Provides validation and comparison extension methods for TimeSpan values.
/// </summary>
public static partial class TimeSpanExtensions
{
    /// <summary>
    /// Checks whether the TimeSpan is positive.
    /// </summary>
    public static bool IsPositive(this TimeSpan ts) => ts.Ticks > 0;

    /// <summary>
    /// Checks whether the TimeSpan is negative.
    /// </summary>
    public static bool IsNegative(this TimeSpan ts) => ts.Ticks < 0;

    /// <summary>
    /// Checks whether the TimeSpan is zero.
    /// </summary>
    public static bool IsZero(this TimeSpan ts) => ts == TimeSpan.Zero;

    /// <summary>
    /// Clamps the TimeSpan between the specified minimum and maximum values.
    /// </summary>
    public static TimeSpan Clamp(this TimeSpan ts, TimeSpan min, TimeSpan max)
    {
        if (ts < min)
            return min;

        if (ts > max)
            return max;

        return ts;
    }

    /// <summary>
    /// Returns the absolute value of the TimeSpan.
    /// </summary>
    public static TimeSpan Abs(this TimeSpan ts) => ts.Duration();

    /// <summary>
    /// Checks whether the TimeSpan is within the specified inclusive range.
    /// </summary>
    public static bool Between(this TimeSpan ts, TimeSpan min, TimeSpan max)
    {
        return ts >= min && ts <= max;
    }
}