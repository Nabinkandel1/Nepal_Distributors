using Marketpalce.Repository.Repositories.StaticValueReop;
using Marketplace.Api.Services.Helper;
using Marketplace.Model.Models;
using Moq;
using NUnit.Framework;

namespace Marketplace.Api.Tests.Services;

public class MailHelperTests
{
    [Test]
    public async Task GetTemplateAsync_ReplacesPlaceholders()
    {
        var repo = new Mock<IStaticValueRepository>();
        repo.Setup(x => x.GetSingleAsync(It.IsAny<StaticValueFilter>())).ReturnsAsync(new StaticValue { StaticData = "<p>Hello #USER#</p>" });

        var html = await MailHelper.GetTemplateAsync(repo.Object, "welcome", new Dictionary<string, string> { ["#USER#"] = "Nabin" });

        Assert.That(html, Does.Contain("Hello Nabin"));
    }

    [Test]
    public void GetTemplateAsync_InvalidArguments_Throws()
    {
        Assert.ThrowsAsync<ArgumentNullException>(async () => await MailHelper.GetTemplateAsync(null!, "welcome", null));
        var repo = new Mock<IStaticValueRepository>();
        Assert.ThrowsAsync<ArgumentNullException>(async () => await MailHelper.GetTemplateAsync(repo.Object, " ", null));
    }

    [Test]
    public async Task GetTemplateAsync_MissingTemplate_ReturnsNull()
    {
        var repo = new Mock<IStaticValueRepository>();
        repo.Setup(x => x.GetSingleAsync(It.IsAny<StaticValueFilter>())).ReturnsAsync((StaticValue?)null);
        Assert.That(await MailHelper.GetTemplateAsync(repo.Object, "missing", null), Is.Null);
    }
}
