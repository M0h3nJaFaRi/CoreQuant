using System.Globalization;

namespace Common.Framework.Extentions.Currency;
public static partial class CurrencyExtensions
{
    /// <summary>
    /// Gets the Persian culture used for currency and number formatting.
    /// </summary>
    private static readonly CultureInfo PersianCulture = new("fa-IR");

    /// <summary>
    /// Represents the Iranian toman currency unit.
    /// </summary>
    private const string TOMAN_UNIT = "تومان";

    /// <summary>
    /// Represents the Iranian rial currency unit.
    /// </summary>
    private const string RIAL_UNIT = "ریال";
}