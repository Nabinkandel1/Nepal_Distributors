using Marketplace.Api.Services.Helper;
using NUnit.Framework;

namespace Marketplace.Api.Tests.Services;

public class ModuleToCommonTests
{
    [Test]
    public void Map_CompatibleProperties_CopyValues()
    {
        var target = new ModuleToCommon().Map<TestTarget>(new { Name = "Acme", Total = 10 });
        Assert.That(target.Name, Is.EqualTo("Acme"));
        Assert.That(target.Total, Is.EqualTo(10));
    }

    [Test]
    public void Map_NullOrIncompatibleValues_AreHandled()
    {
        var mapper = new ModuleToCommon();
        Assert.That(mapper.Map<TestTarget>(null!), Is.Null);
        var target = mapper.Map<TestTarget>(new { Name = 123, Total = "10" });
        Assert.That(target.Name, Is.Empty);
        Assert.That(target.Total, Is.EqualTo(0));
    }

    private sealed class TestTarget
    {
        public string Name { get; set; } = string.Empty;
        public int Total { get; set; }
    }
}
