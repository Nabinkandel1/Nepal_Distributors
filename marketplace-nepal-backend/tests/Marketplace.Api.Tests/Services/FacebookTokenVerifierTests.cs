using System.Net;
using System.Text;
using Marketplace.Api.Services.FacebookToken;
using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;

namespace Marketplace.Api.Tests.Services;

public class FacebookTokenVerifierTests
{
    [Test]
    public void VerifyAsync_EmptyToken_ThrowsArgumentException()
    {
        var verifier = new FacebookTokenVerifier(Mock.Of<IHttpClientFactory>(), new ConfigurationBuilder().Build());
        Assert.ThrowsAsync<ArgumentException>(async () => await verifier.VerifyAsync(string.Empty));
    }

    [Test]
    public async Task VerifyAsync_SuccessResponse_ReturnsProfile()
    {
        var client = new HttpClient(new StubHandler(HttpStatusCode.OK, "{\"id\":\"123\",\"name\":\"Acme\",\"email\":\"a@b.com\"}")) { BaseAddress = new Uri("https://graph.facebook.com/") };
        var factory = new Mock<IHttpClientFactory>(); factory.Setup(x => x.CreateClient("facebook")).Returns(client);
        var profile = await new FacebookTokenVerifier(factory.Object, new ConfigurationBuilder().Build()).VerifyAsync("token");
        Assert.That(profile!.Id, Is.EqualTo("123")); Assert.That(profile.Name, Is.EqualTo("Acme")); Assert.That(profile.Email, Is.EqualTo("a@b.com"));
    }

    [Test]
    public async Task VerifyAsync_UnsuccessfulResponse_ReturnsNull()
    {
        var client = new HttpClient(new StubHandler(HttpStatusCode.BadRequest, "{}")) { BaseAddress = new Uri("https://graph.facebook.com/") };
        var factory = new Mock<IHttpClientFactory>(); factory.Setup(x => x.CreateClient("facebook")).Returns(client);
        var profile = await new FacebookTokenVerifier(factory.Object, new ConfigurationBuilder().Build()).VerifyAsync("bad");
        Assert.That(profile, Is.Null);
    }

    private sealed class StubHandler(HttpStatusCode status, string content) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(content, Encoding.UTF8, "application/json") });
        }
    }
}
