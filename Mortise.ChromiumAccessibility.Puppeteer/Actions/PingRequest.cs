using Mortise.BrowserAccessibility;

namespace Mortise.ChromiumAccessibility.Puppeteer.Actions;

public class PingRequest(IPageAccessibleAction pageAccessible) : PuppeteerRequest<string>(pageAccessible)
{
    protected override async Task<Response<string>> EvaluateAsync(IFunction function)
    {
        var script = function.ToString();
        return await NativePageAccessible.NativePage.EvaluateFunctionAsync<Response<string>>(script);
    }


    protected override async Task<Response<string>> ContinueEvaluateAsync(Frame iframe)
    {
        throw new NotImplementedException();
    }
}