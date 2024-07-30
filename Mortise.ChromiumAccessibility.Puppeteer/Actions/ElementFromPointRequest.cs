using System.Drawing;
using Mortise.BrowserAccessibility;
using Mortise.BrowserAccessibility.Models;

namespace Mortise.ChromiumAccessibility.Puppeteer.Actions;

public class ElementFromPointRequest(IPageAccessibleAction pageAccessible) : PuppeteerRequest<Dom>(pageAccessible)
{
    protected override async Task<Response<Dom>> EvaluateAsync(IFunction function)
    {
        var script = function.ToString();
        var debug = await NativePageAccessible.NativePage.EvaluateFunctionAsync(script);
        return await NativePageAccessible.NativePage.EvaluateFunctionAsync<Response<Dom>>(script);
    }

    protected override Task<Response<Dom>> ContinueEvaluateAsync(Frame iframe)
    {
        throw new NotImplementedException();
    }
}