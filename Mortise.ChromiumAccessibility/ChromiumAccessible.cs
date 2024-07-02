using System.Diagnostics;
using Mortise.Accessibility.Abstractions;
using Mortise.Accessibility.Abstractions.Options;

namespace Mortise.ChromiumAccessibility;

[Serializable]
public class ChromiumAccessible(ChromiumAccessibleContext context) : Accessible
{
    protected readonly ChromiumAccessibleContext Context = context ?? throw new ArgumentNullException(nameof(context));
    protected Lazy<ChromiumAccessibleMetadata> Metadata = new(context.GetMetadata);
    public IBrowserAccessible[]? Browsers { get; protected set; }

    public override void Record(object component)
    {
        throw new NotImplementedException();
    }

    public override AccessibleComponent? FindComponent(Accessible accessible)
    {
        throw new NotImplementedException();
    }

    public override Task<Process?> LaunchAsync(LaunchOptions options, int timeoutSeconds = 30)
    {
        throw new NotImplementedException();
    }

    public override Task<Process?> AttachAsync(AttachOptions options, int timeoutSeconds = 30)
    {
        throw new NotImplementedException();
    }

    public override Task<bool> CloseAsync(CloseOptions options, int timeoutSeconds = 30)
    {
        throw new NotImplementedException();
    }

    protected override string GenerateUniqueId()
    {
        throw new NotImplementedException();
    }
}