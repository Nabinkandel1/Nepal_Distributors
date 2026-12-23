using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Marketplace.Api.Services.Hassing;
using Marketplace.Models;
using Microsoft.Extensions.Configuration;
using NUnit.Framework;

namespace Marketplace.Api.Tests.Services;

public class JwtServiceTests
{
    [Test]
    public void GenerateToken_MissingKey_Throws()
    {
        var service = new JwtService(new ConfigurationBuilder().Build());
        Assert.Throws<Exception>(() => service.GenerateToken(new MarketplaceUser { Id = 1 }));
    }

    [Test]
    public void GenerateToken_IncludesClaimsExpiryAndRoles()
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Jwt:Key"] = "this-is-a-very-long-secret-key-for-jwt-testing-123456",
            ["Jwt:Issuer"] = "issuer", ["Jwt:Audience"] = "audience", ["Jwt:TokenLifetimeMinutes"] = "15"
        }).Build();
        var service = new JwtService(config);

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(service.GenerateToken(new MarketplaceUser
        {
            Id = 5, CompanyId = 8, CompanyName = "Acme", Email = "a@b.com", Role = "admin;seller", CompanyType = "Retail", FmcToken = "fcm"
        }));

        Assert.That(jwt.Issuer, Is.EqualTo("issuer"));
        Assert.That(jwt.Payload.Aud, Does.Contain("audience"));
        Assert.That(jwt.Claims.Any(x => x.Type == ClaimTypes.Role && x.Value == "admin_Retail"), Is.True);
        Assert.That(jwt.Claims.Any(x => x.Type == ClaimTypes.Role && x.Value == "seller_Retail"), Is.True);
        Assert.That(jwt.Claims.Any(x => x.Type == "no_fmc"), Is.False);
        Assert.That(jwt.ValidTo, Is.GreaterThan(DateTime.UtcNow));
    }
}
