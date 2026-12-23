using Marketplace.Api.Controllers;
using Marketplace.Api.Services.Company;
using Marketplace.Model.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;

namespace Marketplace.Api.Tests.Controllers
{
    public class PublicCompanyTypeControllerTests
    {
        private readonly Mock<ICompanyTypeService> _companyServiceMock;
        private readonly PublicCompanyTypeController _controller;

        public PublicCompanyTypeControllerTests()
        {
            _companyServiceMock = new Mock<ICompanyTypeService>();
            _controller = new PublicCompanyTypeController(_companyServiceMock.Object);
        }

        [Test]
        public async Task GetCatalogTypes_ReturnsJsonResult_WithTypes()
        {
            var types = new List<StaticValue>
            {
                new StaticValue { StaticId = 1, StaticValueKey = "Importer", StaticData = "Importer" },
                new StaticValue { StaticId = 2, StaticValueKey = "Manufacturer", StaticData = "Manufacturer" }
            };
            _companyServiceMock.Setup(s => s.GetCompanyTypesAsync()).ReturnsAsync(types);

            var result = await _controller.GetCatalogTypes();
            var json = result as JsonResult;
            Assert.That(json, Is.Not.Null);
            Assert.That(json!.Value, Is.EqualTo(types));
        }

        [Test]
        public async Task GetCatalogTypes_ReturnsEmptyList_WhenNoTypes()
        {
            _companyServiceMock.Setup(s => s.GetCompanyTypesAsync()).ReturnsAsync(new List<StaticValue>());

            var result = await _controller.GetCatalogTypes();
            var json = result as JsonResult;
            Assert.That(json, Is.Not.Null);
            var list = json!.Value as IEnumerable<StaticValue>;
            Assert.That(list, Is.Not.Null);
            Assert.That(list!, Is.Empty);
        }
    }
}

