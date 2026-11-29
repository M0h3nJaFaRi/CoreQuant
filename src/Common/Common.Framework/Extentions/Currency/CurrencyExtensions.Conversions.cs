namespace Common.Framework.Extentions.Currency;
public static partial class CurrencyExtensions
{
    /// <summary>Formats the value as a toman amount.</summary>
    /// <param name="value">The monetary value in rials.</param>
    /// <returns>The formatted toman amount.</returns>
    public static string NormalizeCurrency(this decimal value) => value.ToTomanString();

    /// <summary>Formats the value as an Iranian rial amount.</summary>
    /// <param name="value">The monetary value in rials.</param>
    /// <returns>The formatted rial amount.</returns>
    public static string ToCurrency(this decimal value) => value.ToCurrencyString(RIAL_UNIT);

    /// <summary>Formats the value as an Iranian toman amount.</summary>
    /// <param name="value">The monetary value in rials.</param>
    /// <returns>The formatted toman amount.</returns>
    public static string ToToman(this decimal value) => value.ToTomanString();

    /// <summary>Formats the value as an Iranian rial amount.</summary>
    /// <param name="value">The monetary value in rials.</param>
    /// <returns>The formatted rial amount.</returns>
    public static string ToRial(this decimal value) => value.ToRialString();

    /// <summary>Formats the value as a price in tomans.</summary>
    /// <param name="value">The monetary value in rials.</param>
    /// <returns>The formatted toman price.</returns>
    public static string ToPrice(this decimal value) => value.ToTomanString();

    /// <summary>Formats the value as a formatted price in tomans.</summary>
    /// <param name="value">The monetary value in rials.</param>
    /// <returns>The formatted toman price.</returns>
    public static string ToFormattedPrice(this decimal value) => value.ToTomanString();

    /// <summary>Formats the value as a readable price using thousand or million suffixes.</summary>
    /// <param name="value">The monetary value in rials.</param>
    /// <returns>The readable price representation.</returns>
    public static string ToReadablePrice(this decimal value) => value.ToMoneyWithSuffix();

    /// <summary>Formats the value as a toman amount for use as a currency label.</summary>
    /// <param name="value">The monetary value in rials.</param>
    /// <returns>The formatted toman amount.</returns>
    public static string ToCurrencySymbol(this decimal value) => value.ToTomanString();

    /// <summary>Replaces negative values with zero and formats the result as tomans.</summary>
    /// <param name="value">The monetary value in rials.</param>
    /// <returns>The formatted toman amount, or zero tomans for negative values.</returns>
    public static string ToZeroIfNegative(this decimal value) => (value < 0 ? 0m : value).ToTomanString();
}