namespace Common.Framework.Extentions.DateTimes;
public static partial class DateTimeExtensions
{
    /// <summary>
    /// Adds a specified number of business days to the given date, excluding weekends.
    /// </summary>
    /// <param name="dateTime">The starting date.</param>
    /// <param name="days">The number of business days to add. Negative values subtract business days.</param>
    /// <returns>A new DateTime representing the calculated business date.</returns>
    /// <remarks>
    /// Assumes Friday and Saturday are weekend days.
    /// </remarks>
    public static DateTime AddBusinessDays(this DateTime dateTime, int days)
    {
        var sign = Math.Sign(days);
        var unsignedDays = Math.Abs(days);
        var currentDate = dateTime;

        while (unsignedDays > 0)
        {
            currentDate = currentDate.AddDays(sign);

            if (currentDate.DayOfWeek != DayOfWeek.Saturday && currentDate.DayOfWeek != DayOfWeek.Friday)
                unsignedDays--;
        }

        return currentDate;
    }

    /// <summary>
    /// Gets the first day of the month for the specified date.
    /// </summary>
    /// <param name="dateTime">The date used to determine the month.</param>
    /// <returns>A DateTime representing the first day of the month.</returns>
    public static DateTime FirstDayOfMonth(this DateTime dateTime)
        => new(dateTime.Year, dateTime.Month, 1);

    /// <summary>
    /// Gets the last day of the month for the specified date.
    /// </summary>
    /// <param name="dateTime">The date used to determine the month.</param>
    /// <returns>A DateTime representing the last day of the month.</returns>
    public static DateTime LastDayOfMonth(this DateTime dateTime)
        => dateTime.FirstDayOfMonth().AddMonths(1).AddDays(-1);

    /// <summary>
    /// Gets the first day of the year for the specified date.
    /// </summary>
    /// <param name="dateTime">The date used to determine the year.</param>
    /// <returns>A DateTime representing January 1st of the year.</returns>
    public static DateTime FirstDayOfYear(this DateTime dateTime)
        => new(dateTime.Year, 1, 1);

    /// <summary>
    /// Gets the last day of the year for the specified date.
    /// </summary>
    /// <param name="dateTime">The date used to determine the year.</param>
    /// <returns>A DateTime representing December 31st of the year.</returns>
    public static DateTime LastDayOfYear(this DateTime dateTime)
        => new(dateTime.Year, 12, 31);

    /// <summary>
    /// Gets the total number of days in the month of the specified date.
    /// </summary>
    /// <param name="dateTime">The date used to determine the month and year.</param>
    /// <returns>The number of days in the specified month.</returns>
    public static int DaysInMonth(this DateTime dateTime)
        => DateTime.DaysInMonth(dateTime.Year, dateTime.Month);
}