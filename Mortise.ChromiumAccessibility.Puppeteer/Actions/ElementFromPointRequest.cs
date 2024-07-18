using System.Drawing;
using Mortise.BrowserAccessibility;
using Mortise.BrowserAccessibility.Models;

namespace Mortise.ChromiumAccessibility.Puppeteer.Actions;

public class ElementFromPointRequest(IPageAccessibleAction pageAccessible) : PuppeteerRequest<DomRect>(pageAccessible)
{
    protected override async Task<Response<DomRect>> EvaluateAsync(IFunction function)
    {
        var script = function.ToString();
        var debug = await NativePageAccessible.NativePage.EvaluateFunctionAsync(script);
        return await NativePageAccessible.NativePage.EvaluateFunctionAsync<Response<DomRect>>(script);
    }

    protected override Task<Response<DomRect>> ContinueEvaluateAsync(Frame iframe)
    {
        throw new NotImplementedException();
    }
}