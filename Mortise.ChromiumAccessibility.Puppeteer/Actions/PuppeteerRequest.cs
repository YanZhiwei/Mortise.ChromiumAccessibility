using Mortise.BrowserAccessibility;
using Mortise.BrowserAccessibility.Options;

namespace Mortise.ChromiumAccessibility.Puppeteer.Actions;

public abstract class PuppeteerRequest<TRes> : Request<TRes>
{
    protected const string InjectScriptId = "Mortise.ChromiumAccessibility";
    protected readonly PuppeteerPageAccessible NativePageAccessible;
    protected readonly IPageAccessibleAction PageAccessible;

    protected PuppeteerRequest(IPageAccessibleAction pageAccessible)
    {
        PageAccessible = pageAccessible ?? throw new ArgumentNullException(nameof(pageAccessible));
        if (pageAccessible is not PuppeteerPageAccessible puppeteerPage)
            throw new NotSupportedException(nameof(pageAccessible));
        NativePageAccessible = puppeteerPage;
    }


    protected override async Task OnBeforeRequestAsync()
    {
        var result = await PageAccessible.InjectScriptAsync(new InjectScriptOptions
        {
            Id = InjectScriptId,
            Content = ResourceDefaults.PluginScriptContent
        });
        if (!result)
            throw new InvalidOperationException($"InjectScript:{InjectScriptId} failed");
    }
}