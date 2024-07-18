using System.Drawing;
using Mortise.BrowserAccessibility;

namespace Mortise.ChromiumAccessibility.Puppeteer.Actions;

public class ElementFromPointRequest(IPageAccessibleAction pageAccessible) : PuppeteerRequest<Point>(pageAccessible)
{
    protected override Task<Response<Point>> EvaluateAsync(IFunction function)
    {
        throw new NotImplementedException();
    }

    protected override Task<Response<Point>> ContinueEvaluateAsync(Frame iframe)
    {
        throw new NotImplementedException();
    }
}