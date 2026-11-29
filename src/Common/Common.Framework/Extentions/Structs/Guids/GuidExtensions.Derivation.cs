using System.Text;
using System.Security.Cryptography;

namespace Common.Framework.Extentions.Structs.Guids;

/// <summary>
/// Provides extension methods for deterministic GUID generation.
/// </summary>
public static partial class GuidExtensions
{
    /// <summary>
    /// Generates a deterministic GUID based on the current GUID and a salt.
    /// </summary>
    /// <param name="guid">The parent GUID.</param>
    /// <param name="salt">The string used to derive the new GUID.</param>
    /// <returns>A deterministic GUID derived from the parent GUID and salt.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when the salt is null.
    /// </exception>
    public static Guid DeriveGuid(this Guid guid, string salt)
    {
        if (salt == null)
            throw new ArgumentNullException(nameof(salt));

        using var sha1 = SHA1.Create();

        var guidBytes = guid.ToByteArray();
        var saltBytes = Encoding.UTF8.GetBytes(salt);

        var combined = new byte[guidBytes.Length + saltBytes.Length];

        Buffer.BlockCopy(guidBytes, 0, combined, 0, guidBytes.Length);
        Buffer.BlockCopy(saltBytes, 0, combined, guidBytes.Length, saltBytes.Length);

        var hash = sha1.ComputeHash(combined);
        var guidHash = new byte[16];

        Buffer.BlockCopy(hash, 0, guidHash, 0, guidHash.Length);

        return new Guid(guidHash);
    }
}