namespace Common.Framework.Extentions.DateTimes;
public static partial class DateTimeExtensions
{
    /// <summary>
    /// Truncates the specified date and time to the given time interval.
    /// </summary>
    /// <param name="dateTime">The date and time to truncate.</param>
    /// <param name="timeSpan">The time interval used for truncation (e.g., seconds, minutes, or hours).</param>
    /// <returns>A new DateTime with its ticks truncated to the specified interval.</returns>
    public static DateTime Truncate(this DateTime dateTime, TimeSpan timeSpan)
    {
        if (timeSpan == TimeSpan.Zero)
            return dateTime;

        return dateTime.AddTicks(-(dateTime.Ticks % timeSpan.Ticks));
    }

    /// <summary>
    /// Truncates the specified date and time to the nearest second.
    /// </summary>
    /// <param name="dateTime">The date and time to truncate.</param>
    /// <returns>A new DateTime with milliseconds and smaller time units removed.</returns>
    public static DateTime TruncateToSecond(this DateTime dateTime) => dateTime.Truncate(TimeSpan.FromSeconds(1));

    /// <summary>
    /// Truncates the specified date and time to the nearest minute.
    /// </summary>
    /// <param name="dateTime">The date and time to truncate.</param>
    /// <returns>A new DateTime with seconds and smaller time units removed.</returns>
    public static DateTime TruncateToMinute(this DateTime dateTime) => dateTime.Truncate(TimeSpan.FromMinutes(1));

    /// <summary>
    /// Truncates the specified date and time to the nearest hour.
    /// </summary>
    /// <param name="dateTime">The date and time to truncate.</param>
    /// <returns>A new DateTime with minutes and smaller time units removed.</returns>
    public static DateTime TruncateToHour(this DateTime dateTime) => dateTime.Truncate(TimeSpan.FromHours(1));
}