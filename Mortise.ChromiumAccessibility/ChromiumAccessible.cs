using System.Drawing;
using Mortise.Accessibility.Abstractions;
using Mortise.BrowserAccessibility;
using Mortise.BrowserAccessibility.Options;

namespace Mortise.ChromiumAccessibility;

[Serializable]
public class ChromiumAccessible : BrowserAccessible
{
    public ChromiumAccessible(IBrowserAccessibleContext context) : base(context)
    {
        Engine = BrowserEngine.Chromium;
    }

    public virtual async Task<IBrowserAccessibleAction?> LaunchAsync(LaunchOptions options, int timeoutSeconds = 30)
    {
        return await Task.FromResult<IBrowserAccessibleAction>(null);
    }

    public override void Record(object component)
    {
        throw new NotImplementedException();
    }

    public override AccessibleComponent? FindComponent(Accessible accessible)
    {
        throw new NotImplementedException();
    }

    public override async Task<IPageAccessibleAction> AttachTo(Point location, string process)
    {
        return await Task.FromResult<IPageAccessibleAction>(null);
    }
}