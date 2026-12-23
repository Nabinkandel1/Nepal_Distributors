using Google.Apis.Auth;
using Marketplace.Api.Services.GoogleTokenVerifier;
using Microsoft.Extensions.Configuration;
using NUnit.Framework;

namespace Marketplace.Api.Tests.Services;

public class GoogleTokenVerifierTests
{
    [Test]
    public void VerifyAsync_EmptyToken_ThrowsArgumentException()
    {
        var verifier = new GoogleTokenVerifier(new ConfigurationBuilder().Build());
        Assert.ThrowsAsync<ArgumentException>(async () => await verifier.VerifyAsync(string.Empty));
    }

    [Test]
    public void VerifyAsync_WhitespaceToken_ThrowsInvalidJwtException()
    {
        var verifier = new GoogleTokenVerifier(new ConfigurationBuilder().Build());
        Assert.ThrowsAsync<InvalidJwtException>(async () => await verifier.VerifyAsync(" "));
    }
}
