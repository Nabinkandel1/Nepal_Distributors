using Marketpalce.Repository.Repositories.OrderRepo;
using Marketplace.Api.Services.FcmNotificationService;
using Marketplace.Api.Services.Order;
using Marketplace.Model.Models;
using Moq;
using NUnit.Framework;

namespace Marketplace.Api.Tests.Services;

public class OrderServiceTests
{
    [Test]
    public void CreateOrderAsync_NegativeGrandTotal_ThrowsArgumentException()
    {
        var service = new OrderService(Mock.Of<IOrderRepository>(), Mock.Of<IFcmNotificationService>());
        Assert.ThrowsAsync<ArgumentException>(async () => await service.CreateOrderAsync(new OrderRequestDto { GrandTotal = -1 }));
    }

    [Test]
    public async Task CreateOrderAsync_ProcessingOrder_SendsNotifications()
    {
        var repo = new Mock<IOrderRepository>();
        repo.Setup(x => x.CreateOrderAsync(It.IsAny<OrderRequestDto>())).ReturnsAsync(42);
        repo.Setup(x => x.GetFcmRecipientsForOrderCategoriesAsync(42)).ReturnsAsync(new[] { new FcmRecipientDto { UserId = 5, CompanyId = 7, FmcToken = "token" } });
        repo.Setup(x => x.InsertNotificationLogAsync(5, 7, "pn", "token", "p")).ReturnsAsync(99);
        var fcm = new Mock<IFcmNotificationService>();
        fcm.Setup(x => x.SendOrderNotificationAsync("token", "42", "ORD-100")).ReturnsAsync("sent");
        var service = new OrderService(repo.Object, fcm.Object);

        Assert.That(await service.CreateOrderAsync(new OrderRequestDto { OrderNumber = "ORD-100", GrandTotal = 100, Status = "processing" }), Is.EqualTo(42));
        fcm.Verify(x => x.SendOrderNotificationAsync("token", "42", "ORD-100"), Times.Once);
        repo.Verify(x => x.UpdateNotificationLogStatusAsync(99, "s"), Times.Once);
    }

    [Test]
    public async Task CreateOrderAsync_PreventNotification_SkipsFcm()
    {
        var repo = new Mock<IOrderRepository>();
        repo.Setup(x => x.CreateOrderAsync(It.IsAny<OrderRequestDto>())).ReturnsAsync(42);
        var fcm = new Mock<IFcmNotificationService>();
        var service = new OrderService(repo.Object, fcm.Object);

        await service.CreateOrderAsync(new OrderRequestDto { Status = "processing", PreventNotification = true });

        repo.Verify(x => x.GetFcmRecipientsForOrderCategoriesAsync(It.IsAny<long>()), Times.Never);
    }

    [Test]
    public async Task AllDelegatedMethods_ReturnRepositoryResults()
    {
        var repo = new Mock<IOrderRepository>();
        var fcm = new Mock<IFcmNotificationService>();
        repo.Setup(x => x.GetOrdersAsync(2, 3, "processing", null, null)).ReturnsAsync(new[] { new OrderModel { Id = 1 } });
        repo.Setup(x => x.GetOrderDetailsAsync(1)).ReturnsAsync(new OrderDetailsDto { Order = new OrderModel { Id = 1 } });
        repo.Setup(x => x.UpdateOrderAsync(1, It.IsAny<OrderRequestDto>())).ReturnsAsync(11);
        repo.Setup(x => x.DeleteOrderAsync(1)).ReturnsAsync(12);
        repo.Setup(x => x.GetSellerRequestsAsync(3)).ReturnsAsync(new[] { new QuotationRequestItemDto { OrderId = 1 } });
        repo.Setup(x => x.SubmitQuoteAsync(It.IsAny<SubmitQuoteRequest>())).ReturnsAsync(13);
        repo.Setup(x => x.SubmitBulkQuoteAsync(It.IsAny<SubmitBulkQuoteRequest>())).ReturnsAsync(true);
        repo.Setup(x => x.GetSentQuotationsAsync(3)).ReturnsAsync(new[] { new SentQuotationDto { QuoteId = 10 } });
        repo.Setup(x => x.GetBuyerQuotationsAsync(2)).ReturnsAsync(new BuyerQuotationDashboardDto());
        repo.Setup(x => x.ApproveQuoteAsync(10, 2)).ReturnsAsync((object)new { Success = true });
        repo.Setup(x => x.RejectQuoteAsync(10)).ReturnsAsync((object)new { Success = true });
        repo.Setup(x => x.GetSellerConfirmedOrdersAsync(3)).ReturnsAsync(new[] { new SellerConfirmedOrderDto { OrderId = 1 } });
        repo.Setup(x => x.UpdateOrderStatusTrackAsync(1, "shipped")).ReturnsAsync(true);
        var service = new OrderService(repo.Object, fcm.Object);

        Assert.That((await service.GetAllOrdersAsync(2, 3, "processing")).First().Id, Is.EqualTo(1));
        Assert.That((await service.GetOrderByIdAsync(1)).Order!.Id, Is.EqualTo(1));
        Assert.That(await service.UpdateOrderAsync(1, new OrderRequestDto()), Is.EqualTo(11));
        Assert.That(await service.DeleteOrderAsync(1), Is.EqualTo(12));
        Assert.That((await service.GetSellerRequestsAsync(3)).First().OrderId, Is.EqualTo(1));
        Assert.That(await service.SubmitQuoteAsync(new SubmitQuoteRequest()), Is.EqualTo(13));
        Assert.That(await service.SubmitBulkQuoteAsync(new SubmitBulkQuoteRequest()), Is.True);
        Assert.That((await service.GetSentQuotationsAsync(3)).First().QuoteId, Is.EqualTo(10));
        Assert.That(await service.GetBuyerQuotationsAsync(2), Is.Not.Null);
        Assert.That(await service.ApproveQuoteAsync(10, 2), Is.Not.Null);
        Assert.That(await service.RejectQuoteAsync(10), Is.Not.Null);
        Assert.That((await service.GetSellerConfirmedOrdersAsync(3)).First().OrderId, Is.EqualTo(1));
        Assert.That(await service.UpdateOrderStatusTrackAsync(1, "shipped"), Is.True);
    }

    [Test]
    public async Task UpdateOrderStatusTrackAsync_Processing_ReleasesNotifications()
    {
        var repo = new Mock<IOrderRepository>();
        repo.Setup(x => x.UpdateOrderStatusTrackAsync(1, "processing")).ReturnsAsync(true);
        repo.Setup(x => x.GetOrderDetailsAsync(1)).ReturnsAsync(new OrderDetailsDto { Order = new OrderModel { Id = 1, OrderNumber = "ORD-200" } });
        repo.Setup(x => x.GetFcmRecipientsForOrderCategoriesAsync(1)).ReturnsAsync(Array.Empty<FcmRecipientDto>());
        var service = new OrderService(repo.Object, Mock.Of<IFcmNotificationService>());

        Assert.That(await service.UpdateOrderStatusTrackAsync(1, "processing"), Is.True);
        repo.Verify(x => x.GetFcmRecipientsForOrderCategoriesAsync(1), Times.Once);
    }
}
