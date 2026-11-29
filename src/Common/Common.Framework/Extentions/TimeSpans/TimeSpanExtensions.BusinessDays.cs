namespace Common.Framework.Extentions.TimeSpans;

/// <summary>
/// Provides business-day related extension methods for TimeSpan values.
/// </summary>
public static partial class TimeSpanExtensions
{
    /// <summary>
    /// Adds the specified number of business days, excluding Saturdays and Sundays.
    /// </summary>
    public static TimeSpan AddBusinessDays(this TimeSpan ts, int businessDays)
    {
        var date = DateTime.Now.Add(ts);
        int addedDays = 0;

        while (addedDays < businessDays)
        {
            date = date.AddDays(1);

            if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                addedDays++;
        }

        return date - DateTime.Now;
    }
}