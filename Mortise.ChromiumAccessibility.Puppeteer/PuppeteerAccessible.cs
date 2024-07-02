using System.Collections.Concurrent;
using System.Diagnostics;
using Mortise.ChromiumAccessibility.Puppeteer.Extensions;
using Mortise.ChromiumAccessibility.Puppeteer.Extensions.Models;
using Mortise.ChromiumAccessibility.Puppeteer.Options;
using PuppeteerSharp;
using LaunchOptions = Mortise.Accessibility.Abstractions.Options.LaunchOptions;

namespace Mortise.ChromiumAccessibility.Puppeteer;

[Serializable]
public sealed class PuppeteerAccessible(ChromiumAccessibleContext context) : ChromiumAccessible(context)
{
    private static readonly ConcurrentDictionary<string, PuppeteerMetadata> PuppeteerMetadataDict;

    static PuppeteerAccessible()
    {
        PuppeteerMetadataDict = new ConcurrentDictionary<string, PuppeteerMetadata>();
    }


    public override async Task<Process?> LaunchAsync(LaunchOptions options, int timeoutSeconds = 30)
    {
        if (options is not PuppeteerLaunchOptions puppeteerLaunchOptions)
            throw new NotSupportedException(nameof(options));
        puppeteerLaunchOptions.ExecutablePath = Metadata.Value.ExecutablePath;
        var browser = await PuppeteerSharp.Puppeteer.LaunchAsync(new PuppeteerSharp.LaunchOptions
        {
            ExecutablePath = puppeteerLaunchOptions.ExecutablePath,
            Headless = puppeteerLaunchOptions.Headless,
            IgnoreHTTPSErrors = puppeteerLaunchOptions.IgnoreHttpsErrors
        }).ConfigureAwait(false);
        var keyId = browser.GetKeyId();
        if (!PuppeteerMetadataDict.TryAdd(keyId, new PuppeteerMetadata
            {
                BrowserType = browser.BrowserType,
                CreatedTime = DateTimeOffset.UtcNow,
                MainWindowHandle = browser.Process.MainWindowHandle,
                ProcessId = browser.Process.Id,
                WebSocketEndpoint = browser.WebSocketEndpoint,
                Browser = browser
            }))
            return null;
        RefreshBrowsers();
        browser.Closed += Browser_Closed;
        return browser.Process;
    }

    private void Browser_Closed(object? sender, EventArgs e)
    {
        if (sender is IBrowser browser)
        {
            var keyId = browser.GetKeyId();
            browser.Closed -= Browser_Closed;
            if (PuppeteerMetadataDict.TryRemove(keyId, out _)) RefreshBrowsers();
        }
    }

    private void RefreshBrowsers()
    {
        Browsers = PuppeteerMetadataDict.Values.Select(c => new PuppeteerBrowserAccessible(c.Browser)).ToArray();
    }
}