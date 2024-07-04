using Mortise.BrowserAccessibility;
using PuppeteerSharp;

namespace Mortise.ChromiumAccessibility.Puppeteer;

public sealed class PuppeteerPageAccessible(IBrowser browser, IPage page) : IPageAccessibleAction
{
    private readonly IBrowser _browser = browser ?? throw new ArgumentNullException(nameof(browser));
    private readonly IPage _page = page ?? throw new ArgumentNullException(nameof(page));
    public bool IsActive { get; }
    public bool IsReady { get; }
    public string Url => _page.Url;

    public async Task<string> GetTitleAsync()
    {
        return await _page.GetTitleAsync();
    }

    public async Task SetActivateAsync()
    {
        await _page.BringToFrontAsync();
    }

    public async Task GotoAsync(string url)
    {
        await _page.GoToAsync(url);
    }

    public async Task CloseAsync()
    {
        await _page.CloseAsync();
    }

    public async Task<bool> GoBackAsync()
    {
        var result = await _page.GoBackAsync();
        return result?.Ok ?? false;
    }

    public async Task<bool> GoForwardAsync()
    {
        var result = await _page.GoForwardAsync();
        return result?.Ok ?? false;
    }

    public async Task<bool> ReloadAsync()
    {
        var result = await _page.ReloadAsync();
        return result?.Ok ?? false;
    }
}