using Marketpalce.Repository.Repositories.ProductRepo;
using Marketplace.Api.Controllers;
using Marketplace.Model.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Data;
using System.Security.Claims;
using NUnit.Framework;

namespace Marketplace.Api.Tests.Controllers
{
    public class ProductControllerTests
    {
        private readonly Mock<IProductRepository> _repoMock;
        private readonly Mock<IDbConnection> _dbMock;
        private readonly ProductController _controller;

        public ProductControllerTests()
        {
            _repoMock = new Mock<IProductRepository>();
            _dbMock = new Mock<IDbConnection>();

            _controller = new ProductController(_repoMock.Object, _dbMock.Object);

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(
                        new[] { new Claim(ClaimTypes.Email, "admin@test.com") },
                        "TestAuth"))
                }
            };
        }

        [Test]
        public async Task AddReview_ReturnsOk_WhenResultPositive()
        {
            var review = new ProductReview { ProductId = 1, Rating = 5 };
            _repoMock.Setup(r => r.AddReviewAsync(review)).ReturnsAsync(1);

            var result = await _controller.AddReview(review);
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public async Task AddReview_ReturnsBadRequest_WhenResultZero()
        {
            var review = new ProductReview { ProductId = 1, Rating = 3 };
            _repoMock.Setup(r => r.AddReviewAsync(review)).ReturnsAsync(0);

            var result = await _controller.AddReview(review);
            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task Delete_ReturnsNotFound_WhenNotDeleted()
        {
            _repoMock.Setup(r => r.DeleteAsync(99)).ReturnsAsync(false);
            var result = await _controller.Delete(99);
            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task Delete_ReturnsNoContent_WhenDeleted()
        {
            _repoMock.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);
            var result = await _controller.Delete(1);
            Assert.That(result, Is.InstanceOf<NoContentResult>());
        }

        [Test]
        public async Task Get_ReturnsOk_WithPagedResult()
        {
            var paged = new PagedResult<ProductModel>
            {
                Data = new List<ProductModel>(),
                TotalCount = 0,
                PageNumber = 1,
                PageSize = 10
            };
            _repoMock.Setup(r => r.GetPaginatedAsync(1, 10, null, null, null, null, null, null, null)).ReturnsAsync(paged);

            var result = await _controller.Get(1, 10);
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public async Task GetCatagoryById_ReturnsNotFound_WhenNull()
        {
            _repoMock.Setup(r => r.GetCatagoryByIdAsync(99)).ReturnsAsync((CategoryDto?)null);
            var result = await _controller.GetCatagoryById(99);
            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task GetCatagoryById_ReturnsOk_WhenFound()
        {
            var cat = new CategoryDto { Id = 1, Name = "Electronics" };
            _repoMock.Setup(r => r.GetCatagoryByIdAsync(1)).ReturnsAsync(cat);

            var result = await _controller.GetCatagoryById(1);
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            Assert.That(ok!.Value, Is.EqualTo(cat));
        }

        [Test]
        public async Task GetAllCategory_ReturnsOk()
        {
            _repoMock.Setup(r => r.GetAllCategoryAsync()).ReturnsAsync(new List<CategoryDto>());
            var result = await _controller.GetAllCategory();
            Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        }
    }
}

