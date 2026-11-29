using System.Text;

namespace Common.Framework.Extentions.Currency;
public static partial class CurrencyExtensions
{
    /// <summary>Replaces Western digits in the specified string with Persian digits.</summary>
    /// <param name="input">The input string.</param>
    /// <returns>The input string with Western digits replaced by Persian digits.</returns>
    public static string ToPersianDigits(this string input)
    {
        var persianNumbers = new[] { "۰", "۱", "۲", "۳", "۴", "۵", "۶", "۷", "۸", "۹" };
        var result = new StringBuilder(input);
        for (int i = 0; i < 10; i++)
            result.Replace(i.ToString(), persianNumbers[i]);
        return result.ToString();
    }

    /// <summary>Formats a decimal value with the default numeric format and converts its digits to Persian.</summary>
    /// <param name="value">The numeric value to format.</param>
    /// <returns>The formatted value with Persian digits.</returns>
    public static string ToPersianDigits(this decimal value) => value.ToString("N0").ToPersianDigits();

    /// <summary>Replaces Western digits in a formatted string with the native digits configured for Persian culture.</summary>
    /// <param name="input">The formatted input string.</param>
    /// <returns>The input string with Persian native digits.</returns>
    private static string ToPersianDigitsInternal(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;
        string result = input;
        for (int i = 0; i <= 9; i++)
            result = result.Replace(i.ToString(), PersianCulture.NumberFormat.NativeDigits[i]);
        return result;
    }
}