namespace Common.Framework.Extentions.Currency;
public static partial class CurrencyExtensions
{
    /// <summary>Formats a toman amount using million or thousand suffixes when appropriate.</summary>
    /// <param name="value">The monetary value in rials.</param>
    /// <returns>A readable compact amount followed by the toman unit.</returns>
    public static string ToMoneyWithSuffix(this decimal value)
    {
        var tomanValue = value / 10m;
        var absValue = Math.Abs(tomanValue);
        var sign = tomanValue < 0 ? "-" : "";
        if (absValue >= 1000000m)
        {
            var formatted = (absValue / 1000000m).ToString("N1", PersianCulture.NumberFormat);
            return sign + ToPersianDigitsInternal(formatted) + " میلیون " + TOMAN_UNIT;
        }
        else if (absValue >= 1000m)
        {
            var formatted = (absValue / 1000m).ToString("N0", PersianCulture.NumberFormat);
            return sign + ToPersianDigitsInternal(formatted) + " هزار " + TOMAN_UNIT;
        }
        return tomanValue.ToTomanString();
    }

    /// <summary>Formats a toman amount using compact Latin suffixes for thousands and millions.</summary>
    /// <param name="value">The monetary value in rials.</param>
    /// <returns>A compact amount using <c>K</c> or <c>M</c> suffixes when appropriate.</returns>
    public static string ToCompactMoney(this decimal value)
    {
        var tomanValue = value / 10m;
        var absValue = Math.Abs(tomanValue);
        var sign = tomanValue < 0 ? "-" : "";
        var nfi = PersianCulture.NumberFormat;
        if (absValue >= 1000000m)
        {
            var formatted = (absValue / 1000000m).ToString("N1", nfi);
            return sign + formatted.TrimEnd('0').TrimEnd(nfi.NumberDecimalSeparator.ToCharArray()) + "M " + TOMAN_UNIT;
        }
        else if (absValue >= 1000m)
        {
            var formatted = (absValue / 1000m).ToString("N1", nfi);
            return sign + formatted.TrimEnd('0').TrimEnd(nfi.NumberDecimalSeparator.ToCharArray()) + "K " + TOMAN_UNIT;
        }
        return tomanValue.ToTomanString();
    }

    /// <summary>Prefixes the formatted toman amount with a textual color indicator based on its sign.</summary>
    /// <param name="value">The monetary value in rials.</param>
    /// <returns>The formatted amount prefixed with a red or green indicator.</returns>
    public static string ToColoredMoney(this decimal value)
        => value < 0 ? $"[قرمز] {value.ToTomanString()}" : $"[سبز] {value.ToTomanString()}";

    /// <summary>Formats a discounted price and its discount percentage when applicable.</summary>
    /// <param name="discountedPrice">The discounted price in rials.</param>
    /// <param name="originalPrice">The original price in rials.</param>
    /// <returns>The formatted discounted price, optionally followed by the discount percentage.</returns>
    public static string ToDiscountedPrice(this decimal discountedPrice, decimal originalPrice)
    {
        if (discountedPrice >= originalPrice || originalPrice == 0)
            return discountedPrice.ToTomanString();
        var percent = discountedPrice.ToPercentageOf(originalPrice);
        var discountPercentage = 100m - percent;
        return $"{discountedPrice.ToTomanString()} ({discountPercentage:N0}٪ تخفیف)";
    }

    /// <summary>Returns a free label when the value is zero; otherwise, formats the value as tomans.</summary>
    /// <param name="value">The monetary value in rials.</param>
    /// <returns>The free label for zero; otherwise, the formatted toman amount.</returns>
    public static string ToFreeIfZero(this decimal value) => value == 0m ? "رایگان" : value.ToTomanString();
}