using Marketpalce.Repository.Repositories.FeedbackRepo;
using Marketplace.Api.Services.FeedbackService;
using Marketplace.Model.Models;
using Moq;
using NUnit.Framework;

namespace Marketplace.Api.Tests.Services;

public class FeedbackServiceTests
{
    [Test]
    public async Task AllMethods_DelegateToRepository()
    {
        var repo = new Mock<IFeedbackRepository>();
        repo.Setup(x => x.CreateAsync(It.IsAny<Feedback>())).ReturnsAsync(7);
        repo.Setup(x => x.GetAllAsync()).ReturnsAsync(new[] { new Feedback { Id = 7, Subject = "Issue" } });
        repo.Setup(x => x.GetByIdAsync(7)).ReturnsAsync(new Feedback { Id = 7, Subject = "Issue" });
        repo.Setup(x => x.GetCategoriesAsync()).ReturnsAsync(new[] { new StaticValue { StaticValueKey = "Bug" } });
        var service = new FeedbackService(repo.Object);

        Assert.That(await service.CreateFeedbackAsync(new Feedback()), Is.EqualTo(7));
        Assert.That((await service.GetAllFeedbacksAsync()).First().Subject, Is.EqualTo("Issue"));
        Assert.That((await service.GetFeedbackByIdAsync(7)).Subject, Is.EqualTo("Issue"));
        Assert.That((await service.GetCategoriesAsync()).First().StaticValueKey, Is.EqualTo("Bug"));
    }
}
