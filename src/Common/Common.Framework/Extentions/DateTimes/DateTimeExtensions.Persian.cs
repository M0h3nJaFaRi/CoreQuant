using System.Globalization;
using Common.Framework.Extentions.DateTimes.Enums;
using Common.Framework.Extentions.DateTimes.Contract;

namespace Common.Framework.Extentions.DateTimes;
public static partial class DateTimeExtensions
{
    private static readonly string[] PersianMonths = { "فروردین", "اردیبهشت", "خرداد", "تیر", "مرداد", "شهریور", "مهر", "آبان", "آذر", "دی", "بهمن", "اسفند" };

    /// <summary>
    /// Gets the weekday corresponding to the specified date or the current date.
    /// </summary>
    /// <param name="dt">The date to evaluate. Uses the current date if null.</param>
    /// <returns>The corresponding Persian weekday enumeration value.</returns>
    public static WeekDay GetTodayWeekDay(DateTime? dt)
    {
        var systemDay = dt.HasValue ? dt.Value.DayOfWeek : DateTime.Now.DayOfWeek;
        int dayIndex = (int)systemDay;

        return (WeekDay)((dayIndex + 1) % 7);
    }

    /// <summary>
    /// Gets the list of Persian weekday names mapped to their corresponding DayOfWeek values.
    /// </summary>
    public static IReadOnlyList<PersianDayModel> PersianDayList =>
    [
        new((int)DayOfWeek.Saturday, "شنبه"),
        new((int)DayOfWeek.Sunday, "یک‌شنبه"),
        new((int)DayOfWeek.Monday, "دوشنبه"),
        new((int)DayOfWeek.Tuesday, "سه‌شنبه"),
        new((int)DayOfWeek.Wednesday, "چهار‌شنبه"),
        new((int)DayOfWeek.Thursday, "پنج‌شنبه"),
        new((int)DayOfWeek.Friday, "جمعه")
    ];

    /// <summary>
    /// Gets the list of Persian weekday names mapped to their corresponding WeekDay values.
    /// </summary>
    public static IReadOnlyList<(WeekDay Id, string Name)> PersianOfDayList =>
    [
        new(WeekDay.Saturday, "شنبه"),
        new(WeekDay.Sunday, "یک‌شنبه"),
        new(WeekDay.Monday, "دوشنبه"),
        new(WeekDay.Tuesday, "سه‌شنبه"),
        new(WeekDay.Wednesday, "چهار‌شنبه"),
        new(WeekDay.Thursday, "پنج‌شنبه"),
        new(WeekDay.Friday, "جمعه")
    ];

    /// <summary>
    /// Gets the Persian name of the specified weekday.
    /// </summary>
    /// <param name="weekDay">The weekday enumeration value.</param>
    /// <returns>The Persian name of the specified weekday.</returns>
    public static string GetNameOfDay(WeekDay weekDay) => PersianOfDayList.FirstOrDefault(x => x.Id == weekDay).Name;

    /// <summary>
    /// Converts a Gregorian date to a Persian (Shamsi) date string.
    /// </summary>
    /// <param name="dateTime">The Gregorian date to convert.</param>
    /// <returns>The Persian date in yyyy/MM/dd format, or null if the input is null.</returns>
    public static string? ToShamsiDate(this DateTime? dateTime)
    {
        if (!dateTime.HasValue)
            return null;

        var pc = new PersianCalendar();

        return $"{pc.GetYear(dateTime.Value):0000}/{pc.GetMonth(dateTime.Value):00}/{pc.GetDayOfMonth(dateTime.Value):00}";
    }

    /// <summary>
    /// Converts a Gregorian date to a Persian (Shamsi) date string.
    /// </summary>
    /// <param name="dateTime">The Gregorian date to convert.</param>
    /// <returns>The Persian date in yyyy/MM/dd format, or null if the date is invalid or unsupported.</returns>
    public static string? ToShamsiDate(this DateTime dateTime)
    {
        try
        {
            if (dateTime == DateTime.MinValue)
                return null;

            var pc = new PersianCalendar();

            if (dateTime < pc.MinSupportedDateTime || dateTime > pc.MaxSupportedDateTime)
                return null;

            return $"{pc.GetYear(dateTime):0000}/{pc.GetMonth(dateTime):00}/{pc.GetDayOfMonth(dateTime):00}";
        }
        catch (Exception)
        {
            return null;
        }
    }

    /// <summary>
    /// Converts a Gregorian date to a Persian date string using a custom format.
    /// </summary>
    /// <param name="dateTime">The Gregorian date to convert.</param>
    /// <param name="format">The desired output format. Supports yyyy, MM, dd, and MMMM placeholders.</param>
    /// <returns>The formatted Persian date string.</returns>
    public static string ToShamsiDate(this DateTime dateTime, string format)
    {
        var pc = new PersianCalendar();
        int year = pc.GetYear(dateTime);
        int month = pc.GetMonth(dateTime);
        int day = pc.GetDayOfMonth(dateTime);

        return format.Replace("MMMM", PersianMonths[month - 1])
                     .Replace("yyyy", year.ToString("0000"))
                     .Replace("MM", month.ToString("00"))
                     .Replace("dd", day.ToString("00"));
    }

    /// <summary>
    /// Gets the Persian name of the weekday for the specified date.
    /// </summary>
    /// <param name="dateTime">The date used to determine the weekday.</param>
    /// <returns>The Persian name of the weekday.</returns>
    public static string GetPersianDayOfWeek(this DateTime dateTime)
    {
        var days = new[] { "شنبه", "یکشنبه", "دوشنبه", "سه‌شنبه", "چهارشنبه", "پنجشنبه", "جمعه" };
        int index = ((int)dateTime.DayOfWeek + 1) % 7;

        return days[index];
    }

    /// <summary>
    /// Gets the Persian name of the month for the specified date.
    /// </summary>
    /// <param name="dateTime">The date used to determine the Persian month.</param>
    /// <returns>The Persian month name.</returns>
    public static string GetPersianMonth(this DateTime dateTime)
    {
        var pc = new PersianCalendar();
        int month = pc.GetMonth(dateTime);

        return PersianMonths[month - 1];
    }

    /// <summary>
    /// Determines whether the specified Persian year is a leap year.
    /// </summary>
    /// <param name="persianYear">The Persian calendar year to evaluate.</param>
    /// <returns>True if the year is considered a leap year based on the 33-year cycle; otherwise, false.</returns>
    public static bool IsPersianLeapYear(this int persianYear)
    {
        int[] leapYearsInCycle = { 1, 5, 9, 13, 17, 22, 26, 30 };
        int cycleYear = persianYear % 33;

        return Array.Exists(leapYearsInCycle, y => y == cycleYear);
    }
}