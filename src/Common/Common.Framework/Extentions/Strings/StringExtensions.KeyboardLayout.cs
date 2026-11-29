using Common.Framework.Extentions.Strings.Enums;
using System.Text;

namespace Common.Framework.Extentions.Strings;
public static partial class StringExtensions
{
    private static readonly Dictionary<string, string> PersianToEnglish = new()
    {
        { "ض", "q" }, { "ص", "w" }, { "ث", "e" }, { "ق", "r" },
        { "ف", "t" }, { "غ", "y" }, { "ع", "u" }, { "ه", "i" },
        { "خ", "o" }, { "ح", "p" }, { "ج", "[" }, { "چ", "]" },
        { "ش", "a" }, { "س", "s" }, { "ی", "d" }, { "ب", "f" },
        { "ل", "g" }, { "ا", "h" }, { "ت", "j" }, { "ن", "k" },
        { "م", "l" }, { "ک", ";" }, { "گ", "'" }, { "ظ", "z" },
        { "ط", "x" }, { "ز", "c" }, { "ر", "v" }, { "ذ", "b" },
        { "د", "n" }, { "پ", "m" }, { "و", "," },
        { "َ", "Q" }, { "ُ", "W" }, { "ِ", "E" }, { "ّ", "R" },
        { "ْ", "T" }, { "‌", " " }, { "ئ", "O" }, { "آ", "o" },
        { "ء", "P" }, { " ", " " }, { "-", "-" }, { ".", "." },
        { ",", "," }, { "؟", "?" }
    };

    private static readonly Dictionary<string, string> EnglishToPersian = PersianToEnglish.GroupBy(item => item.Value)
                                                                                          .ToDictionary(group => group.Key, group => group.First().Key);

    /// <summary>
    /// Converts Persian and Arabic digits to English digits.
    /// </summary>
    /// <param name="value">The input string.</param>
    /// <returns>The string containing English digits.</returns>
    public static string ToEnglishNumbers(this string value)
    {
        if (value.IsEmpty())
            return value;

        var builder = new StringBuilder();

        foreach (char character in value)
        {
            if (character >= '۰' && character <= '۹')
                builder.Append((char)(character - '۰' + '0'));
            else if (character >= '٠' && character <= '٩')
                builder.Append((char)(character - '٠' + '0'));
            else
                builder.Append(character);
        }

        return builder.ToString();
    }

    /// <summary>
    /// Converts English digits to Persian digits.
    /// </summary>
    /// <param name="value">The input string.</param>
    /// <returns>The string containing Persian digits.</returns>
    public static string ToPersianNumbers(this string value)
    {
        if (value.IsEmpty())
            return value;

        return value.Replace("0", "۰")
                    .Replace("1", "۱")
                    .Replace("2", "۲")
                    .Replace("3", "۳")
                    .Replace("4", "۴")
                    .Replace("5", "۵")
                    .Replace("6", "۶")
                    .Replace("7", "۷")
                    .Replace("8", "۸")
                    .Replace("9", "۹");
    }

    /// <summary>
    /// Converts Persian digits to English digits using a lookup dictionary.
    /// </summary>
    /// <param name="persianStr">The input string.</param>
    /// <returns>The converted string, or an empty string when the input is null, empty, or whitespace.</returns>
    public static string PersianToEnglishV2(this string persianStr)
    {
        if (string.IsNullOrWhiteSpace(persianStr))
            return string.Empty;

        Dictionary<string, string> digits = new()
        {
            ["۰"] = "0",
            ["۱"] = "1",
            ["۲"] = "2",
            ["۳"] = "3",
            ["۴"] = "4",
            ["۵"] = "5",
            ["۶"] = "6",
            ["۷"] = "7",
            ["۸"] = "8",
            ["۹"] = "9"
        };

        return digits.Aggregate(
            persianStr,
            (current, item) => current.Replace(item.Key, item.Value));
    }

    /// <summary>
    /// Converts text typed using one keyboard layout into the corresponding characters of another layout.
    /// </summary>
    /// <param name="value">The input text.</param>
    /// <param name="direction">The direction of the keyboard-layout conversion.</param>
    /// <returns>The converted text.</returns>
    public static string ConvertLayout(this string value, KeyboardLayoutDirection direction)
    {
        if (string.IsNullOrEmpty(value))
            return value;

        var map = direction == KeyboardLayoutDirection.PersianToEnglish ? PersianToEnglish : EnglishToPersian;

        var result = new StringBuilder();

        foreach (char character in value)
        {
            var key = character.ToString();

            result.Append(map.TryGetValue(key, out var mappedValue) ? mappedValue : key);
        }

        return direction == KeyboardLayoutDirection.PersianToEnglish ? result.ToString().ToLower() : result.ToString();
    }
}