using PuppeteerSharp;

namespace Mortise.ChromiumAccessibility.Puppeteer;

public sealed class PuppeteerChromiumPageAccessible : IPageAccessible
{
    private readonly IBrowser _browser;
    private readonly IPage _page;

    public PuppeteerChromiumPageAccessible(IBrowser browser, IPage page)
    {
        _browser = browser ?? throw new ArgumentNullException(nameof(browser));
        _page = page ?? throw new ArgumentNullException(nameof(page));
    }

    public bool IsActive { get; }
    public bool IsReady { get; }
    public string Title { get; }
    public string Url { get; }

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