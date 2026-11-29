using Common.Framework.Helpers.Hashing;

namespace CoreQuant.Commen.UnitTests.Helpers;

public sealed class HashingHelperPasswordTests
{
    [Fact]
    public void CreatePasswordHash_ThenVerifyPassword_ReturnsTrue()
    {
        const string password = "p@ssw0rd!";

        var storedHash = HashingHelper.CreatePasswordHash(password);

        Assert.True(HashingHelper.VerifyPassword(password, storedHash));
    }

    [Fact]
    public void VerifyPassword_WithWrongPassword_ReturnsFalse()
    {
        var storedHash = HashingHelper.CreatePasswordHash("correct");

        Assert.False(HashingHelper.VerifyPassword("wrong", storedHash));
    }

    [Fact]
    public void VerifyPassword_WithTamperedHash_ReturnsFalse()
    {
        var storedHash = HashingHelper.CreatePasswordHash("secret");

        var tampered = storedHash[..^4] + "ffff";

        Assert.False(HashingHelper.VerifyPassword("secret", tampered));
    }

    [Fact]
    public void CreatePasswordHash_WithEmptyPassword_Throws()
    {
        Assert.Throws<ArgumentException>(() => HashingHelper.CreatePasswordHash(string.Empty));
    }
}