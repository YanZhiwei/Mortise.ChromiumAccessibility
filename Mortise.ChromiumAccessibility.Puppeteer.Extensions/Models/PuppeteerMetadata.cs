using PuppeteerSharp;

namespace Mortise.ChromiumAccessibility.Puppeteer.Extensions.Models;
[Serializable]
public sealed class PuppeteerMetadata
{
    public SupportedBrowser BrowserType { get; set; }
    public string? WebSocketEndpoint { get; set; }
    public IntPtr MainWindowHandle { get; set; }
    public int ProcessId { get; set; }
    public DateTimeOffset CreatedTime { get; set; }

    public IBrowser Browser { get; set; }
}