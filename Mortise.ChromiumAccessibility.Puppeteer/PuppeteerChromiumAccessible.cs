using System.Diagnostics;
using Mortise.ChromiumAccessibility.Puppeteer.Extensions;
using Mortise.ChromiumAccessibility.Puppeteer.Options;
using PuppeteerSharp;

namespace Mortise.ChromiumAccessibility.Puppeteer;

[Serializable]
public sealed class PuppeteerChromiumAccessible(ChromiumAccessibleContext context) : ChromiumAccessible(context)
{
    private Lazy<ChromiumAccessibleMetadata> _metadata = new(context.GetMetadata);

    public override async Task<Process> LaunchAsync<T>(T options)
    {
        if (options is not PuppeteerLaunchOptions puppeteerLaunchOptions)
            throw new NotSupportedException(nameof(options));
        var browser = await PuppeteerPool.LaunchAsync(new LaunchOptions
        {
            Headless = puppeteerLaunchOptions.Headless,
            IgnoreHTTPSErrors = puppeteerLaunchOptions.IgnoreHttpsErrors,
            ExecutablePath = _metadata.Value.ExecutablePath
        }).ConfigureAwait(false);
        return browser.Process;
    }

    public override Task<Process> AttachAsync<T>(T options)
    {
        throw new NotImplementedException();
    }

    public override Task<bool> CloseAsync()
    {
        throw new NotImplementedException();
    }


    protected override string GenerateUniqueId()
    {
        throw new NotImplementedException();
    }

    public async Task<IPageAccessible[]> GetPages()
    {
        var browsers = PuppeteerPool.RunningPuppeteers;
        var pageAccessibles = new List<IPageAccessible>();
        if (!(browsers?.Any() ?? false)) return pageAccessibles.ToArray();
        foreach (var browserMetadata in browsers)
        {
            var browser = browserMetadata.Browser;
            var pages = await browser.PagesAsync();
            if (!(pages?.Any() ?? false)) continue;
            pageAccessibles.AddRange(pages.Select(page => new PuppeteerChromiumPageAccessible(browser, page)));
        }

        return pageAccessibles.ToArray();
    }

    public Task<IPageAccessible> NewPage(string url)
    {
        throw new NotImplementedException();
    }
}