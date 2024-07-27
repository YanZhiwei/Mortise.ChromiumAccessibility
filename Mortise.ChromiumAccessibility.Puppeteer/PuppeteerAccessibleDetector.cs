using System.Diagnostics;
using System.Drawing;
using Mortise.Accessibility.Abstractions;
using Mortise.BrowserAccessibility;
using Mortise.BrowserAccessibility.Models;
using Mortise.Platform;

namespace Mortise.ChromiumAccessibility.Puppeteer;

public sealed class PuppeteerAccessibleDetector : IChromiumAccessibleDetector
{
    private readonly ISystemInteraction _systemInteraction;

    public PuppeteerAccessibleDetector(ISystemInteraction systemInteraction)
    {
        _systemInteraction = systemInteraction;
    }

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
            var renderingBoundingRectangle = chromiumAccessible.Context.GetPageRenderRectangle();
            var menuBarHeight = boundingRectangle.Height - renderingBoundingRectangle.Height;
            var domRectResult = activePage
                .ElementFromPointAsync(new Point(boundingRectangle.X, boundingRectangle.Y - menuBarHeight)).GetAwaiter()
                .GetResult();
            var domRectangle = domRectResult.Ok == false || domRectResult.Result == null
                ? boundingRectangle
                : new Rectangle(domRectResult.Result.X + domRectResult.Result.FrameOffsetX,
                    domRectResult.Result.Y + domRectResult.Result.FrameOffsetY, domRectResult.Result.Width,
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
            if (activePage == null)
                return null;
            var boundingRectangle = chromiumAccessible.Context.GetBoundingRectangle();
            Debug.WriteLine(
                $"boundingRectangle:{boundingRectangle.X},{boundingRectangle.Y},{boundingRectangle.Width},{boundingRectangle.Height}");
            var renderingBoundingRectangle = chromiumAccessible.Context.GetPageRenderRectangle();
            Debug.WriteLine(
                $"renderingBoundingRectangle:{renderingBoundingRectangle.X},{renderingBoundingRectangle.Y},{renderingBoundingRectangle.Width},{renderingBoundingRectangle.Height}");
            var menuBarHeight = boundingRectangle.Height - renderingBoundingRectangle.Height;
            Debug.WriteLine($"menuBarHeight:{menuBarHeight}");
            var locationXX = location.X;
            var locationYY = (location.Y - menuBarHeight) / 2;
            if (locationXX < 0)
                locationXX = (locationXX + 2800) / 2;
            if (locationXX > 2880)
                locationXX = (locationXX - 2880) / 2;
            Debug.WriteLine($"location:{locationXX},{locationYY}");
            var webPoint = _systemInteraction.ScreenPointToWebPoint(new Point(location.X, location.Y - menuBarHeight));
            Debug.WriteLine($"location_New:{webPoint.X},{webPoint.Y}");
            var domRectResult = await activePage
                .ElementFromPointAsync(location with { X = webPoint.X, Y = webPoint.Y });
            var domRectangle = domRectResult?.Ok == false || domRectResult?.Result == null
                ? boundingRectangle
                : new Rectangle(domRectResult.Result.X * 2 - 2880, domRectResult.Result.Y * 2 + menuBarHeight,
                    domRectResult.Result.Width * 2,
                    domRectResult.Result.Height * 2);
            return new ChromiumAccessibleComponent
            {
                Id = process.ProcessName,
                BoundingRectangle = domRectangle,
                ControlType = GetControlType(domRectResult)
            };
        }

        return null;
    }

    private AccessibleControlType GetControlType(Response<DomRect>? domRectResult)
    {
        if (domRectResult?.Ok == false || domRectResult?.Result == null)
            return AccessibleControlType.Unknown;
        var tagName = domRectResult.Result.TagName;
        if (string.IsNullOrEmpty(tagName))
            return AccessibleControlType.Unknown;

        return tagName.ToLower() switch
        {
            "a" => AccessibleControlType.Link,
            "button" => AccessibleControlType.Button,
            "input" => AccessibleControlType.Edit,
            "img" => AccessibleControlType.Image,
            "select" => AccessibleControlType.ComboBox,
            "table" => AccessibleControlType.Table,
            "td" => AccessibleControlType.TableCell,
            "tr" => AccessibleControlType.TableRow,
            "ul" => AccessibleControlType.List,
            "li" => AccessibleControlType.ListItem,
            "div" => AccessibleControlType.Group,
            "span" => AccessibleControlType.Text,
            "p" => AccessibleControlType.Paragraph,
            //"h1" or "h2" or "h3" or "h4" or "h5" or "h6" => AccessibleControlType.Heading,
            "form" => AccessibleControlType.Form,
            "video" => AccessibleControlType.Video,
            "audio" => AccessibleControlType.Audio,
            "iframe" => AccessibleControlType.IFrame,
            "canvas" => AccessibleControlType.Canvas,
            "svg" => AccessibleControlType.Svg,
            "textarea" => AccessibleControlType.Edit,
            "option" => AccessibleControlType.ListItem,
            "label" => AccessibleControlType.Label,
            "menu" => AccessibleControlType.Menu,
            "menuitem" => AccessibleControlType.MenuItem,
            "menuitemcheckbox" => AccessibleControlType.CheckBox,
            "menuitemradio" => AccessibleControlType.RadioButton,
            "progress" => AccessibleControlType.ProgressBar,
            //"meter" => AccessibleControlType.Meter,
            "details" => AccessibleControlType.Group,
            "summary" => AccessibleControlType.Group,
            "dialog" => AccessibleControlType.Dialog,
            "article" => AccessibleControlType.Article,
            "aside" => AccessibleControlType.Aside,
            "blockquote" => AccessibleControlType.BlockQuote,
            "datalist" => AccessibleControlType.List,
            "dl" => AccessibleControlType.DescriptionList,
            "dt" => AccessibleControlType.DescriptionTerm,
            "dd" => AccessibleControlType.DescriptionValue,
            "figure" => AccessibleControlType.Figure,
            "figcaption" => AccessibleControlType.Caption,
            "footer" => AccessibleControlType.Footer,
            "header" => AccessibleControlType.Header,
            "main" => AccessibleControlType.Main,
            "nav" => AccessibleControlType.Navigation,
            "section" => AccessibleControlType.Section,
            "time" => AccessibleControlType.Time,
            "code" => AccessibleControlType.Code,
            "pre" => AccessibleControlType.Pre,
            "samp" => AccessibleControlType.Sample,
            "kbd" => AccessibleControlType.Keyboard,
            "var" => AccessibleControlType.Variable,
            "q" => AccessibleControlType.Quote,
            "cite" => AccessibleControlType.Citation,
            "abbr" => AccessibleControlType.Abbreviation,
            "b" => AccessibleControlType.Bold,
            "i" => AccessibleControlType.Italic,
            "u" => AccessibleControlType.Underline,
            "strike" => AccessibleControlType.Strikethrough,
            "s" => AccessibleControlType.Strikethrough,
            "mark" => AccessibleControlType.Mark,
            "small" => AccessibleControlType.Small,
            "sub" => AccessibleControlType.Subscript,
            "sup" => AccessibleControlType.Superscript,
            "bdi" => AccessibleControlType.BidiIsolate,
            "bdo" => AccessibleControlType.BidiOverride,
            "wbr" => AccessibleControlType.LineBreak,
            "br" => AccessibleControlType.LineBreak,
            "optgroup" => AccessibleControlType.Group,
            "legend" => AccessibleControlType.Legend,
            "fieldset" => AccessibleControlType.Group,
            _ => AccessibleControlType.Custom
        };
    }
}