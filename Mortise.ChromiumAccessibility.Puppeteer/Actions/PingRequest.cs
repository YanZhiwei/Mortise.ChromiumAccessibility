using Mortise.BrowserAccessibility;
using Mortise.BrowserAccessibility.Options;

namespace Mortise.ChromiumAccessibility.Puppeteer.Actions;

public class PingRequest : Request<string>
{
    private readonly PuppeteerPageAccessible _pageAccessible;

    public PingRequest(IPageAccessibleAction pageAccessible)
    {
        if (pageAccessible is not PuppeteerPageAccessible puppeteerPage)
            throw new NotSupportedException(nameof(pageAccessible));
        _pageAccessible = puppeteerPage;
    }

    protected override async Task OnBeforeRequestAsync()
    {
        await _pageAccessible.InjectScriptAsync(new InjectScriptOptions
        {
            Id = "Mortise.ChromiumAccessibility",
            Content = ResourceDefaults.PluginScriptContent
        });
    }


    protected override async Task<Response<string>> EvaluateAsync(IFunction function)
    {
        return await _pageAccessible.NativePage.EvaluateFunctionAsync<Response<string>>(function.ToString());
    }

    protected override async Task<Response<string>> ContinueEvaluateAsync(IFrame iframe)
    {
        throw new NotImplementedException();
    }
}