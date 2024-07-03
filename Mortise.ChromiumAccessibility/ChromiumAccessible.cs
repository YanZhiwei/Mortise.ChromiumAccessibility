using Mortise.Accessibility.Abstractions;
using Mortise.BrowserAccessibility.Options;
using Mortise.BrowserAccessibility;

namespace Mortise.ChromiumAccessibility;

[Serializable]
public class ChromiumAccessible : Accessible
{
    private readonly IChromiumAccessibleAction _accessibleAction;
    private readonly IAccessibleContext _context;
    private Lazy<ChromiumAccessibleMetadata> _metadata;

    public ChromiumAccessible(IAccessibleContext context, IChromiumAccessibleAction accessibleAction)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _accessibleAction = accessibleAction ?? throw new ArgumentNullException(nameof(accessibleAction));
        _metadata = new Lazy<ChromiumAccessibleMetadata>(() => _context.GetMetadata());
    }


    public override void Record(object component)
    {
        throw new NotImplementedException();
    }

    public override AccessibleComponent? FindComponent(Accessible accessible)
    {
        throw new NotImplementedException();
    }


    protected override string GenerateUniqueId()
    {
        throw new NotImplementedException();
    }

    public async Task<IBrowserAccessibleAction?> LaunchAsync(LaunchOptions options, int timeoutSeconds = 30)
    {
        if (string.IsNullOrEmpty(options.ExecutablePath))
            options.ExecutablePath = _metadata.Value.ExecutablePath;
        return await _accessibleAction.LaunchAsync(options, timeoutSeconds);
    }
}