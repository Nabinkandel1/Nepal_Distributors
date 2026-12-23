using Marketpalce.Repository.Repositories.ProductRepo;
using Marketplace.Api.Controllers;
using Marketplace.Model.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;

namespace Marketplace.Api.Tests.Controllers
{
    public class ImportControllerTests
    {
        private readonly Mock<IProductRepository> _productRepoMock;
        private readonly Mock<ILogger<ImportController>> _loggerMock;
        private readonly Mock<IServiceScopeFactory> _scopeFactoryMock;
        private readonly Mock<IWebHostEnvironment> _envMock;
        private readonly ImportController _controller;

        public ImportControllerTests()
        {
            _productRepoMock = new Mock<IProductRepository>();
            _loggerMock = new Mock<ILogger<ImportController>>();
            _scopeFactoryMock = new Mock<IServiceScopeFactory>();
            _envMock = new Mock<IWebHostEnvironment>();

            _controller = new ImportController(
                _productRepoMock.Object,
                _loggerMock.Object,
                _scopeFactoryMock.Object,
                _envMock.Object);

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };
        }

        [Test]
        public async Task ImportProducts_ReturnsBadRequest_WhenFileNull()
        {
            var request = new ImportController.ImportProductsRequest { File = null! };
            var result = await _controller.ImportProducts(request);
            var bad = result as BadRequestObjectResult;
            Assert.That(bad, Is.Not.Null);
            Assert.That(bad!.Value, Is.Not.Null);
        }

        [Test]
        public async Task ImportProducts_ReturnsBadRequest_WhenFileEmpty()
        {
            var fileMock = new Mock<IFormFile>();
            fileMock.Setup(f => f.Length).Returns(0);
            fileMock.Setup(f => f.FileName).Returns("empty.csv");

            var request = new ImportController.ImportProductsRequest { File = fileMock.Object };
            var result = await _controller.ImportProducts(request);
            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task ImportProducts_ReturnsBadRequest_WhenInvalidExtension()
        {
            var content = System.Text.Encoding.UTF8.GetBytes("some content");
            var fileMock = new Mock<IFormFile>();
            fileMock.Setup(f => f.Length).Returns(content.Length);
            fileMock.Setup(f => f.FileName).Returns("file.txt");
            fileMock.Setup(f => f.CopyToAsync(It.IsAny<Stream>(), default)).Returns(Task.CompletedTask);

            var request = new ImportController.ImportProductsRequest { File = fileMock.Object };
            var result = await _controller.ImportProducts(request);
            var bad = result as BadRequestObjectResult;
            Assert.That(bad, Is.Not.Null);
            Assert.That(bad!.Value, Is.Not.Null);
        }

        [Test]
        public void GetJobStatus_ReturnsNotFound_ForUnknownJobId()
        {
            var unknownId = Guid.NewGuid();
            var result = _controller.GetJobStatus(unknownId);
            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
        }
    }
}

