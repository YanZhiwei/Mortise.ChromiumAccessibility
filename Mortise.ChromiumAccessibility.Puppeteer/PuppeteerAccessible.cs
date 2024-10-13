using Mortise.Browser.Platform;
using Mortise.BrowserAccessibility;
using Mortise.ChromiumAccessibility.Puppeteer.Extensions;
using Mortise.ChromiumAccessibility.Puppeteer.Options;
using PuppeteerSharp;
using Tenon.Mapper.Abstractions;
using Tenon.Serialization.Abstractions;
using LaunchOptions = Mortise.BrowserAccessibility.Options.LaunchOptions;

namespace Mortise.ChromiumAccessibility.Puppeteer;

[Serializable]
public sealed class PuppeteerAccessible : ChromiumAccessible
{
    private readonly ChromiumDescriptor _chromiumDescriptor;
    private readonly IObjectMapper _mapper;
    private readonly ISerializer _serializer;

    public PuppeteerAccessible(IBrowserAccessibleContext context, ISystemInteraction systemInteraction,
        IObjectMapper mapper, ISerializer serializer, IEnumerable<IChromiumAccessibleDetector> chromiumDetectors) :
        base(systemInteraction, mapper, context, chromiumDetectors)
    {
        _mapper = mapper;
        _serializer = serializer;
        _chromiumDescriptor = context.GetDescriptor() as ChromiumDescriptor;
        if (_chromiumDescriptor == null)
            throw new ArgumentNullException(nameof(ChromiumDescriptor));
    }

    public override async Task<IBrowserAccessibleAction?> LaunchAsync(LaunchOptions options, int timeoutSeconds = 30)
    {
        if (options is not PuppeteerLaunchOptions puppeteerLaunchOptions)
            throw new NotSupportedException(nameof(options));

        var browser = await PuppeteerSharp.Puppeteer.LaunchAsync(new PuppeteerSharp.LaunchOptions
        {
            ExecutablePath = _chromiumDescriptor.ExecutablePath,
            Headless = puppeteerLaunchOptions.Headless,
            //IgnoreHTTPSErrors = puppeteerLaunchOptions.IgnoreHttpsErrors,
            Timeout = (int)TimeSpan.FromSeconds(timeoutSeconds).TotalMilliseconds,
            DefaultViewport = null,
            Args = ["--start-maximized"]
        }).ConfigureAwait(false);
        var puppeteerBrowser = new PuppeteerBrowserAccessible(browser, _chromiumDescriptor, _mapper, _serializer);
        browser.Closed += Browser_Closed;
        Browsers.AddOrUpdate(_chromiumDescriptor.Branch, [puppeteerBrowser], (key, oldValue) =>
        {
            oldValue.Add(puppeteerBrowser);
            return oldValue;
        });
        return puppeteerBrowser;
    }


    private void Browser_Closed(object? sender, EventArgs e)
    {
        if (sender is IBrowser browser)
        {
            var keyId = browser.GetKeyId();
            browser.Closed -= Browser_Closed;
            if (Browsers.TryGetValue(_chromiumDescriptor.Branch, out var browserAccessibles))
            {
                if (!(browserAccessibles?.Any() ?? false)) return;
                var browserAccessible = browserAccessibles.FirstOrDefault(c => c.UniqueId == keyId);
                if (browserAccessible != null)
                    browserAccessibles.Remove(browserAccessible);
            }
        }
    }
}