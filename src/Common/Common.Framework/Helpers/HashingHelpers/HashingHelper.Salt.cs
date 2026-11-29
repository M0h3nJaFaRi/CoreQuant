using System.Security.Cryptography;

namespace Common.Framework.Helpers.Hashing;

/// <summary>
/// Provides methods for generating cryptographically secure salts.
/// </summary>
public static partial class HashingHelper
{
    /// <summary>
    /// Generates a cryptographically secure random salt.
    /// </summary>
    /// <param name="size">The number of random bytes to generate.</param>
    /// <returns>The generated salt encoded as a Base64 string.</returns>
    public static string GenerateSalt(int size = SaltSize)
    {
        if (size <= 0)
            throw new ArgumentOutOfRangeException(nameof(size));

        byte[] saltBytes = RandomNumberGenerator.GetBytes(size);

        return Convert.ToBase64String(saltBytes);
    }
}