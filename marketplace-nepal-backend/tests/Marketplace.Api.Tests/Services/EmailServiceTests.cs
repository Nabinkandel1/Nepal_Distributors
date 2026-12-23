using Marketplace.Api.Services.EmailService;
using Microsoft.Extensions.Configuration;
using NUnit.Framework;

namespace Marketplace.Api.Tests.Services;

public class EmailServiceTests
{
    [Test]
    public void SendAsync_InvalidSmtpPort_ThrowsFormatException()
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["SmtpSettings:Port"] = "not-a-port" }).Build();
        var service = new EmailService(config);
        Assert.ThrowsAsync<FormatException>(async () => await service.SendAsync("a@b.com", "Subject", "Body"));
    }

    [Test]
    public void SendAsync_UnreachableHost_ThrowsSocketException()
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["SmtpSettings:Host"] = "127.0.0.1", ["SmtpSettings:Port"] = "25",
            ["SmtpSettings:Username"] = "user", ["SmtpSettings:Password"] = "pass",
            ["SmtpSettings:FromEmail"] = "noreply@example.com", ["SmtpSettings:FromName"] = "Test"
        }).Build();
        var service = new EmailService(config);
        Assert.ThrowsAsync<System.Net.Sockets.SocketException>(async () => await service.SendAsync("recipient@example.com", "Subject", "<p>Body</p>"));
    }
}
