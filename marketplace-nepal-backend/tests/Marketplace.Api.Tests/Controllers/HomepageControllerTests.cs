using Marketplace.Api.Controllers;
using Moq;
using System.Data;
using NUnit.Framework;

namespace Marketplace.Api.Tests.Controllers
{
    public class HomepageControllerTests
    {
        [Test]
        public void Constructor_ThrowsArgumentNullException_WhenDbConnectionNull()
        {
            var ex = Assert.Throws<ArgumentNullException>(() => new HomepageController(null!));
            Assert.That(ex.ParamName, Is.EqualTo("db"));
        }

        [Test]
        public void Constructor_Succeeds_WhenDbConnectionProvided()
        {
            var dbMock = new Mock<IDbConnection>();
            var controller = new HomepageController(dbMock.Object);
            Assert.That(controller, Is.Not.Null);
        }

        [Test]
        public void Controller_IsNotNull_AfterConstruction()
        {
            var dbMock = new Mock<IDbConnection>();
            dbMock.Setup(d => d.State).Returns(ConnectionState.Open);
            var controller = new HomepageController(dbMock.Object);
            Assert.That(controller, Is.Not.Null);
        }
    }
}

