using System.Globalization;

namespace Common.Framework.Extentions.DateTimes;
public static partial class DateTimeExtensions
{
    /// <summary>
    /// Converts a DateTime to string using the current culture's short date pattern.
    /// </summary>
    public static string ToSystemDatePattern(this DateTime date)
        => date.ToString(DateTimeFormatInfo.CurrentInfo?.ShortDatePattern);
}