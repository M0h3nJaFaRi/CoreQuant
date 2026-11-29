using System.Security.Cryptography;

namespace Common.Framework.Helpers.Hashing;

/// <summary>
/// Provides methods for creating and verifying self-contained password hashes.
/// </summary>
public static partial class HashingHelper
{
    /// <summary>
    /// Creates a password hash containing its algorithm, version, iteration count,
    /// salt, and derived hash.
    /// </summary>
    /// <param name="password">The plain-text password.</param>
    /// <returns>A self-contained password hash string.</returns>
    public static string CreatePasswordHash(string password)
    {
        if (string.IsNullOrEmpty(password))
            throw new ArgumentException("Password cannot be null or empty.", nameof(password));

        string salt = GenerateSalt();

        string hash = HashPassword(password, salt);

        return $"{Algorithm}${Version}${Iterations}${salt}${hash}";
    }

    /// <summary>
    /// Verifies a password against a self-contained stored password hash.
    /// </summary>
    /// <param name="password">The plain-text password to verify.</param>
    /// <param name="storedHash">The stored password hash.</param>
    /// <returns>True if the password matches; otherwise, false.</returns>
    public static bool VerifyPassword(string password, string storedHash)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrWhiteSpace(storedHash))
            return false;

        string[] parts = storedHash.Split('$');

        if (parts.Length != 5 || parts[0] != Algorithm || parts[1] != Version || !int.TryParse(parts[2], out int iterations) || iterations != Iterations)
            return false;

        try
        {
            byte[] saltBytes = Convert.FromBase64String(parts[3]);
            byte[] expectedHash = Convert.FromHexString(parts[4]);

            if (saltBytes.Length != SaltSize || expectedHash.Length != HashSize)
                return false;

            byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(password, saltBytes, iterations, HashAlgorithmName.SHA256, HashSize);

            return CryptographicOperations.FixedTimeEquals(expectedHash, actualHash);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}