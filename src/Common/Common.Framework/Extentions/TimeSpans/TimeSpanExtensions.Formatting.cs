namespace Common.Framework.Extentions.TimeSpans;

/// <summary>
/// Provides formatting extension methods for TimeSpan values.
/// </summary>
public static partial class TimeSpanExtensions
{
    /// <summary>
    /// Converts a TimeSpan into a human-readable English string.
    /// </summary>
    public static string ToHumanReadable(this TimeSpan ts)
    {
        if (ts == TimeSpan.Zero)
            return "0 seconds";

        string result = string.Empty;

        if (ts.Days > 0)
            result += $"{ts.Days} days, ";

        if (ts.Hours > 0)
            result += $"{ts.Hours} hours, ";

        if (ts.Minutes > 0)
            result += $"{ts.Minutes} minutes, ";

        if (ts.Seconds > 0)
            result += $"{ts.Seconds} seconds, ";

        return result.Trim().TrimEnd(',');
    }

    /// <summary>
    /// Converts a TimeSpan into a human-readable Persian string.
    /// </summary>
    public static string ToHumanReadablePersian(this TimeSpan ts)
    {
        if (ts == TimeSpan.Zero)
            return "0 seconds";

        string result = string.Empty;

        if (ts.Days > 0)
            result += $"{ts.Days} روز, ";

        if (ts.Hours > 0)
            result += $"{ts.Hours} ساعت, ";

        if (ts.Minutes > 0)
            result += $"{ts.Minutes} دقیقه, ";

        if (ts.Seconds > 0)
            result += $"{ts.Seconds} ثانیه, ";

        return result.Trim().TrimEnd(',');
    }

    /// <summary>
    /// Converts a TimeSpan into a short string representation.
    /// </summary>
    public static string ToShortString(this TimeSpan ts)
    {
        if (ts == TimeSpan.Zero)
            return "0m";

        List<string> parts = new();

        if (ts.Days > 0)
            parts.Add($"{ts.Days}d");

        if (ts.Hours > 0)
            parts.Add($"{ts.Hours}h");

        if (ts.Minutes > 0)
            parts.Add($"{ts.Minutes}m");

        if (ts.Seconds > 0 && ts.Days == 0)
            parts.Add($"{ts.Seconds}s");

        return string.Join(" ", parts);
    }

    /// <summary>
    /// Converts a TimeSpan into a dictionary of English component names and values.
    /// </summary>
    public static Dictionary<string, int> ToDictionary(this TimeSpan ts)
    {
        return new Dictionary<string, int>
        {
            { "Days", ts.Days },
            { "Hours", ts.Hours },
            { "Minutes", ts.Minutes },
            { "Seconds", ts.Seconds },
            { "Milliseconds", ts.Milliseconds }
        };
    }

    /// <summary>
    /// Converts a TimeSpan into a dictionary of Persian component names and values.
    /// </summary>
    public static Dictionary<string, int> ToDictionaryPersian(this TimeSpan ts)
    {
        return new Dictionary<string, int>
        {
            { "روز", ts.Days },
            { "ساعت", ts.Hours },
            { "دقیقه", ts.Minutes },
            { "ثانیه", ts.Seconds },
            { "میلی ثانیه", ts.Milliseconds }
        };
    }
}