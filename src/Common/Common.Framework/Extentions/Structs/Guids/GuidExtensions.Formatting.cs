namespace Common.Framework.Extentions.Structs.Guids;

/// <summary>
/// Provides extension methods for formatting GUID values.
/// </summary>
public static partial class GuidExtensions
{
    /// <summary>
    /// Converts a GUID to a shorter URL-safe Base64 string.
    /// </summary>
    public static string ToShortString(this Guid guid)
    {
        var bytes = guid.ToByteArray();

        return Convert.ToBase64String(bytes)
                      .Replace('+', '-')
                      .Replace('/', '_')
                      .TrimEnd('=');
    }

    /// <summary>
    /// Returns a 32-character lowercase hexadecimal representation
    /// of the GUID without hyphens.
    /// </summary>
    public static string ToCleanString(this Guid guid) => guid.ToString("N");
}