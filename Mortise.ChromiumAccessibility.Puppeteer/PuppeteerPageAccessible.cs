using Mortise.BrowserAccessibility;
using Mortise.BrowserAccessibility.Models;
using Mortise.BrowserAccessibility.Options;
using Mortise.ChromiumAccessibility.Puppeteer.Actions;
using Mortise.ChromiumAccessibility.Puppeteer.Extensions;
using PuppeteerSharp;
using Tenon.Mapper.Abstractions;
using Tenon.Serialization.Abstractions;
using Point = System.Drawing.Point;

namespace Mortise.ChromiumAccessibility.Puppeteer;

public sealed class PuppeteerPageAccessible(IBrowser browser, IPage page, IObjectMapper mapper, ISerializer serializer)
    : IPageAccessibleAction
{
    private readonly IObjectMapper _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    private readonly ISerializer _serializer = serializer ?? throw new ArgumentNullException(nameof(serializer));
    internal readonly IBrowser NativeBrowser = browser ?? throw new ArgumentNullException(nameof(browser));
    internal readonly IPage NativePage = page ?? throw new ArgumentNullException(nameof(page));
    public bool IsActive { get; }
    public bool IsReady { get; }
    public string Url => NativePage.Url;
    public string UniqueId => page.GetId();

    public async Task<string> GetTitleAsync()
    {
        return await NativePage.GetTitleAsync();
    }

    public async Task SetActivateAsync()
    {
        await NativePage.BringToFrontAsync();
    }

    public async Task GotoAsync(string url)
    {
        await NativePage.GoToAsync(url);
    }

    public async Task CloseAsync()
    {
        await NativePage.CloseAsync();
    }

    public async Task<bool> GoBackAsync()
    {
        var result = await NativePage.GoBackAsync();
        return result?.Ok ?? false;
    }

    public async Task<bool> GoForwardAsync()
    {
        var result = await NativePage.GoForwardAsync();
        return result?.Ok ?? false;
    }

    public async Task<bool> ReloadAsync()
    {
        var result = await NativePage.ReloadAsync();
        return result?.Ok ?? false;
    }

    public async Task<bool> InjectScriptAsync(InjectScriptOptions options)
    {
        var dtoOptions = _mapper.Map<AddTagOptions>(options);
        return await NativePage.InjectScriptTagAsync(dtoOptions);
    }

    public async Task<bool> Ping()
    {
        var request = new PingRequest(this);
        await request.ExecuteAsync(new JsFunction
        {
            Name = "pingTab",
            Parameter = "hello world"
        });
        return request.Result == "hello world";
    }

    public async Task<BrowserAccessibility.Response<DomRect>> ElementFromPointAsync(Point location)
    {
        var request = new ElementFromPointRequest(this);
        await request.ExecuteAsync(new JsFunction
        {
            Name = "elementFromPoint",
            Parameter = location
        });

        return request.Response;
    }
}