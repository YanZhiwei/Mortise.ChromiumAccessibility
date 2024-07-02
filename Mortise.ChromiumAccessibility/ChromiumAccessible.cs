using Mortise.Accessibility.Abstractions;
using Mortise.ChromiumAccessibility.Options;

namespace Mortise.ChromiumAccessibility;

[Serializable]
public class ChromiumAccessible : Accessible
{
    private readonly IAccessibleAction _accessibleAction;
    private readonly IAccessibleContext _context;
    private Lazy<ChromiumAccessibleMetadata> _metadata;

    public ChromiumAccessible(IAccessibleContext context, IAccessibleAction accessibleAction)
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

    public async Task<IBrowserAccessible?> LaunchAsync(LaunchOptions options, int timeoutSeconds = 30)
    {
        options.ExecutablePath = _metadata.Value.ExecutablePath;
        return await _accessibleAction.LaunchAsync(options, timeoutSeconds);
    }

    protected override string GenerateUniqueId()
    {
        throw new NotImplementedException();
    }
}