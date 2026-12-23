using Marketpalce.Repository.Repositories.ComponyRepo;
using Marketpalce.Repository.Repositories.StaticValueReop;
using Marketpalce.Repository.Repositories.UserReop;
using Marketplace.Api.Controllers;
using Marketplace.Api.Models;
using Marketplace.Api.Services.EmailService;
using Marketplace.Api.Services.FacebookToken;
using Marketplace.Api.Services.GoogleTokenVerifier;
using Marketplace.Api.Services.Hassing;
using Marketplace.Model.Models;
using Marketplace.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using System.Data;
using NUnit.Framework;

namespace Marketplace.Api.Tests.Controllers
{
    public class AuthControllerTests
    {
        private readonly Mock<IWebHostEnvironment> _envMock;
        private readonly Mock<IUserRepository> _usersMock;
        private readonly Mock<ICompanyRepository> _companiesMock;
        private readonly Mock<IPasswordHasher<MarketplaceUser>> _hasherMock;
        private readonly Mock<IJwtService> _jwtMock;
        private readonly Mock<IGoogleTokenVerifier> _googleMock;
        private readonly Mock<IFacebookTokenVerifier> _facebookMock;
        private readonly Mock<IDbConnection> _dbMock;
        private readonly Mock<IEmailService> _emailMock;
        private readonly Mock<IStaticValueRepository> _staticValueRepoMock;
        private readonly Mock<IConfiguration> _configMock;
        private readonly AuthController _controller;

        public AuthControllerTests()
        {
            _envMock = new Mock<IWebHostEnvironment>();
            _usersMock = new Mock<IUserRepository>();
            _companiesMock = new Mock<ICompanyRepository>();
            _hasherMock = new Mock<IPasswordHasher<MarketplaceUser>>();
            _jwtMock = new Mock<IJwtService>();
            _googleMock = new Mock<IGoogleTokenVerifier>();
            _facebookMock = new Mock<IFacebookTokenVerifier>();
            _dbMock = new Mock<IDbConnection>();
            _emailMock = new Mock<IEmailService>();
            _staticValueRepoMock = new Mock<IStaticValueRepository>();
            _configMock = new Mock<IConfiguration>();

            _dbMock.Setup(d => d.State).Returns(ConnectionState.Open);

            _controller = new AuthController(
                _envMock.Object,
                _usersMock.Object,
                _companiesMock.Object,
                _hasherMock.Object,
                _jwtMock.Object,
                _googleMock.Object,
                _facebookMock.Object,
                _dbMock.Object,
                _emailMock.Object,
                _staticValueRepoMock.Object,
                _configMock.Object);

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };
        }

        [Test]
        public async Task RegisterOTPValidate_ReturnsBadRequest_WhenEmailNull()
        {
            var result = await _controller.RegisterOTPValidate(null!, "123456");
            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task RegisterOTPValidate_ReturnsBadRequest_WhenOtpNull()
        {
            var result = await _controller.RegisterOTPValidate("user@test.com", null!);
            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task RegisterOTPValidate_ReturnsBadRequest_WhenBothEmpty()
        {
            var result = await _controller.RegisterOTPValidate("", "");
            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task RegisterOTPValidate_ReturnsUnauthorized_WhenOtpInvalid()
        {
            _usersMock.Setup(u => u.CheckOtpAUth("user@test.com", "WRONG1")).ReturnsAsync(false);
            var result = await _controller.RegisterOTPValidate("user@test.com", "WRONG1");
            Assert.That(result, Is.InstanceOf<UnauthorizedObjectResult>());
        }

        [Test]
        public async Task RegisterOTPValidate_ReturnsOk_WhenOtpValid()
        {
            _usersMock.Setup(u => u.CheckOtpAUth("user@test.com", "ABC123")).ReturnsAsync(true);
            var result = await _controller.RegisterOTPValidate("user@test.com", "ABC123");
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public async Task Login_ReturnsBadRequest_WhenRequestNull()
        {
            var result = await _controller.Login(null!);
            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task Login_ReturnsUnauthorized_WhenEmailEmpty()
        {
            var req = new LoginRequest { Email = "", Password = "somepass" };
            var result = await _controller.Login(req);
            Assert.That(result, Is.InstanceOf<UnauthorizedObjectResult>());
        }

        [Test]
        public async Task Login_ReturnsUnauthorized_WhenUserNotFound()
        {
            var req = new LoginRequest { Email = "unknown@test.com", Password = "pass" };
            _usersMock.Setup(u => u.GetByEmailAsync("unknown@test.com", null, null)).ReturnsAsync((MarketplaceUser?)null);
            var result = await _controller.Login(req);
            Assert.That(result, Is.InstanceOf<UnauthorizedObjectResult>());
        }

        [Test]
        public async Task RequestLoginOTP_ReturnsConflict_WhenEmailNotExist()
        {
            _usersMock.Setup(u => u.GetByEmailAsync("nobody@test.com", null, null)).ReturnsAsync((MarketplaceUser?)null);
            var result = await _controller.RequestLoginOTP("nobody@test.com");
            Assert.That(result, Is.InstanceOf<ConflictObjectResult>());
        }
    }
}

