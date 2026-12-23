using Marketplace.Api.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;

namespace Marketplace.Api.Tests.Controllers
{
    public class CompanyFileControllerTests
    {
        private readonly CompanyFileController _controller;

        public CompanyFileControllerTests()
        {
            _controller = new CompanyFileController();
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };
        }

        [Test]
        public void GetFile_ReturnsNotFound_WhenFileDoesNotExist()
        {
            var result = _controller.GetFile("nonexistent_file_xyz_12345.jpg");
            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public void GetFile_ReturnsNotFound_WhenFileDoesNotExistWithCustomPath()
        {
            var result = _controller.GetFile("ghost.pdf", "SomeNonexistentFolder");
            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public void GetFile_ReturnsPhysicalFile_WhenFileExists()
        {
            var tempDir = Path.Combine(Directory.GetCurrentDirectory(), "UploadedImages");
            Directory.CreateDirectory(tempDir);
            var fileName = $"test_{Guid.NewGuid()}.png";
            var filePath = Path.Combine(tempDir, fileName);
            File.WriteAllBytes(filePath, new byte[] { 1, 2, 3 });

            try
            {
                var result = _controller.GetFile(fileName);
                var physical = result as PhysicalFileResult;
                Assert.That(physical, Is.Not.Null);
                Assert.That(physical!.ContentType, Is.EqualTo("image/png"));
            }
            finally
            {
                File.Delete(filePath);
            }
        }

        [Test]
        public void GetFile_ReturnsPdf_WhenPdfFileExists()
        {
            var tempDir = Path.Combine(Directory.GetCurrentDirectory(), "UploadedImages");
            Directory.CreateDirectory(tempDir);
            var fileName = $"test_{Guid.NewGuid()}.pdf";
            var filePath = Path.Combine(tempDir, fileName);
            File.WriteAllBytes(filePath, new byte[] { 0x25, 0x50, 0x44, 0x46 });

            try
            {
                var result = _controller.GetFile(fileName);
                var physical = result as PhysicalFileResult;
                Assert.That(physical, Is.Not.Null);
                Assert.That(physical!.ContentType, Is.EqualTo("application/pdf"));
            }
            finally
            {
                File.Delete(filePath);
            }
        }
    }
}

