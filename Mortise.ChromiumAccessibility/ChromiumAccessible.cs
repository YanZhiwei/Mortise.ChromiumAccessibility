using Mortise.Accessibility.Abstractions;
using Mortise.BrowserAccessibility;
using Mortise.BrowserAccessibility.Options;

namespace Mortise.ChromiumAccessibility;

[Serializable]
public class ChromiumAccessible(IBrowserAccessibleContext context)
    : BrowserAccessible(context)
{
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
}