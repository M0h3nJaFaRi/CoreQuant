namespace Common.Framework.Extentions.DateTimes;
public static partial class DateTimeExtensions
{
    /// <summary>
    /// Converts DateTimeOffset to Unix timestamp (seconds since epoch).
    /// </summary>
    public static long ToUnixTimestamp(this DateTimeOffset dateTimeOffset) => dateTimeOffset.ToUnixTimeSeconds();

    /// <summary>
    /// Converts Unix timestamp to DateTimeOffset.
    /// </summary>
    public static DateTimeOffset FromUnixTimestamp(long timestamp) => DateTimeOffset.UnixEpoch.AddSeconds(timestamp);
}