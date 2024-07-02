using Mortise.ChromiumAccessibility.Options;

namespace Mortise.ChromiumAccessibility.Puppeteer.Options;

public sealed class PuppeteerLaunchOptions : ChromiumLaunchOptions
{
    public bool IgnoreHttpsErrors { get; set; }
}