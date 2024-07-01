using System.Diagnostics;
using Mortise.Accessibility.Abstractions;

namespace Mortise.ChromiumAccessibility;

[Serializable]
public class ChromiumAccessible(ChromiumAccessibleContext context) : Accessible
{
    protected readonly ChromiumAccessibleContext Context = context ?? throw new ArgumentNullException(nameof(context));

    public override void Record(object component)
    {
        throw new NotImplementedException();
    }

    public override AccessibleComponent? FindComponent(Accessible accessible)
    {
        throw new NotImplementedException();
    }

    public override Task<Process> LaunchAsync<T>(T options)
    {
        throw new NotImplementedException();
    }

    public override Task<Process> AttachAsync<T>(T options)
    {
        throw new NotImplementedException();
    }

    public override Task<bool> CloseAsync()
    {
        throw new NotImplementedException();
    }

    protected override string GenerateUniqueId()
    {
        throw new NotImplementedException();
    }
}