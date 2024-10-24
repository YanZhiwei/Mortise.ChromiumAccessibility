using System.Diagnostics;
using System.Drawing;
using Mortise.Accessibility.Abstractions;
using Mortise.Browser.Platform;

namespace Mortise.ChromiumAccessibility.Puppeteer;

public sealed class PuppeteerAccessibleDetector(ISystemInteraction systemInteraction) : IChromiumAccessibleDetector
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
            var renderingBoundingRectangle = chromiumAccessible.Context.GetPageRenderRectangle();
            var menuBarHeight = boundingRectangle.Height - renderingBoundingRectangle.Height;
            var domRectResult = activePage
                .ElementFromPointAsync(new Point(boundingRectangle.X, boundingRectangle.Y - menuBarHeight)).GetAwaiter()
                .GetResult();
            var domRectangle = domRectResult.Ok == false || domRectResult.Result == null
                ? boundingRectangle
                : new Rectangle(domRectResult.Result.BoundingRect.X + domRectResult.Result.BoundingRect.FrameOffsetX,
                    domRectResult.Result.BoundingRect.Y + domRectResult.Result.BoundingRect.FrameOffsetY,
                    domRectResult.Result.BoundingRect.Width,
                    domRectResult.Result.BoundingRect.Height);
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
        try
        {
            var runningBrowsers = chromiumAccessible.GetBrowsers();
            var targetBrowser = runningBrowsers.FirstOrDefault(c => c.IsConnected && c.Process.Id == process.Id);
            if (targetBrowser == null) return null;
            var activePage = await targetBrowser.GetActivePageAsync();
            var boundingRectangle = chromiumAccessible.Context.GetBoundingRectangle();
            Debug.WriteLine(
                $"boundingRectangle:{boundingRectangle.X},{boundingRectangle.Y},{boundingRectangle.Width},{boundingRectangle.Height}");
            var renderingBoundingRectangle = chromiumAccessible.Context.GetPageRenderRectangle();
            Debug.WriteLine(
                $"renderingBoundingRectangle:{renderingBoundingRectangle.X},{renderingBoundingRectangle.Y},{renderingBoundingRectangle.Width},{renderingBoundingRectangle.Height}");
            var menuBarHeight = boundingRectangle.Height - renderingBoundingRectangle.Height;
            Debug.WriteLine($"menuBarHeight:{menuBarHeight},point:{location.ToString()}");
            var webPoint = systemInteraction.ScreenPointToWebPoint(location with { Y = location.Y - menuBarHeight });
            Debug.WriteLine($"location_New:{webPoint.X},{webPoint.Y}");
            var domRectResult = await activePage
                .ElementFromPointAsync(location with { X = webPoint.X, Y = webPoint.Y });
            var domRect = domRectResult?.Ok == false || domRectResult?.Result == null
                ? boundingRectangle
                : systemInteraction.WebPointToScreenRectangle(location, domRectResult.Result.BoundingRect);
            domRect.Y += menuBarHeight;
            Debug.WriteLine($"domRect:{domRect.X},{domRect.Y},{domRect.Width},{domRect.Height}");
            return new ChromiumAccessibleComponent
            {
                Id = process.ProcessName,
                BoundingRectangle = domRect,
                ControlType = GetControlType(domRectResult?.Result?.TagName)
            };
        }
        finally
        {
            Debug.WriteLine("FromHoveredElementAsync=========================");
        }

    }

    private AccessibleControlType GetControlType(string tagName)
    {
        if (string.IsNullOrEmpty(tagName))
            return AccessibleControlType.Unknown;
        if (string.IsNullOrEmpty(tagName))
            return AccessibleControlType.Unknown;

        return tagName.ToLower() switch
        {
            "a" => AccessibleControlType.Link,
            "button" => AccessibleControlType.Button,
            "input" => AccessibleControlType.Input,
            "img" => AccessibleControlType.Image,
            "select" => AccessibleControlType.ComboBox,
            "table" => AccessibleControlType.Table,
            "td" => AccessibleControlType.TableCell,
            "tr" => AccessibleControlType.TableRow,
            "ul" => AccessibleControlType.ListItem,
            "li" => AccessibleControlType.ListItem,
            "div" => AccessibleControlType.Div,
            "span" => AccessibleControlType.Span,
            "p" => AccessibleControlType.Paragraph,
            "h1" or "h2" or "h3" or "h4" or "h5" or "h6" => AccessibleControlType.Heading,
            "form" => AccessibleControlType.Form,
            "video" => AccessibleControlType.Video,
            "audio" => AccessibleControlType.Audio,
            "iframe" => AccessibleControlType.IFrame,
            "canvas" => AccessibleControlType.Canvas,
            "svg" => AccessibleControlType.Svg,
            "textarea" => AccessibleControlType.Textarea,
            "option" => AccessibleControlType.ComboBox,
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