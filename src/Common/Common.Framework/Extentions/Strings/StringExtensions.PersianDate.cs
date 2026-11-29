using System.Globalization;

namespace Common.Framework.Extentions.Strings;

/// <summary>
/// Provides extension methods for Persian date conversion.
/// </summary>
public static partial class StringExtensions
{
    /// <summary>
    /// Converts a Persian calendar date string to a Gregorian DateTime.
    /// </summary>
    public static DateTime ToGregorianDate(this string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentException("Date value cannot be null or empty.", nameof(input));

        var persianCalendar = new PersianCalendar();

        var parts = input.Split(['/', '-', '\\'], StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length != 3)
            throw new FormatException("Invalid Persian date format.");

        var year = int.Parse(parts[0], CultureInfo.InvariantCulture);
        var month = int.Parse(parts[1], CultureInfo.InvariantCulture);
        var day = int.Parse(parts[2], CultureInfo.InvariantCulture);

        return persianCalendar.ToDateTime(year, month, day, 0, 0, 0, 0);
    }

    /// <summary>
    /// Converts a Persian date string to a nullable Gregorian DateTime.
    /// Returns null when conversion fails.
    /// </summary>
    public static DateTime? ToGregorianDateNullValue(this string input)
    {
        try
        {
            return input.ToGregorianDate();
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Converts a Persian date string to a Gregorian DateTime with the specified time.
    /// </summary>
    public static DateTime ToGregorianDate(this string input, int hour, int minute, int second = 0)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentException("Date value cannot be null or empty.", nameof(input));

        var persianCalendar = new PersianCalendar();

        var parts = input.Split(['/', '-', '\\'], StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length != 3)
            throw new FormatException("Invalid Persian date format.");

        var year = int.Parse(parts[0], CultureInfo.InvariantCulture);
        var month = int.Parse(parts[1], CultureInfo.InvariantCulture);
        var day = int.Parse(parts[2], CultureInfo.InvariantCulture);

        return persianCalendar.ToDateTime(year, month, day, hour, minute, second, 0);
    }
}