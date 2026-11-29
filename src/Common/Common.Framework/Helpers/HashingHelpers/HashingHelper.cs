namespace Common.Framework.Helpers.Hashing;

/// <summary>
/// Provides cryptographic helper methods for password hashing and validation.
/// </summary>
public static partial class HashingHelper
{
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int Iterations = 600_000;
    private const string Algorithm = "PBKDF2-SHA256";
    private const string Version = "v1";
}