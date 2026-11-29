using System.Security.Cryptography;

namespace Common.Framework.Helpers.Hashing;

/// <summary>
/// Provides methods for validating password hashes.
/// </summary>
public static partial class HashingHelper
{
    /// <summary>
    /// Compares a stored password hash with the hash of a supplied password.
    /// </summary>
    /// <param name="password">The stored password hash.</param>
    /// <param name="newPassword">The password to validate.</param>
    /// <param name="salt">The salt used during hashing.</param>
    /// <returns>True if the password matches; otherwise, false.</returns>
    public static bool ComparePassword(string password, string newPassword, string salt)
    {
        if (string.IsNullOrWhiteSpace(password) || string.IsNullOrEmpty(newPassword) || string.IsNullOrWhiteSpace(salt))
            return false;

        try
        {
            byte[] storedHash = Convert.FromHexString(password);

            byte[] saltBytes = Convert.FromBase64String(salt);

            byte[] computedHash = Rfc2898DeriveBytes.Pbkdf2(newPassword, saltBytes, Iterations, HashAlgorithmName.SHA256, HashSize);

            return storedHash.Length == computedHash.Length && CryptographicOperations.FixedTimeEquals(storedHash, computedHash);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}