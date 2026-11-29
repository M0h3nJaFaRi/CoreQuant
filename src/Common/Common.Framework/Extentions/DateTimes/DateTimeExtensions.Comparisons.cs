namespace Common.Framework.Extentions.DateTimes;
public static partial class DateTimeExtensions
{
    /// <summary>
    /// Determines whether the time difference between two dates is within the specified tolerance.
    /// </summary>
    /// <param name="date1">The first date to compare.</param>
    /// <param name="date2">The second date to compare.</param>
    /// <param name="tolerance">The maximum allowed difference in minutes.</param>
    /// <returns>True if the time difference is within the specified tolerance; otherwise, false.</returns>
    public static bool DifTime(this DateTime date1, DateTime date2, int tolerance)
    {
        TimeSpan diffResult = date1.Subtract(date2);
        return Math.Abs(diffResult.TotalMinutes) <= tolerance;
    }

    /// <summary>
    /// Determines whether the specified date falls within a given date range, including both boundaries.
    /// </summary>
    /// <param name="dt">The date to check.</param>
    /// <param name="start">The start of the date range.</param>
    /// <param name="end">The end of the date range.</param>
    /// <returns>True if the date falls within the specified range; otherwise, false.</returns>
    public static bool IsBetween(this DateTime dt, DateTime start, DateTime end)
        => dt >= start && dt <= end;

    /// <summary>
    /// Determines whether the specified DateTimeOffset falls within a given date range, including both boundaries.
    /// </summary>
    /// <param name="dt">The date and time to check.</param>
    /// <param name="start">The start of the date range.</param>
    /// <param name="end">The end of the date range.</param>
    /// <returns>True if the value falls within the specified range; otherwise, false.</returns>
    public static bool IsBetween(this DateTimeOffset dt, DateTimeOffset start, DateTimeOffset end)
        => dt >= start && dt <= end;

    /// <summary>
    /// Determines whether the specified date is today.
    /// </summary>
    /// <param name="dateTime">The date to check.</param>
    /// <returns>True if the date matches the current date; otherwise, false.</returns>
    public static bool IsToday(this DateTime dateTime)
        => dateTime.Date == DateTime.Today;

    /// <summary>
    /// Determines whether the specified date is yesterday.
    /// </summary>
    /// <param name="dateTime">The date to check.</param>
    /// <returns>True if the date matches yesterday's date; otherwise, false.</returns>
    public static bool IsYesterday(this DateTime dateTime)
        => dateTime.Date == DateTime.Today.AddDays(-1);

    /// <summary>
    /// Determines whether the specified date is tomorrow.
    /// </summary>
    /// <param name="dateTime">The date to check.</param>
    /// <returns>True if the date matches tomorrow's date; otherwise, false.</returns>
    public static bool IsTomorrow(this DateTime dateTime)
        => dateTime.Date == DateTime.Today.AddDays(1);

    /// <summary>
    /// Determines whether the specified date and time are in the future.
    /// </summary>
    /// <param name="dateTime">The date to check.</param>
    /// <returns>True if the date and time are later than the current time; otherwise, false.</returns>
    public static bool IsFuture(this DateTime dateTime)
        => dateTime > DateTime.Now;

    /// <summary>
    /// Determines whether the specified date and time are in the past.
    /// </summary>
    /// <param name="dateTime">The date to check.</param>
    /// <returns>True if the date and time are earlier than the current time; otherwise, false.</returns>
    public static bool IsPast(this DateTime dateTime)
        => dateTime < DateTime.Now;

    /// <summary>
    /// Determines whether the specified date falls within the current week.
    /// </summary>
    /// <param name="dateTime">The date to check.</param>
    /// <returns>True if the date falls between Sunday and Saturday of the current week; otherwise, false.</returns>
    public static bool IsThisWeek(this DateTime dateTime)
    {
        var today = DateTime.Today;
        var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
        var endOfWeek = startOfWeek.AddDays(6);

        return dateTime.Date >= startOfWeek && dateTime.Date <= endOfWeek;
    }

    /// <summary>
    /// Determines whether the specified date belongs to the current month.
    /// </summary>
    /// <param name="dateTime">The date to check.</param>
    /// <returns>True if the date belongs to the current month and year; otherwise, false.</returns>
    public static bool IsThisMonth(this DateTime dateTime)
    {
        var now = DateTime.Now;
        return dateTime.Year == now.Year && dateTime.Month == now.Month;
    }

    /// <summary>
    /// Determines whether the specified date belongs to the current year.
    /// </summary>
    /// <param name="dateTime">The date to check.</param>
    /// <returns>True if the date belongs to the current year; otherwise, false.</returns>
    public static bool IsThisYear(this DateTime dateTime)
        => dateTime.Year == DateTime.Now.Year;
}