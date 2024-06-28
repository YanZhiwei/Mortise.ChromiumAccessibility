using Mortise.ChromeAccessibility.Windows;

namespace Mortise.ChromeAccessibility.WindowsTests;

[TestClass]
public class ChromeAccessibleContextTests
{
    private readonly ChromeAccessibleContext _accessibleContext = new();

    [TestMethod]
    public void ChromeAccessibleContextTest()
    {
        Assert.Fail();
    }

    [TestMethod]
    public void GetRunningProcessTest()
    {
        Assert.Fail();
    }

    [TestMethod]
    public void GetMetadataTest()
    {
        var actual = _accessibleContext.GetMetadata();
        Assert.IsNotNull(actual.ExecutablePath);
    }

    [TestMethod]
    public void GetBoundingRectangleTest()
    {
        var actual = _accessibleContext.GetBoundingRectangle();
        Assert.IsNotNull(actual);
    }

    [TestMethod]
    public void GetRenderWidgetBoundingRectangleTest()
    {
        var actual = _accessibleContext.GetRenderWidgetBoundingRectangle();
        Assert.IsNotNull(actual);
    }
}