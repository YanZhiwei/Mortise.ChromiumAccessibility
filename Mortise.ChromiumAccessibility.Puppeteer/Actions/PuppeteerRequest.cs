using Mortise.BrowserAccessibility;
using Mortise.BrowserAccessibility.Options;

namespace Mortise.ChromiumAccessibility.Puppeteer.Actions;

public abstract class PuppeteerRequest<TRes>(IPageAccessibleAction pageAccessible) : Request<TRes>
{
    protected const string InjectScriptId = "Mortise.ChromiumAccessibility";
    protected readonly IPageAccessibleAction PageAccessible = pageAccessible;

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