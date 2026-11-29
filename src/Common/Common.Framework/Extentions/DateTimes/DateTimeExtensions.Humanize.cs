namespace Common.Framework.Extentions.DateTimes;
public static partial class DateTimeExtensions
{
    /// <summary>
    /// Returns a human-readable string for how long ago a date was.
    /// </summary>
    public static string TimeAgo(this DateTime dateTime)
    {
        var ts = DateTime.Now - dateTime;
        var delta = ts.TotalSeconds;

        if (delta < 60) 
            return "هم اکنون";

        if (delta < 120) 
            return "1 دقیقه پیش";

        if (delta < 3600) 
            return $"{Math.Floor(delta / 60)} دقیقه پیش";

        if (delta < 7200) 
            return "1 ساعت پیش";

        if (delta < 86400) 
            return $"{Math.Floor(delta / 3600)} ساعت پیش";

        if (delta < 172800) 
            return "دیروز";

        if (delta < 604800) 
            return $"{Math.Floor(delta / 86400)} روز پیش";

        if (delta < 1209600) 
            return "1 هفته پیش";

        if (delta < 2592000) 
            return $"{Math.Floor(delta / 604800)} هفته پیش";

        if (delta < 5184000) 
            return "1 ماه پیش";

        if (delta < 31536000) 
            return $"{Math.Floor(delta / 2592000)} ماه پیش";

        if (delta < 63072000) 
            return "1 سال پیش";

        return $"{Math.Floor(delta / 31536000)} سال پیش";
    }
}