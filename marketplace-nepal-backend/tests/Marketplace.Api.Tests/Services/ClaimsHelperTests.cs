using System.Security.Claims;
using Marketplace.Api.Services.Helper;
using NUnit.Framework;

namespace Marketplace.Api.Tests.Services;

public class ClaimsHelperTests
{
    [Test]
    public void GetClaimValue_ReturnsExistingValue()
    {
        var principal = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim("user_id", "321") }));
        Assert.That(principal.GetClaimValue("user_id"), Is.EqualTo("321"));
    }

    [Test]
    public void GetClaimValue_NullMissingOrEmpty_ReturnsNull()
    {
        Assert.That(((ClaimsPrincipal)null!).GetClaimValue("id"), Is.Null);
        var principal = new ClaimsPrincipal(new ClaimsIdentity());
        Assert.That(principal.GetClaimValue("missing"), Is.Null);
        Assert.That(principal.GetClaimValue(" "), Is.Null);
    }
}
