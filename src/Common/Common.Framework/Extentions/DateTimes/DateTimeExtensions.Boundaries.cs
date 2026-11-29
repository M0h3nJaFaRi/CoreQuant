namespace Common.Framework.Extentions.DateTimes;
public static partial class DateTimeExtensions
{
    /// <summary>
    /// Gets the start of the day (00:00:00).
    /// </summary>
    public static DateTime StartOfDay(this DateTime dateTime) => dateTime.Date;

    /// <summary>
    /// Gets the end of the day (23:59:59.999).
    /// </summary>
    public static DateTime EndOfDay(this DateTime dateTime) => dateTime.Date.AddDays(1).AddTicks(-1);

    /// <summary>
    /// Calculates age in years from birth date.
    /// </summary>
    public static int Age(this DateTime birthDate)
    {
        var today = DateTime.Today;
        var age = today.Year - birthDate.Year;

        if (birthDate.Date > today.AddYears(-age)) 
            age--;

        return age;
    }

    /// <summary>
    /// Checks if the date is a weekend (Friday or Saturday in Iran).
    /// </summary>
    public static bool IsWeekend(this DateTime dateTime) => dateTime.DayOfWeek is DayOfWeek.Friday or DayOfWeek.Saturday;

    /// <summary>
    /// Checks if the date is a weekday (not weekend).
    /// </summary>
    public static bool IsWeekday(this DateTime dateTime) => !dateTime.IsWeekend();
}