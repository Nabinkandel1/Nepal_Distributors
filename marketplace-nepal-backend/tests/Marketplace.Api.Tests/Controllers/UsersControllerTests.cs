using Marketpalce.Repository.Repositories.ComponyRepo;
using Marketpalce.Repository.Repositories.UserReop;
using Marketplace.Api.Controllers;
using Marketplace.Api.Services.FcmNotificationService;
using Marketplace.Model.Models;
using Marketplace.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Data;
using System.Security.Claims;
using NUnit.Framework;

namespace Marketplace.Api.Tests.Controllers
{
    public class UsersControllerTests
    {
        private readonly Mock<IUserRepository> _usersMock;
        private readonly Mock<ICompanyRepository> _companiesMock;
        private readonly Mock<IPasswordHasher<MarketplaceUser>> _hasherMock;
        private readonly Mock<IFcmNotificationService> _fcmMock;
        private readonly Mock<IDbConnection> _dbMock;
        private readonly UsersController _controller;

        public UsersControllerTests()
        {
            _usersMock = new Mock<IUserRepository>();
            _companiesMock = new Mock<ICompanyRepository>();
            _hasherMock = new Mock<IPasswordHasher<MarketplaceUser>>();
            _fcmMock = new Mock<IFcmNotificationService>();
            _dbMock = new Mock<IDbConnection>();

            _dbMock.Setup(d => d.State).Returns(ConnectionState.Open);

            _controller = new UsersController(
                _usersMock.Object,
                _companiesMock.Object,
                _hasherMock.Object,
                _fcmMock.Object,
                _dbMock.Object);

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(
                        new[]
                        {
                            new Claim("MyCustomClaim", "test-value"),
                            new Claim(ClaimTypes.Name, "admin@test.com"),
                        }, "TestAuth"))
                }
            };
        }

        [Test]
        public async Task GetById_ReturnsNotFound_WhenUserNull()
        {
            _usersMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((MarketplaceUser?)null);
            var result = await _controller.GetById(99);
            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task GetById_ReturnsOk_WhenUserFound()
        {
            var user = new MarketplaceUser { Id = 5, Email = "user@test.com" };
            _usersMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(user);

            var result = await _controller.GetById(5);
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            Assert.That(ok!.Value, Is.EqualTo(user));
        }

        [Test]
        public async Task Register_ReturnsBadRequest_WhenRequestNull()
        {
            var result = await _controller.Register(null!);
            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task Register_ReturnsBadRequest_WhenEmailMissing()
        {
            var req = new MarketplaceUser { Email = "", PasswordHash = "secret" };
            var result = await _controller.Register(req);
            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task Register_ReturnsBadRequest_WhenPasswordMissing()
        {
            var req = new MarketplaceUser { Email = "test@test.com", PasswordHash = "" };
            var result = await _controller.Register(req);
            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task Register_ReturnsConflict_WhenEmailAlreadyExists()
        {
            var req = new MarketplaceUser { Email = "existing@test.com", PasswordHash = "Password123!" };
            _usersMock.Setup(r => r.GetByEmailAsync("existing@test.com", null, null)).ReturnsAsync(new MarketplaceUser { Id = 1, Email = "existing@test.com" });

            var result = await _controller.Register(req);
            Assert.That(result, Is.InstanceOf<ConflictObjectResult>());
        }

        [Test]
        public async Task GetAllUser_ReturnsOk_WithList()
        {
            var users = new List<MarketplaceUser> { new MarketplaceUser { Id = 1 } };
            _usersMock.Setup(r => r.GetAllid(1)).ReturnsAsync(users);

            var result = await _controller.GetAllUser(1);
            Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public async Task GetAllUser_ReturnsEmptyList_WhenNullReturned()
        {
            _usersMock.Setup(r => r.GetAllid(99)).ReturnsAsync((List<MarketplaceUser>?)null);

            var result = await _controller.GetAllUser(99);
            var ok = result.Result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            var list = ok!.Value as IEnumerable<MarketplaceUser>;
            Assert.That(list, Is.Not.Null);
            Assert.That(list!, Is.Empty);
        }

        [Test]
        public async Task SendSync_ReturnsBadRequest_WhenTokenEmpty()
        {
            var result = await _controller.SendSync(string.Empty);
            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task SendSync_ReturnsOk_WhenTokenProvided()
        {
            _fcmMock.Setup(f => f.SendToUserAsync("token123", It.IsAny<string>(), It.IsAny<string>(), null)).ReturnsAsync("success");
            var result = await _controller.SendSync("token123");
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }
    }
}

