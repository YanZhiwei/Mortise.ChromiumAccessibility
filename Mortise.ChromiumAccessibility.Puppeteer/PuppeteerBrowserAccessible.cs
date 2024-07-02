using System.Diagnostics;
using Mortise.ChromiumAccessibility.Puppeteer.Extensions;
using PuppeteerSharp;

namespace Mortise.ChromiumAccessibility.Puppeteer;

public sealed class PuppeteerBrowserAccessible : IBrowserAccessible
{
    private readonly IBrowser _browser;

    public PuppeteerBrowserAccessible(IBrowser browser)
    {
        _browser = browser ?? throw new ArgumentNullException(nameof(browser));
        Process = _browser.Process;
    }

    public Process Process { get; }
    public string UniqueId => _browser?.GetKeyId();

    public async Task<IPageAccessible[]?> GetAllAsync()
    {
        var pages = await _browser.PagesAsync().ConfigureAwait(false);

        return pages?.Select(p => new PuppeteerPageAccessible(_browser, p))?.ToArray();
    }

    public Task<IPageAccessible> NewAsync(string url)
    {
        throw new NotImplementedException();
    }

    public Task<IPageAccessible> GetActiveAsync()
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