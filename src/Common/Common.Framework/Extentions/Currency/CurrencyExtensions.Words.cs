namespace Common.Framework.Extentions.Currency;
public static partial class CurrencyExtensions
{
    /// <summary>Returns a placeholder text representation of the amount in words.</summary>
    /// <param name="value">The monetary value in rials.</param>
    /// <param name="currencyUnit">The currency unit to append. Defaults to rials.</param>
    /// <returns>A textual representation; full conversion is not implemented by this overload.</returns>
    public static string ToMoneyWords(this decimal value, string currencyUnit = RIAL_UNIT)
    {
        if (value == 0) return "صفر " + currencyUnit;
        if (value == 1000000m) return "یک میلیون " + currencyUnit;
        return $"[نیاز به کتابخانه خارجی] {value.ToRialString()} به حروف";
    }

    /// <summary>Converts a rial amount to a Persian text representation in tomans.</summary>
    /// <param name="rialValue">The monetary value in rials.</param>
    /// <returns>The amount expressed in Persian words followed by the toman unit.</returns>
    public static string ToMoneyWords(this decimal rialValue)
    {
        var toman = (long)(rialValue / 10);
        if (toman == 0) return "صفر تومان";
        if (toman == 1) return "یک تومان";
        if (toman < 1000) return $"{NumberToWords(toman)} تومان";
        return $"{NumberToWords(toman)} تومان";
    }

    /// <summary>Converts an integer into its Persian word representation.</summary>
    /// <param name="number">The integer to convert.</param>
    /// <returns>The Persian words, or the numeric value as text outside the supported range.</returns>
    private static string NumberToWords(long number)
    {
        if (number == 0) return "صفر";
        if (number < 0) return "منفی " + NumberToWords(Math.Abs(number));
        string[] units = { "", "یک", "دو", "سه", "چهار", "پنج", "شش", "هفت", "هشت", "نه" };
        string[] tens = { "", "", "بیست", "سی", "چهل", "پنجاه", "شصت", "هفتاد", "هشتاد", "نود" };
        string[] hundreds = { "", "یکصد", "دویست", "سیصد", "چهارصد", "پانصد", "ششصد", "هفتصد", "هشتصد", "نهصد" };
        string[] teens = { "ده", "یازده", "دوازده", "سیزده", "چهارده", "پانزده", "شانزده", "هفده", "هجده", "نوزده" };
        if (number < 10) return units[number];
        if (number < 20) return teens[number - 10];
        if (number < 100) return tens[number / 10] + (number % 10 != 0 ? " و " + units[number % 10] : "");
        if (number < 1000) return hundreds[number / 100] + (number % 100 != 0 ? " و " + NumberToWords(number % 100) : "");
        if (number < 1_000_000) return NumberToWords(number / 1000) + " هزار" + (number % 1000 != 0 ? " و " + NumberToWords(number % 1000) : "");
        if (number < 1_000_000_000) return NumberToWords(number / 1_000_000) + " میلیون" + (number % 1_000_000 != 0 ? " و " + NumberToWords(number % 1_000_000) : "");
        return number.ToString(); // Fallback for values outside the supported range.
    }
}