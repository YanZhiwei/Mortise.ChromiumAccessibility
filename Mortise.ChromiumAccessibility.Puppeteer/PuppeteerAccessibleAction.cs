using System.Collections.Concurrent;
using Mortise.BrowserAccessibility;
using Mortise.ChromiumAccessibility.Puppeteer.Extensions;
using Mortise.ChromiumAccessibility.Puppeteer.Options;
using PuppeteerSharp;
using Tenon.Mapper.Abstractions;
using Tenon.Serialization.Abstractions;
using LaunchOptions = Mortise.BrowserAccessibility.Options.LaunchOptions;
using BrowserTypes = Mortise.BrowserAccessibility.BrowserTypes;

namespace Mortise.ChromiumAccessibility.Puppeteer;

[Serializable]
public sealed class PuppeteerAccessibleAction : IChromiumAccessibleAction
{
    private readonly BrowserTypes _browserType;
    private readonly IBrowserAccessibleContext _context;
    private readonly IObjectMapper _mapper;
    private readonly Lazy<BrowserAccessibleDescriptor> _metadata;
    private readonly ISerializer _serializer;

    public PuppeteerAccessibleAction(IBrowserAccessibleContext context, IObjectMapper mapper, ISerializer serializer)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper;
        _serializer = serializer;
        _metadata = new Lazy<BrowserAccessibleDescriptor>(() => _context.GetDescriptor());
        _browserType = _metadata.Value.BrowserType;
    }

    public ConcurrentDictionary<BrowserTypes, List<IBrowserAccessibleAction>> BrowserAccessible { get; } = new();

    public async Task<IBrowserAccessibleAction?> LaunchAsync(LaunchOptions options, int timeoutSeconds = 30)
    {
        if (options is not PuppeteerLaunchOptions puppeteerLaunchOptions)
            throw new NotSupportedException(nameof(options));
        var browser = await PuppeteerSharp.Puppeteer.LaunchAsync(new PuppeteerSharp.LaunchOptions
        {
            ExecutablePath = puppeteerLaunchOptions.ExecutablePath,
            Headless = puppeteerLaunchOptions.Headless,
            IgnoreHTTPSErrors = puppeteerLaunchOptions.IgnoreHttpsErrors,
            Timeout = (int)TimeSpan.FromSeconds(timeoutSeconds).TotalMilliseconds,
            DefaultViewport = null,
            Args = ["--start-maximized"]
        }).ConfigureAwait(false);
        var puppeteerBrowser = new PuppeteerBrowserAccessible(browser, _mapper,_serializer);
        browser.Closed += Browser_Closed;
        BrowserAccessible.AddOrUpdate(_browserType, [puppeteerBrowser], (key, oldValue) =>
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
            if (BrowserAccessible.TryGetValue(_browserType, out var browserAccessibles))
            {
                if (!(browserAccessibles?.Any() ?? false)) return;
                var browserAccessible = browserAccessibles.FirstOrDefault(c => c.UniqueId == keyId);
                if (browserAccessible != null)
                    browserAccessibles.Remove(browserAccessible);
            }
        }
    }
}