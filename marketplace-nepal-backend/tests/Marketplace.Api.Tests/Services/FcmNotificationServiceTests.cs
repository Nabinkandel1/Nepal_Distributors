using Marketplace.Api.Services.FcmNotificationService;
using NUnit.Framework;

namespace Marketplace.Api.Tests.Services;

public class FcmNotificationServiceTests
{
    [Test]
    public void SendToUserAsync_WithoutFirebaseInitialization_ThrowsNullReferenceException()
    {
        var service = new FcmNotificationService();
        Assert.ThrowsAsync<NullReferenceException>(async () => await service.SendToUserAsync("token", "Title", "Body"));
    }

    [Test]
    public void SendNewMessageNotificationAsync_WithoutFirebaseInitialization_ThrowsNullReferenceException()
    {
        var service = new FcmNotificationService();
        Assert.ThrowsAsync<NullReferenceException>(async () => await service.SendNewMessageNotificationAsync("token", "Sender", "Hello"));
    }

    [Test]
    public void SendOrderNotificationAsync_WithoutFirebaseInitialization_ThrowsNullReferenceException()
    {
        var service = new FcmNotificationService();
        Assert.ThrowsAsync<NullReferenceException>(async () => await service.SendOrderNotificationAsync("token", "1", "ORD-1"));
    }
}
