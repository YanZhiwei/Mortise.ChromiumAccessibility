using Mortise.BrowserAccessibility;
using Mortise.ChromeAccessibility.Windows;

namespace Mortise.BrowserAccessibilityTests;

[TestClass]
public class CoordinateTransformerTests
{
    [TestMethod]
    public void ScreenPointToCssPointTest()
    {
        var context = new WindowsChromeAccessibleContext();
        var boundingRectangle = context.GetBoundingRectangle();
        var pageRenderRectangle = context.GetPageRenderRectangle();
        var pageRenderX = pageRenderRectangle.X - boundingRectangle.X;
        var pageRenderY = pageRenderRectangle.Y - boundingRectangle.Y;
        CoordinateTransformer.ScreenPointToCssPoint(new CssPoint(-1255, 300), new RenderOption
        {
            PageRenderX = pageRenderX,
            PageRenderY = pageRenderY
        });
    }
}