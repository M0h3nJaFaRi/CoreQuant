namespace Common.Framework.Extentions.Currency;
public static partial class CurrencyExtensions
{
    /// <summary>Rounds the value to the nearest multiple of the specified step.</summary>
    /// <param name="value">The value to round.</param>
    /// <param name="step">The rounding increment. Defaults to 100.</param>
    /// <returns>The rounded value, or the original value when the step is not positive.</returns>
    public static decimal RoundToNearest(this decimal value, int step = 100)
    {
        if (step <= 0) return value;
        return Math.Round(value / step, MidpointRounding.AwayFromZero) * step;
    }

    /// <summary>Applies a percentage discount to the specified value.</summary>
    /// <param name="value">The original value.</param>
    /// <param name="percent">The discount percentage, constrained to the range from 0 to 100.</param>
    /// <returns>The value after applying the discount.</returns>
    public static decimal ApplyDiscount(this decimal value, decimal percent)
    {
        if (percent < 0) percent = 0;
        if (percent > 100) percent = 100;
        return value * (1m - percent / 100m);
    }

    /// <summary>Adds a percentage-based tax to the specified value.</summary>
    /// <param name="value">The value before tax.</param>
    /// <param name="percent">The tax percentage. Negative values are treated as zero.</param>
    /// <returns>The value after adding tax.</returns>
    public static decimal AddTax(this decimal value, decimal percent)
    {
        if (percent < 0) percent = 0;
        return value * (1m + percent / 100m);
    }

    /// <summary>Converts a value using the specified conversion rate.</summary>
    /// <param name="value">The value to convert.</param>
    /// <param name="rate">The conversion rate. Must be greater than zero.</param>
    /// <returns>The converted value, or zero when the rate is not positive.</returns>
    public static decimal ConvertToCurrency(this decimal value, decimal rate)
    {
        if (rate <= 0) return 0m;
        return value * rate;
    }

    /// <summary>Calculates what percentage the value represents of the specified total.</summary>
    /// <param name="value">The part value.</param>
    /// <param name="total">The total value.</param>
    /// <returns>The percentage, or zero when the total is zero.</returns>
    public static decimal ToPercentageOf(this decimal value, decimal total)
    {
        if (total == 0m) return 0m;
        return value / total * 100m;
    }

    /// <summary>Determines whether the specified balance is sufficient to cover the value.</summary>
    /// <param name="value">The amount to be covered.</param>
    /// <param name="balance">The available balance.</param>
    /// <returns><see langword="true"/> when the balance is sufficient; otherwise, <see langword="false"/>.</returns>
    public static bool IsAffordable(this decimal value, decimal balance) => balance >= value;
}