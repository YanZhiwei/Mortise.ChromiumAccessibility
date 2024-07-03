using Mortise.BrowserAccessibility;
using PuppeteerSharp;

namespace Mortise.ChromiumAccessibility.Puppeteer;

public sealed class PuppeteerPageAccessible(IBrowser browser, IPage page) : IPageAccessibleAction
{
    private readonly IBrowser _browser = browser ?? throw new ArgumentNullException(nameof(browser));
    private readonly IPage _page = page ?? throw new ArgumentNullException(nameof(page));

    public bool IsActive { get; }
    public bool IsReady { get; }
    public string Title { get; }
    public string Url => _page.Url;

    public Task<bool> SetActivateAsync(bool bringWindowToFront = false)
    {
        throw new NotImplementedException();
    }

    public Task<bool> CloseAsync()
    {
        throw new NotImplementedException();
    }

    public Task<bool> GoBackAsync()
    {
        throw new NotImplementedException();
    }

    public Task<bool> GoForwardAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<bool> ReloadAsync()
    {
        var reloadResult = await _page.ReloadAsync();
        return reloadResult.Ok;
    }
}