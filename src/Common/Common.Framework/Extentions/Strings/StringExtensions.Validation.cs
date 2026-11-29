using System.Net.Mail;
using System.Text.RegularExpressions;

namespace Common.Framework.Extentions.Strings;
public static partial class StringExtensions
{
    /// <summary>
    /// Determines whether the specified string is a valid email address.
    /// </summary>
    /// <param name="value">The email address to validate.</param>
    /// <returns>True if the email address is valid; otherwise, false.</returns>
    public static bool IsEmail(this string value)
    {
        if (value.IsEmpty())
            return false;

        try
        {
            var address = new MailAddress(value);
            return address.Address == value;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Determines whether the specified string is a valid absolute HTTP or HTTPS URL.
    /// </summary>
    /// <param name="url">The URL to validate.</param>
    /// <returns>True if the URL is valid and uses HTTP or HTTPS; otherwise, false.</returns>
    public static bool IsValidUrl(this string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return false;

        return Uri.TryCreate(url, UriKind.Absolute, out Uri uriResult) && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
    }

    /// <summary>
    /// Determines whether the specified string is a valid Iranian mobile number.
    /// </summary>
    /// <param name="value">The mobile number to validate.</param>
    /// <returns>True if the number matches the expected Iranian mobile format; otherwise, false.</returns>
    public static bool IsIranianMobile(this string value)
    {
        if (value.IsEmpty())
            return false;

        var cleaned = value
            .ToEnglishNumbers()
            .Replace("+98", "0")
            .Replace(" ", "")
            .Replace("-", "");

        return Regex.IsMatch(cleaned, @"^09\d{9}$");
    }

    /// <summary>
    /// Validates an Iranian national identification code using its checksum.
    /// </summary>
    /// <param name="value">The national identification code.</param>
    /// <returns>True if the code passes checksum validation; otherwise, false.</returns>
    public static bool IsNationalCode(this string value)
    {
        if (value.IsEmpty() || value.Length != 10 || !value.All(char.IsDigit))
            return false;

        var check = int.Parse(value[9].ToString());
        var sum = 0;

        for (int i = 0; i < 9; i++)
            sum += int.Parse(value[i].ToString()) * (10 - i);

        var remainder = sum % 11;

        return (remainder < 2 && check == remainder)
               || (remainder >= 2 && check == 11 - remainder);
    }

    /// <summary>
    /// Determines whether all characters in the string are digits.
    /// </summary>
    /// <param name="str">The string to validate.</param>
    /// <returns>True if all characters are digits; otherwise, false.</returns>
    public static bool IsNumeric(this string str) => str.All(char.IsDigit);

    /// <summary>
    /// Determines whether the specified string represents a valid GUID.
    /// </summary>
    /// <param name="source">The string to validate.</param>
    /// <returns>True if the string is a valid GUID; otherwise, false.</returns>
    public static bool IsGuid(this string source) => !string.IsNullOrWhiteSpace(source) && Guid.TryParse(source, out _);
}