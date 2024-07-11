using System.Collections.Concurrent;
using Mortise.BrowserAccessibility;
using Mortise.ChromiumAccessibility.Puppeteer.Extensions;
using Mortise.ChromiumAccessibility.Puppeteer.Options;
using Mortise.Platform;
using PuppeteerSharp;
using Tenon.Mapper.Abstractions;
using Tenon.Serialization.Abstractions;
using LaunchOptions = Mortise.BrowserAccessibility.Options.LaunchOptions;
using Point = System.Drawing.Point;

namespace Mortise.ChromiumAccessibility.Puppeteer;

[Serializable]
public sealed class PuppeteerAccessible : ChromiumAccessible
{
    private readonly ChromiumDescriptor _chromiumDescriptor;
    private readonly ISystemInteraction _systemInteraction;
    private readonly IObjectMapper _mapper;
    private readonly ISerializer _serializer;

    public PuppeteerAccessible(IBrowserAccessibleContext context, ISystemInteraction systemInteraction, IObjectMapper mapper, ISerializer serializer) :
        base(context)
    {
        _systemInteraction = systemInteraction;
        _mapper = mapper;
        _serializer = serializer;
        _chromiumDescriptor = context.GetDescriptor() as ChromiumDescriptor;
        if (_chromiumDescriptor == null)
            throw new ArgumentNullException(nameof(ChromiumDescriptor));
    }

    public ConcurrentDictionary<ChromiumBranch, List<IBrowserAccessibleAction>> BrowserAccessible { get; } = new();

    public override async Task<IBrowserAccessibleAction?> LaunchAsync(LaunchOptions options, int timeoutSeconds = 30)
    {
        if (options is not PuppeteerLaunchOptions puppeteerLaunchOptions)
            throw new NotSupportedException(nameof(options));

        var browser = await PuppeteerSharp.Puppeteer.LaunchAsync(new PuppeteerSharp.LaunchOptions
        {
            ExecutablePath = _chromiumDescriptor.ExecutablePath,
            Headless = puppeteerLaunchOptions.Headless,
            IgnoreHTTPSErrors = puppeteerLaunchOptions.IgnoreHttpsErrors,
            Timeout = (int)TimeSpan.FromSeconds(timeoutSeconds).TotalMilliseconds,
            DefaultViewport = null,
            Args = ["--start-maximized"]
        }).ConfigureAwait(false);
        var puppeteerBrowser = new PuppeteerBrowserAccessible(browser, _chromiumDescriptor, _mapper, _serializer);
        browser.Closed += Browser_Closed;
        BrowserAccessible.AddOrUpdate(_chromiumDescriptor.Branch, [puppeteerBrowser], (key, oldValue) =>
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
            if (BrowserAccessible.TryGetValue(_chromiumDescriptor.Branch, out var browserAccessibles))
            {
                if (!(browserAccessibles?.Any() ?? false)) return;
                var browserAccessible = browserAccessibles.FirstOrDefault(c => c.UniqueId == keyId);
                if (browserAccessible != null)
                    browserAccessibles.Remove(browserAccessible);
            }
        }
    }

    public override Task<IPageAccessibleAction> AttachTo(Point location, string process)
    {
        return base.AttachTo(location, process);
    }
}