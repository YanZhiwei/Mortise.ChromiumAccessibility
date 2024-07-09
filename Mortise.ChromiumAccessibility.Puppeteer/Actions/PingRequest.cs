using Mortise.BrowserAccessibility;

namespace Mortise.ChromiumAccessibility.Puppeteer.Actions;

public class PingRequest : PuppeteerRequest<string>
{
    private readonly PuppeteerPageAccessible _pageAccessible;

    public PingRequest(IPageAccessibleAction pageAccessible) : base(pageAccessible)
    {
        if (pageAccessible is not PuppeteerPageAccessible puppeteerPage)
            throw new NotSupportedException(nameof(pageAccessible));
        _pageAccessible = puppeteerPage;
    }

    protected override async Task<Response<string>> EvaluateAsync(IFunction function)
    {
        var script = function.ToString();
        return await _pageAccessible.NativePage.EvaluateFunctionAsync<Response<string>>(script);
    }


    protected override async Task<Response<string>> ContinueEvaluateAsync(Frame iframe)
    {
        throw new NotImplementedException();
    }
}