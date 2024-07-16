using System.Diagnostics;
using System.Drawing;
using Mortise.Accessibility.Abstractions;

namespace Mortise.ChromiumAccessibility.Puppeteer;

public sealed class PuppeteerAccessibleDetector : IChromiumAccessibleDetector
{
    public IAccessibleDescriptor Descriptor { get; } = new ChromiumDescriptor();

    public ChromiumAccessibleComponent FromHoveredElement(ChromiumAccessible chromiumAccessible, Point location,
        Process process)
    {
        var runningBrowsers = chromiumAccessible.GetBrowsers();
        var targetBrowser = runningBrowsers.FirstOrDefault(c => c.IsConnected && c.Process.Id == process.Id);
        if (targetBrowser != null)
        {
            var activePage = targetBrowser.GetActivePageAsync().GetAwaiter().GetResult();
            var boundingRectangle = chromiumAccessible.Context.GetBoundingRectangle();
            var renderingBoundingRectangle = chromiumAccessible.Context.GetRenderingBoundingRectangle();
            var menuBarHeight = boundingRectangle.Height - renderingBoundingRectangle.Height;
            return new ChromiumAccessibleComponent
            {
                Id = process.ProcessName,
                BoundingRectangle = new Rectangle(boundingRectangle.X, renderingBoundingRectangle.Y, boundingRectangle.Width, menuBarHeight),
                ControlType = AccessibleControlType.Header
            };
        }

        return null;
    }
}