namespace Common.Framework.Extentions.Structs.Guids;

/// <summary>
/// Provides extension methods for parsing GUID values.
/// </summary>
public static partial class GuidExtensions
{
    /// <summary>
    /// Converts a URL-safe Base64 string into a GUID.
    /// </summary>
    /// <param name="shortString">The URL-safe Base64 representation.</param>
    /// <returns>The reconstructed GUID.</returns>
    /// <exception cref="ArgumentException">
    /// Thrown when the input is invalid or does not represent a 16-byte GUID.
    /// </exception>
    public static Guid ToGuid(this string shortString)
    {
        if (string.IsNullOrWhiteSpace(shortString))
            throw new ArgumentException("Short string cannot be null or empty.", nameof(shortString));

        var base64 = shortString.Replace('-', '+')
                                .Replace('_', '/');

        switch (base64.Length % 4)
        {
            case 2:
                base64 += "==";
                break;

            case 3:
                base64 += "=";
                break;
        }

        try
        {
            var bytes = Convert.FromBase64String(base64);

            if (bytes.Length != 16)
                throw new ArgumentException("Invalid short GUID format.", nameof(shortString));

            return new Guid(bytes);
        }
        catch (FormatException ex)
        {
            throw new ArgumentException("Invalid short GUID format.", nameof(shortString), ex);
        }
    }

    /// <summary>
    /// Attempts to parse a string into a GUID.
    /// </summary>
    public static bool TryParseGuid(this string input, out Guid result) => Guid.TryParse(input, out result);
}