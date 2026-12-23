using Marketplace.Api.Controllers;
using Marketplace.Api.Models;
using Marketplace.Api.Services.Order;
using Marketplace.Model.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;

namespace Marketplace.Api.Tests.Controllers
{
    public class OrdersControllerTests
    {
        private readonly Mock<IOrderService> _orderServiceMock;
        private readonly OrdersController _controller;

        public OrdersControllerTests()
        {
            _orderServiceMock = new Mock<IOrderService>();
            _controller = new OrdersController(_orderServiceMock.Object);
        }

        [Test]
        public async Task Get_ReturnsOk_WithOrderList()
        {
            var orders = new List<OrderModel> { new OrderModel { Id = 1 }, new OrderModel { Id = 2 } };
            _orderServiceMock.Setup(s => s.GetAllOrdersAsync(null, null, null)).ReturnsAsync(orders);

            var result = await _controller.Get(null, null, null);
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            Assert.That(ok!.Value, Is.EqualTo(orders));
        }

        [Test]
        public async Task Get_Returns500_WhenServiceThrows()
        {
            _orderServiceMock.Setup(s => s.GetAllOrdersAsync(null, null, null)).ThrowsAsync(new Exception("DB error"));

            var result = await _controller.Get(null, null, null);
            var status = result as ObjectResult;
            Assert.That(status, Is.Not.Null);
            Assert.That(status!.StatusCode, Is.EqualTo(500));
        }

        [Test]
        public async Task GetWithDetails_ReturnsNotFound_WhenOrderNull()
        {
            _orderServiceMock.Setup(s => s.GetOrderByIdAsync(99)).ReturnsAsync(new OrderDetailsDto { Order = null });
            var result = await _controller.GetWithDetails(99);
            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task GetWithDetails_ReturnsOk_WhenOrderFound()
        {
            var detail = new OrderDetailsDto { Order = new OrderModel { Id = 5 } };
            _orderServiceMock.Setup(s => s.GetOrderByIdAsync(5)).ReturnsAsync(detail);

            var result = await _controller.GetWithDetails(5);
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            Assert.That(ok!.Value, Is.EqualTo(detail));
        }

        [Test]
        public async Task Create_ReturnsCreatedAtAction()
        {
            var req = new OrderRequestDto();
            _orderServiceMock.Setup(s => s.CreateOrderAsync(req)).ReturnsAsync(10L);

            var result = await _controller.Create(req);
            var created = result as CreatedAtActionResult;
            Assert.That(created, Is.Not.Null);
            Assert.That(created!.ActionName, Is.EqualTo(nameof(OrdersController.GetWithDetails)));
        }

        [Test]
        public async Task Delete_ReturnsOk()
        {
            _orderServiceMock.Setup(s => s.DeleteOrderAsync(3)).ReturnsAsync(3L);
            var result = await _controller.Delete(3);
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public async Task SubmitBulkQuote_ReturnsBadRequest_WhenRequestNull()
        {
            var result = await _controller.SubmitBulkQuote(null!);
            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task SubmitBulkQuote_ReturnsBadRequest_WhenItemsEmpty()
        {
            var req = new SubmitBulkQuoteRequest { Items = new List<BulkQuoteItemDto>() };
            var result = await _controller.SubmitBulkQuote(req);
            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task SubmitBulkQuote_ReturnsOk_WhenItemsProvided()
        {
            var req = new SubmitBulkQuoteRequest
            {
                Items = new List<BulkQuoteItemDto> { new BulkQuoteItemDto() }
            };
            _orderServiceMock.Setup(s => s.SubmitBulkQuoteAsync(req)).ReturnsAsync(true);

            var result = await _controller.SubmitBulkQuote(req);
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public async Task UpdateOrderStatus_ReturnsBadRequest_WhenStatusEmpty()
        {
            var result = await _controller.UpdateOrderStatus(1, "   ");
            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task UpdateOrderStatus_ReturnsOk_WhenStatusValid()
        {
            _orderServiceMock.Setup(s => s.UpdateOrderStatusTrackAsync(1, "Shipped")).ReturnsAsync(true);
            var result = await _controller.UpdateOrderStatus(1, "Shipped");
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public async Task GetSellerRequests_ReturnsOk()
        {
            _orderServiceMock.Setup(s => s.GetSellerRequestsAsync(7)).ReturnsAsync(new List<QuotationRequestItemDto>());
            var result = await _controller.GetSellerRequests(7);
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public async Task GetSentQuotations_ReturnsOk()
        {
            _orderServiceMock.Setup(s => s.GetSentQuotationsAsync(2)).ReturnsAsync(new List<SentQuotationDto>());
            var result = await _controller.GetSentQuotations(2);
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public async Task GetBuyerDashboard_ReturnsOk()
        {
            _orderServiceMock.Setup(s => s.GetBuyerQuotationsAsync(3)).ReturnsAsync(new BuyerQuotationDashboardDto());
            var result = await _controller.GetBuyerDashboard(3);
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }
    }
}

