using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using Mortise.ChromiumAccessibility.Puppeteer.Extensions.Exceptions;
using Mortise.ChromiumAccessibility.Puppeteer.Extensions.Models;
using PuppeteerSharp;

namespace Mortise.ChromiumAccessibility.Puppeteer.Extensions;

public sealed class PuppeteerPool
{
    internal static readonly ConcurrentDictionary<string, PuppeteerMetadata> PuppeteerMetadataDict;

    static PuppeteerPool()
    {
        PuppeteerMetadataDict = new ConcurrentDictionary<string, PuppeteerMetadata>();
    }

    public static IReadOnlyCollection<PuppeteerMetadata> RunningPuppeteers => PuppeteerMetadataDict.Values.ToArray();

    public static async Task<IBrowser> LaunchAsync(LaunchOptions options, ILoggerFactory? loggerFactory = null)
    {
        var browser = await PuppeteerSharp.Puppeteer.LaunchAsync(options, loggerFactory).ConfigureAwait(false);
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
            throw new PuppeteerPoolException("Launch failed");
        browser.Closed += Browser_Closed;
        return browser;
    }

    private static void Browser_Closed(object? sender, EventArgs e)
    {
        if (sender is IBrowser browser)
        {
            var keyId = browser.GetKeyId();
            browser.Closed -= Browser_Closed;
            PuppeteerMetadataDict.TryRemove(keyId, out _);
        }
    }
}