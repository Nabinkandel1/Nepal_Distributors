using Marketplace.Api.Services.Hassing;
using Microsoft.AspNetCore.Identity;
using NUnit.Framework;

namespace Marketplace.Api.Tests.Services;

public class CustomPasswordHasherTests
{
    [Test]
    public void Constructor_InvalidIteration_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new CustomPasswordHasher<object>(0));
    }

    [Test]
    public void HashAndVerify_CorrectPassword_Succeeds()
    {
        var hasher = new CustomPasswordHasher<object>(1000);
        var hash = hasher.HashPassword(new object(), "StrongPass!123");
        Assert.That(hasher.VerifyHashedPassword(new object(), hash, "StrongPass!123"), Is.EqualTo(PasswordVerificationResult.Success));
    }

    [Test]
    public void Verify_WrongPasswordOrMalformedHash_Fails()
    {
        var hasher = new CustomPasswordHasher<object>(1000);
        var hash = hasher.HashPassword(new object(), "correct");
        Assert.That(hasher.VerifyHashedPassword(new object(), hash, "wrong"), Is.EqualTo(PasswordVerificationResult.Failed));
        Assert.That(hasher.VerifyHashedPassword(new object(), "bad-format", "correct"), Is.EqualTo(PasswordVerificationResult.Failed));
    }

    [Test]
    public void HashPassword_NullPassword_Throws()
    {
        var hasher = new CustomPasswordHasher<object>(1000);
        Assert.Throws<ArgumentNullException>(() => hasher.HashPassword(new object(), null!));
    }
}
