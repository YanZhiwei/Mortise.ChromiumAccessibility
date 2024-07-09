using Mortise.Accessibility.Abstractions;
using Mortise.BrowserAccessibility;
using Mortise.BrowserAccessibility.Options;

namespace Mortise.ChromiumAccessibility;

[Serializable]
public class ChromiumAccessible : BrowserAccessible
{
    private readonly IChromiumAccessibleAction _accessibleAction;

    public ChromiumAccessible(IBrowserAccessibleContext context, IChromiumAccessibleAction accessibleAction) : base(context)
    {
        _accessibleAction = accessibleAction ?? throw new ArgumentNullException(nameof(accessibleAction));
    }

    public async Task<IBrowserAccessibleAction?> LaunchAsync(LaunchOptions options, int timeoutSeconds = 30)
    {
        if (string.IsNullOrEmpty(options.ExecutablePath))
            options.ExecutablePath = Descriptor.ExecutablePath;
        return await _accessibleAction.LaunchAsync(options, timeoutSeconds);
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