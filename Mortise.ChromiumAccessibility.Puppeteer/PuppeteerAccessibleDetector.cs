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
            var domRect = activePage
                .ElementFromPointAsync(new Point(boundingRectangle.X, boundingRectangle.Y - menuBarHeight)).GetAwaiter()
                .GetResult();
            var domRectangle = domRect == null
                ? boundingRectangle
                : new Rectangle(domRect.X, domRect.Y, domRect.Width, domRect.Height);
            return new ChromiumAccessibleComponent
            {
                Id = activePage.Url,
                BoundingRectangle = domRectangle, //boundingRectangle with { Height = menuBarHeight },
                ControlType = AccessibleControlType.Header
            };
        }

        return null;
    }

    public async Task<ChromiumAccessibleComponent> FromHoveredElementAsync(ChromiumAccessible chromiumAccessible,
        Point location, Process process)
    {
        var runningBrowsers = chromiumAccessible.GetBrowsers();
        var targetBrowser = runningBrowsers.FirstOrDefault(c => c.IsConnected && c.Process.Id == process.Id);
        if (targetBrowser != null)
        {
            var activePage = await targetBrowser.GetActivePageAsync();
            var boundingRectangle = chromiumAccessible.Context.GetBoundingRectangle();
            var renderingBoundingRectangle = chromiumAccessible.Context.GetRenderingBoundingRectangle();
            var menuBarHeight = boundingRectangle.Height - renderingBoundingRectangle.Height;
            var domRect = await activePage
                .ElementFromPointAsync(location with { Y = location.Y - menuBarHeight });
            var domRectangle = domRect == null
                ? boundingRectangle
                : new Rectangle(domRect.X, domRect.Y + menuBarHeight, domRect.Width, domRect.Height);
            return new ChromiumAccessibleComponent
            {
                Id = process.ProcessName,
                BoundingRectangle = domRectangle, //boundingRectangle with { Height = menuBarHeight },
                ControlType = AccessibleControlType.Header
            };
        }

        return null;
    }
}