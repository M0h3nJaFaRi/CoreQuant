namespace Common.Framework.Extentions.TimeSpans;

/// <summary>
/// Provides rounding and truncation extension methods for TimeSpan values.
/// </summary>
public static partial class TimeSpanExtensions
{
    /// <summary>
    /// Rounds the TimeSpan to the nearest minute.
    /// </summary>
    public static TimeSpan RoundToNearestMinute(this TimeSpan ts) => TimeSpan.FromMinutes(Math.Round(ts.TotalMinutes));

    /// <summary>
    /// Rounds the TimeSpan to the nearest hour.
    /// </summary>
    public static TimeSpan RoundToNearestHour(this TimeSpan ts) => TimeSpan.FromHours(Math.Round(ts.TotalHours));

    /// <summary>
    /// Rounds the TimeSpan to the nearest day.
    /// </summary>
    public static TimeSpan RoundToNearestDay(this TimeSpan ts) => TimeSpan.FromDays(Math.Round(ts.TotalDays));

    /// <summary>
    /// Truncates the TimeSpan to whole minutes.
    /// </summary>
    public static TimeSpan TruncateToMinutes(this TimeSpan ts) => TimeSpan.FromMinutes(Math.Floor(ts.TotalMinutes));

    /// <summary>
    /// Truncates the TimeSpan to whole hours.
    /// </summary>
    public static TimeSpan TruncateToHours(this TimeSpan ts) => TimeSpan.FromHours(Math.Floor(ts.TotalHours));

    /// <summary>
    /// Truncates the TimeSpan to whole days.
    /// </summary>
    public static TimeSpan TruncateToDays(this TimeSpan ts) => TimeSpan.FromDays(Math.Floor(ts.TotalDays));
}