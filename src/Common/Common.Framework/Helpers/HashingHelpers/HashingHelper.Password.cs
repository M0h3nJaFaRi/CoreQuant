using System.Security.Cryptography;

namespace Common.Framework.Helpers.Hashing;

/// <summary>
/// Provides methods for securely hashing passwords.
/// </summary>
public static partial class HashingHelper
{
    /// <summary>
    /// Hashes a password using PBKDF2 with SHA-256.
    /// </summary>
    /// <param name="password">The plain-text password.</param>
    /// <param name="salt">The salt encoded as a Base64 string.</param>
    /// <returns>The derived password hash encoded as a lowercase hexadecimal string.</returns>
    public static string HashPassword(string password, string salt)
    {
        if (string.IsNullOrEmpty(password))
            throw new ArgumentException("Password cannot be null or empty.", nameof(password));

        if (string.IsNullOrWhiteSpace(salt))
            throw new ArgumentException("Salt cannot be null or empty.", nameof(salt));

        byte[] saltBytes = Convert.FromBase64String(salt);

        byte[] hashBytes = Rfc2898DeriveBytes.Pbkdf2(password, saltBytes, Iterations, HashAlgorithmName.SHA256, HashSize);

        return Convert.ToHexString(hashBytes).ToLowerInvariant();
    }
}