using Marketpalce.Repository.Repositories.StaticValueReop;
using Marketplace.Api.Controllers;
using Marketplace.Api.Models;
using Marketplace.Model.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;
using NUnit.Framework;

namespace Marketplace.Api.Tests.Controllers
{
    public class StaticValueControllerTests
    {
        private readonly Mock<IStaticValueRepository> _repoMock;
        private readonly StaticValueController _controller;

        public StaticValueControllerTests()
        {
            _repoMock = new Mock<IStaticValueRepository>();
            _controller = new StaticValueController(_repoMock.Object);
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(
                        new[] { new Claim(ClaimTypes.Role, "sadmin") },
                        "TestAuth"))
                }
            };
        }

        [Test]
        public async Task CreateCatalog_ReturnsBadRequest_WhenModelNull()
        {
            var result = await _controller.CreateCatalog(null!);
            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task CreateCatalog_ReturnsBadRequest_WhenCatalogNameEmpty()
        {
            var model = new StaticValueCatalogModel { CatalogName = "" };
            var result = await _controller.CreateCatalog(model);
            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task CreateCatalog_ReturnsCreatedAtAction_WhenSuccess()
        {
            var model = new StaticValueCatalogModel { CatalogName = "TestCatalog" };
            _repoMock.Setup(r => r.CreateCatalogAsync(It.IsAny<StaticValueCatalog>())).ReturnsAsync(5L);

            var result = await _controller.CreateCatalog(model);
            Assert.That(result, Is.InstanceOf<CreatedAtActionResult>());
        }

        [Test]
        public async Task CreateCatalog_ReturnsConflict_WhenFails()
        {
            var model = new StaticValueCatalogModel { CatalogName = "Existing" };
            _repoMock.Setup(r => r.CreateCatalogAsync(It.IsAny<StaticValueCatalog>())).ReturnsAsync(0L);

            var result = await _controller.CreateCatalog(model);
            Assert.That(result, Is.InstanceOf<ConflictObjectResult>());
        }

        [Test]
        public async Task GetCatalog_ReturnsNotFound_WhenNotExists()
        {
            _repoMock.Setup(r => r.GetCatalogAsync(99)).ReturnsAsync((StaticValueCatalog?)null);
            var result = await _controller.GetCatalog(99);
            Assert.That(result.Result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task GetCatalog_ReturnsOk_WhenFound()
        {
            var catalog = new StaticValueCatalog { CatalogId = 1, CatalogName = "Colors" };
            _repoMock.Setup(r => r.GetCatalogAsync(1)).ReturnsAsync(catalog);

            var result = await _controller.GetCatalog(1);
            var ok = result.Result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            Assert.That(ok!.Value, Is.EqualTo(catalog));
        }

        [Test]
        public async Task GetAllCatalog_ReturnsOk_WithList()
        {
            var catalogs = new List<StaticValueCatalog> { new StaticValueCatalog { CatalogId = 1 } };
            _repoMock.Setup(r => r.ListAllCatalogAsync()).ReturnsAsync(catalogs);

            var result = await _controller.GetAllCatalog();
            var ok = result.Result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            Assert.That(ok!.Value, Is.Not.Null);
        }

        [Test]
        public async Task DeleteCatalog_ReturnsNoContent_WhenSucceeds()
        {
            _repoMock.Setup(r => r.DeleteCatalogAsync(1)).ReturnsAsync(true);
            var result = await _controller.DeleteCatalog(1);
            Assert.That(result, Is.InstanceOf<NoContentResult>());
        }

        [Test]
        public async Task DeleteCatalog_ReturnsNotFound_WhenFails()
        {
            _repoMock.Setup(r => r.DeleteCatalogAsync(99)).ReturnsAsync(false);
            var result = await _controller.DeleteCatalog(99);
            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task UpdateCatalog_ReturnsBadRequest_WhenNull()
        {
            var result = await _controller.UpdateCatalog(null!);
            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task UpdateCatalog_ReturnsNoContent_WhenSucceeds()
        {
            var catalog = new StaticValueCatalog { CatalogId = 1, CatalogName = "Updated" };
            _repoMock.Setup(r => r.UpdateCatalogAsync(catalog)).ReturnsAsync(true);
            var result = await _controller.UpdateCatalog(catalog);
            Assert.That(result, Is.InstanceOf<NoContentResult>());
        }

        [Test]
        public async Task UpdateCatalog_ReturnsNotFound_WhenFails()
        {
            var catalog = new StaticValueCatalog { CatalogId = 99, CatalogName = "Ghost" };
            _repoMock.Setup(r => r.UpdateCatalogAsync(catalog)).ReturnsAsync(false);
            var result = await _controller.UpdateCatalog(catalog);
            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task DeleteStaticValue_ReturnsNoContent_WhenSucceeds()
        {
            _repoMock.Setup(r => r.DeleteAsync("key1")).ReturnsAsync(true);
            var result = await _controller.DeleteStaticValue("key1");
            Assert.That(result, Is.InstanceOf<NoContentResult>());
        }

        [Test]
        public async Task DeleteStaticValue_ReturnsNotFound_WhenFails()
        {
            _repoMock.Setup(r => r.DeleteAsync("unknown")).ReturnsAsync(false);
            var result = await _controller.DeleteStaticValue("unknown");
            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task Create_ReturnsBadRequest_WhenNull()
        {
            var result = await _controller.Create(null!);
            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task Create_ReturnsBadRequest_WhenKeyEmpty()
        {
            var model = new StaticValueModel { StaticValueKey = "" };
            var result = await _controller.Create(model);
            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }
    }
}

