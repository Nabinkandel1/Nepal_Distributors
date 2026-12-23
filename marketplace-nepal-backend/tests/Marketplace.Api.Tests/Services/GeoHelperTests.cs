using Marketplace.Helpers;
using NUnit.Framework;

namespace Marketplace.Api.Tests.Services;

public class GeoHelperTests
{
    [Test]
    public void ParseGeoPoint_WktAndCsv_ReturnCoordinates()
    {
        var wkt = GeoHelper.ParseGeoPoint("POINT(85.3 27.7)");
        var csv = GeoHelper.ParseGeoPoint("27.7,85.3");
        Assert.That(wkt!.Lng, Is.EqualTo(85.3).Within(0.01));
        Assert.That(wkt.Lat, Is.EqualTo(27.7).Within(0.01));
        Assert.That(csv!.Lat, Is.EqualTo(27.7).Within(0.01));
        Assert.That(csv.Lng, Is.EqualTo(85.3).Within(0.01));
    }

    [Test]
    public void ParseGeoPoint_InvalidInput_ReturnsNull()
    {
        Assert.That(GeoHelper.ParseGeoPoint(""), Is.Null);
        Assert.That(GeoHelper.ParseGeoPoint("invalid"), Is.Null);
    }
}
