using Marketpalce.Repository.Repositories.UserReop;
using Marketplace.Api.Services.FcmNotificationService;
using Marketplace.Api.Services.Helper;
using Moq;
using NUnit.Framework;

namespace Marketplace.Api.Tests.Services;

public class ChatServiceTests
{
    [Test]
    public async Task SendMessageAsync_WithReceiverToken_SendsNotification()
    {
        var repo = new Mock<IUserRepository>();
        repo.Setup(x => x.GetTokenByUserIdAsync(5)).ReturnsAsync("receiver-token");
        var fcm = new Mock<IFcmNotificationService>();
        fcm.Setup(x => x.SendNewMessageNotificationAsync("receiver-token", "User 10", "Hello")).ReturnsAsync("sent");

        await new ChatService(fcm.Object, repo.Object).SendMessageAsync(10, 5, "Hello");

        fcm.Verify(x => x.SendNewMessageNotificationAsync("receiver-token", "User 10", "Hello"), Times.Once);
    }

    [Test]
    public async Task SendMessageAsync_NoReceiverToken_DoesNotNotify()
    {
        var repo = new Mock<IUserRepository>();
        repo.Setup(x => x.GetTokenByUserIdAsync(5)).ReturnsAsync((string?)null);
        var fcm = new Mock<IFcmNotificationService>();
        await new ChatService(fcm.Object, repo.Object).SendMessageAsync(10, 5, "Hello");
        fcm.Verify(x => x.SendNewMessageNotificationAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Test]
    public async Task SendMessageAsync_LongMessage_TruncatesPreview()
    {
        var repo = new Mock<IUserRepository>();
        repo.Setup(x => x.GetTokenByUserIdAsync(5)).ReturnsAsync("token");
        var fcm = new Mock<IFcmNotificationService>();
        await new ChatService(fcm.Object, repo.Object).SendMessageAsync(10, 5, new string('x', 51));
        fcm.Verify(x => x.SendNewMessageNotificationAsync("token", "User 10", new string('x', 50) + "..."), Times.Once);
    }
}
