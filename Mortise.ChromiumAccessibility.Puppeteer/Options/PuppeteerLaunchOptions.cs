using Mortise.BrowserAccessibility.Options;

namespace Mortise.ChromiumAccessibility.Puppeteer.Options;

public sealed class PuppeteerLaunchOptions : LaunchOptions
{
    public bool IgnoreHttpsErrors { get; set; }
}