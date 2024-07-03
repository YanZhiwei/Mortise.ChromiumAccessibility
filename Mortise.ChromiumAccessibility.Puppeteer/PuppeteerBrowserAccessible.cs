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
    private readonly Lazy<ChromiumAccessibleMetadata> _metadata;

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

    public Task<IPageAccessibleAction> NewAsync(string url)
    {
        throw new NotImplementedException();
    }

    public Task<IPageAccessibleAction> GetActiveAsync()
    {
        throw new NotImplementedException();
    }

    public Task<bool> CloseAsync()
    {
        throw new NotImplementedException();
    }

    public Task<IBrowserAccessibleAction?> LaunchAsync(LaunchOptions options, int timeoutSeconds = 30)
    {
        throw new NotImplementedException();
    }

    public async Task<IBrowserAccessibleAction?> LaunchAsync(LaunchOptions options, int timeoutSeconds = 30)
    {
        return await Task.FromResult<IBrowserAccessibleAction>(null);
    }


    public override int GetHashCode()
    {
        return _browser.GetKeyId().GetHashCode();
    }
}