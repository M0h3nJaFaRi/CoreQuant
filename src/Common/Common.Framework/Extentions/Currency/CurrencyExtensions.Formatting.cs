using System.Globalization;

namespace Common.Framework.Extentions.Currency;
public static partial class CurrencyExtensions
{
    /// <summary>Formats a value as Iranian rials using Persian digits and thousand separators.</summary>
    /// <param name="value">The monetary value in rials.</param>
    /// <returns>The formatted value followed by the rial unit.</returns>
    public static string ToRialString(this decimal value)
    {
        var nfi = (NumberFormatInfo)PersianCulture.NumberFormat.Clone();
        nfi.NumberDecimalDigits = 0;
        return ToPersianDigitsInternal(value.ToString("N0", nfi) + " " + RIAL_UNIT);
    }

    /// <summary>Converts a rial value to tomans and formats it using Persian digits.</summary>
    /// <param name="value">The monetary value in rials.</param>
    /// <returns>The formatted value followed by the toman unit.</returns>
    public static string ToTomanString(this decimal value)
    {
        var tomanValue = value / 10m;
        int digits = (tomanValue == Math.Truncate(tomanValue)) ? 0 : 2;
        var nfi = GetTomanFormatInfo(digits);
        return ToPersianDigitsInternal(tomanValue.ToString("N", nfi).Trim() + " " + TOMAN_UNIT);
    }

    /// <summary>Formats a value with the supplied currency unit and Persian digits.</summary>
    /// <param name="value">The monetary value to format.</param>
    /// <param name="unit">The currency unit to append.</param>
    /// <returns>The formatted value followed by the supplied unit.</returns>
    public static string ToCurrencyString(this decimal value, string unit)
    {
        var nfi = (NumberFormatInfo)PersianCulture.NumberFormat.Clone();
        nfi.NumberDecimalDigits = 0;
        return ToPersianDigitsInternal(value.ToString("N0", nfi) + " " + unit);
    }

    /// <summary>Formats a value using the requested numeric format and Persian digits.</summary>
    /// <param name="value">The numeric value to format.</param>
    /// <param name="format">The numeric format string. Defaults to <c>N0</c>.</param>
    /// <returns>The formatted value with Persian digits.</returns>
    public static string ToPersianDigits(this decimal value, string format = "N0")
        => ToPersianDigitsInternal(value.ToString(format, PersianCulture.NumberFormat));

    /// <summary>Formats a value as currency using the supplied culture.</summary>
    /// <param name="value">The monetary value to format.</param>
    /// <param name="culture">The culture whose number format is used.</param>
    /// <returns>The culture-specific currency representation.</returns>
    public static string ToLocalizedMoney(this decimal value, CultureInfo culture)
        => value.ToString("C", culture.NumberFormat);

    /// <summary>Formats a value using a culture identified by its culture code.</summary>
    /// <param name="value">The numeric value to format.</param>
    /// <param name="cultureCode">The culture name. Defaults to <c>fa-IR</c>.</param>
    /// <param name="format">The numeric format string. Defaults to <c>N0</c>.</param>
    /// <returns>The formatted value using the requested culture, or the current culture if the code is invalid.</returns>
    public static string FormatWithCulture(this decimal value, string cultureCode = "fa-IR", string format = "N0")
    {
        try
        {
            var culture = new CultureInfo(cultureCode);
            return value.ToString(format, culture.NumberFormat);
        }
        catch (CultureNotFoundException)
        {
            return value.ToString(format);
        }
    }

    /// <summary>Formats a value as an accounting currency amount in rials.</summary>
    /// <param name="value">The monetary value in rials.</param>
    /// <returns>The accounting-formatted currency representation.</returns>
    public static string ToAccountingFormat(this decimal value)
    {
        var nfi = (NumberFormatInfo)PersianCulture.NumberFormat.Clone();
        nfi.CurrencyDecimalDigits = 0;
        nfi.CurrencySymbol = RIAL_UNIT;
        nfi.CurrencyNegativePattern = 4;
        return value.ToString("C", nfi);
    }

    /// <summary>Creates a toman-specific number format with the requested decimal precision.</summary>
    /// <param name="decimalDigits">The number of decimal places to display. Defaults to zero.</param>
    /// <returns>A cloned number format configured for toman values.</returns>
    private static NumberFormatInfo GetTomanFormatInfo(int? decimalDigits = null)
    {
        var nfi = (NumberFormatInfo)PersianCulture.NumberFormat.Clone();
        nfi.CurrencySymbol = TOMAN_UNIT;
        nfi.CurrencyPositivePattern = 3;
        nfi.CurrencyNegativePattern = 8;
        nfi.CurrencyDecimalDigits = decimalDigits ?? 0;
        return nfi;
    }
}