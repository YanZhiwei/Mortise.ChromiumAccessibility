using System.Diagnostics;
using Mortise.BrowserAccessibility;
using Mortise.ChromiumAccessibility.Puppeteer.Extensions;
using PuppeteerSharp;

namespace Mortise.ChromiumAccessibility.Puppeteer;

public sealed class PuppeteerBrowserAccessible : IBrowserAccessibleAction
{
    private readonly IBrowser _browser;
    private readonly SupportedBrowser _browserType;
    private readonly IAccessibleContext _context;
    private readonly Lazy<ChromiumAccessibleDescriptor> _metadata;

    public PuppeteerBrowserAccessible(IBrowser browser)
    {
        _browser = browser ?? throw new ArgumentNullException(nameof(browser));
        Process = _browser.Process;
    }

    public Process Process { get; }
    public string UniqueId => _browser?.GetKeyId();

    public async Task<IPageAccessibleAction[]?> GetAllAsync()
    {
        var pages = await _browser.PagesAsync().ConfigureAwait(false);

        return pages?.Select(p => new PuppeteerPageAccessible(_browser, p))?.ToArray();
    }

    public async Task<IPageAccessibleAction> NewAsync(string url)
    {
        var page = await _browser.NewPageAsync();
        await page.GoToAsync(url);
        return new PuppeteerPageAccessible(_browser, page);
    }

    public Task<IPageAccessibleAction> GetActiveAsync()
    {
        throw new NotImplementedException();
    }

    public Task<bool> CloseAsync()
    {
        throw new NotImplementedException();
    }


    public override int GetHashCode()
    {
        return _browser.GetKeyId().GetHashCode();
    }
}