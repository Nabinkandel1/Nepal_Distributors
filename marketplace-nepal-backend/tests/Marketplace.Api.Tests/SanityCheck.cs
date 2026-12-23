using NUnit.Framework;

namespace Marketplace.Api.Tests
{
    public class SanityCheck
    {
        [Test]
        public void Test_AlwaysPasses()
        {
            Assert.That(true, Is.True);
        }
    }
}

