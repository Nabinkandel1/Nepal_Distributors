using Marketpalce.Repository.Repositories.ComponyRepo;
using Marketplace.Api.Controllers;
using Marketplace.Api.Services.Company;
using Marketplace.Api.Services.EmailService;
using Marketplace.Model.Models;
using Marketplace.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;

namespace Marketplace.Api.Tests.Controllers
{
    public class CompaniesControllerTests
    {
        private readonly Mock<ICompanyRepository> _companiesMock;
        private readonly Mock<ICompanyTypeService> _companyTypeServiceMock;
        private readonly Mock<IEmailService> _emailServiceMock;
        private readonly CompaniesController _controller;

        public CompaniesControllerTests()
        {
            _companiesMock = new Mock<ICompanyRepository>();
            _companyTypeServiceMock = new Mock<ICompanyTypeService>();
            _emailServiceMock = new Mock<IEmailService>();

            _controller = new CompaniesController(
                _companiesMock.Object,
                _companyTypeServiceMock.Object,
                _emailServiceMock.Object);

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext
                {
                    User = new System.Security.Claims.ClaimsPrincipal(
                        new System.Security.Claims.ClaimsIdentity(
                            new[]
                            {
                                new System.Security.Claims.Claim("company_id", "1"),
                                new System.Security.Claims.Claim("company_Name", "Acme"),
                            }, "TestAuth"))
                }
            };
        }

        [Test]
        public async Task GetById_ReturnsNotFound_WhenCompanyNull()
        {
            _companiesMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Company?)null);
            var result = await _controller.GetById(99);
            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task GetById_ReturnsOk_WhenCompanyFound()
        {
            var company = new Company { Componeyid = "1", Name = "Acme" };
            _companiesMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(company);

            var result = await _controller.GetById(1);
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            Assert.That(ok!.Value, Is.EqualTo(company));
        }

        [Test]
        public async Task List_ReturnsOk_WithCompanies()
        {
            var companies = new List<Company> { new Company { Componeyid = "1" } };
            _companiesMock.Setup(r => r.ListAsync(1, 50)).ReturnsAsync(companies);

            var result = await _controller.List(1, 50);
            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            Assert.That(ok!.Value, Is.EqualTo(companies));
        }

        [Test]
        public async Task ApproveCompany_ReturnsBadRequest_WhenRequestNull()
        {
            var result = await _controller.ApproveCompany(null!);
            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task ApproveCompany_ReturnsBadRequest_WhenCompanyIdZero()
        {
            var req = new ApproveCompanyRequest { CompanyId = 0, ApproveFg = "Y" };
            var result = await _controller.ApproveCompany(req);
            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task ApproveCompany_ReturnsOk_WhenSucceeds()
        {
            var req = new ApproveCompanyRequest { CompanyId = 5, ApproveFg = "N", RejectComment = "Missing docs" };
            _companiesMock.Setup(r => r.ApproveCompanyAsync(5, "N", "Missing docs")).ReturnsAsync((0, new List<string>()));

            var result = await _controller.ApproveCompany(req);
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public async Task GetSettings_ReturnsNotFound_WhenNull()
        {
            _companiesMock.Setup(r => r.GetNotificationSettingsAsync(1)).ReturnsAsync((CompanyNotificationSettingsDto?)null);
            var result = await _controller.GetSettings(1);
            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task GetSettings_ReturnsOk_WhenFound()
        {
            var dto = new CompanyNotificationSettingsDto();
            _companiesMock.Setup(r => r.GetNotificationSettingsAsync(1)).ReturnsAsync(dto);

            var result = await _controller.GetSettings(1);
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }
    }
}

