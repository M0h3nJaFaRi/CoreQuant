namespace Common.Framework.Extentions.TimeSpans;

/// <summary>
/// Provides arithmetic extension methods for TimeSpan values.
/// </summary>
public static partial class TimeSpanExtensions
{
    /// <summary>
    /// Calculates the percentage of this TimeSpan relative to another TimeSpan.
    /// Returns zero when the other TimeSpan is zero.
    /// </summary>
    public static double PercentageOf(this TimeSpan ts, TimeSpan other)
    {
        if (other == TimeSpan.Zero)
            return 0;

        return (ts.TotalMilliseconds / other.TotalMilliseconds) * 100;
    }

    /// <summary>
    /// Multiplies the TimeSpan by the specified factor.
    /// </summary>
    public static TimeSpan Multiply(this TimeSpan ts, double factor) => TimeSpan.FromTicks((long)(ts.Ticks * factor));

    /// <summary>
    /// Divides the TimeSpan by the specified divisor.
    /// </summary>
    public static TimeSpan Divide(this TimeSpan ts, double divisor)
    {
        if (divisor == 0)
            throw new DivideByZeroException();

        return TimeSpan.FromTicks((long)(ts.Ticks / divisor));
    }
}