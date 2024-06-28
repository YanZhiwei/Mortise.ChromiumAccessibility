using Mortise.Accessibility.Abstractions.Options;

namespace Mortise.ChromiumAccessibility.Puppeteer.Options;

public sealed class PuppeteerLaunchOptions : LaunchOptions
{
    public bool IgnoreHttpsErrors { get; set; }

    public bool Headless { get; set; }
}