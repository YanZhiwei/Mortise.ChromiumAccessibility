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
            var domRectResult = activePage
                .ElementFromPointAsync(new Point(boundingRectangle.X, boundingRectangle.Y - menuBarHeight)).GetAwaiter()
                .GetResult();
            var domRectangle = domRectResult.Ok == false || domRectResult.Result == null
                ? boundingRectangle
                : new Rectangle(domRectResult.Result.X + domRectResult.Result.FrameOffsetX, domRectResult.Result.Y + domRectResult.Result.FrameOffsetY, domRectResult.Result.Width,
                    domRectResult.Result.Height);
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
            var domRectResult = await activePage
                .ElementFromPointAsync(location with { Y = location.Y - menuBarHeight });
            var domRectangle = domRectResult?.Ok == false || domRectResult?.Result == null
                ? boundingRectangle
                : new Rectangle(domRectResult.Result.X + domRectResult.Result.FrameOffsetX, domRectResult.Result.Y + domRectResult.Result.FrameOffsetY, domRectResult.Result.Width,
                    domRectResult.Result.Height);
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