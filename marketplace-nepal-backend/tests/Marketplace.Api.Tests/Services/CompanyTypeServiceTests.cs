using Marketpalce.Repository.Repositories.StaticValueReop;
using Marketplace.Api.Services.Company;
using Marketplace.Api.Services.EmailService;
using Marketplace.Model.Models;
using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;

namespace Marketplace.Api.Tests.Services;

public class CompanyTypeServiceTests
{
    [Test]
    public async Task GetCompanyTypesAsync_ReturnsRepositoryData()
    {
        var repo = new Mock<ICompanyTypeRepository>();
        repo.Setup(x => x.GetCompanyTypesAsync()).ReturnsAsync(new List<StaticValue> { new() { StaticValueKey = "Retail" } });
        var email = new Mock<IEmailService>();
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["AppSettings:FrontendBaseUrl"] = "https://example.com" }).Build();

        var result = await new CompanyTypeService(repo.Object, email.Object, config).GetCompanyTypesAsync();

        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].StaticValueKey, Is.EqualTo("Retail"));
    }

    [Test]
    public async Task SendRegistrationEmailAsync_SendsRegistrationLink()
    {
        var repo = new Mock<ICompanyTypeRepository>();
        var email = new Mock<IEmailService>();
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["AppSettings:FrontendBaseUrl"] = "https://example.com" }).Build();
        var service = new CompanyTypeService(repo.Object, email.Object, config);

        await service.SendRegistrationEmailAsync("owner@test.com", "42", "Acme", "seller");

        email.Verify(x => x.SendAsync("owner@test.com", "Complete Your Registration", It.Is<string>(html => html.Contains("https://example.com/signup?token=") && html.Contains("Complete Registration"))), Times.Once);
    }
}
