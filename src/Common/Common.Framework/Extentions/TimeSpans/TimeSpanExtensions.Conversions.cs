namespace Common.Framework.Extentions.TimeSpans;

/// <summary>
/// Provides conversion extension methods for TimeSpan values.
/// </summary>
public static partial class TimeSpanExtensions
{
    /// <summary>
    /// Returns the total number of minutes, including days and hours.
    /// </summary>
    public static double TotalMinutesExact(this TimeSpan ts) => ts.TotalMinutes;

    /// <summary>
    /// Returns the total number of weeks represented by the TimeSpan.
    /// </summary>
    public static double TotalWeeks(this TimeSpan ts) => ts.TotalDays / 7;
}