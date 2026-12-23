using Marketplace.Api.Controllers;
using Marketplace.Api.Services.FeedbackService;
using Marketplace.Model.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;

namespace Marketplace.Api.Tests.Controllers
{
    public class FeedbackControllerTests
    {
        private readonly Mock<IFeedbackService> _feedbackServiceMock;
        private readonly FeedbackController _controller;

        public FeedbackControllerTests()
        {
            _feedbackServiceMock = new Mock<IFeedbackService>();
            _controller = new FeedbackController(_feedbackServiceMock.Object);
        }

        [Test]
        public async Task SubmitFeedback_ReturnsBadRequest_WhenRequestNull()
        {
            var result = await _controller.SubmitFeedback(null!);
            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task SubmitFeedback_ReturnsOk_WhenNoScreenshot()
        {
            var request = new FeedbackSubmitRequest
            {
                UserId = 1,
                CompanyId = 2,
                Subject = "Test",
                Message = "Hello",
                Screenshot = null!
            };
            _feedbackServiceMock.Setup(s => s.CreateFeedbackAsync(It.IsAny<Feedback>())).ReturnsAsync(42L);

            var result = await _controller.SubmitFeedback(request);
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            Assert.That(ok!.Value, Is.Not.Null);
        }

        [Test]
        public async Task GetInboxFeedbacks_ReturnsOk_WithList()
        {
            var feedbacks = new List<Feedback> { new Feedback { Id = 1 } };
            _feedbackServiceMock.Setup(s => s.GetAllFeedbacksAsync()).ReturnsAsync(feedbacks);

            var result = await _controller.GetInboxFeedbacks();
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            Assert.That(ok!.Value, Is.EqualTo(feedbacks));
        }

        [Test]
        public async Task GetFeedbackDetails_ReturnsNotFound_WhenFeedbackNull()
        {
            _feedbackServiceMock.Setup(s => s.GetFeedbackByIdAsync(99)).ReturnsAsync((Feedback?)null);
            var result = await _controller.GetFeedbackDetails(99);
            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
        }

        [Test]
        public async Task GetFeedbackDetails_ReturnsOk_WhenFound()
        {
            var feedback = new Feedback { Id = 5 };
            _feedbackServiceMock.Setup(s => s.GetFeedbackByIdAsync(5)).ReturnsAsync(feedback);

            var result = await _controller.GetFeedbackDetails(5);
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            Assert.That(ok!.Value, Is.EqualTo(feedback));
        }

        [Test]
        public async Task GetCategories_ReturnsOk()
        {
            var categories = new List<StaticValue>
            {
                new StaticValue { StaticId = 1, StaticValueKey = "Bug" },
                new StaticValue { StaticId = 2, StaticValueKey = "Feature" }
            };
            _feedbackServiceMock.Setup(s => s.GetCategoriesAsync()).ReturnsAsync(categories);
            var result = await _controller.GetCategories();
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }
    }
}

