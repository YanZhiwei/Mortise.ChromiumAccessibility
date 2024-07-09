using Mortise.Accessibility.Abstractions;

namespace Mortise.BrowserAccessibility;

public class BrowserAccessible : Accessible
{
    protected readonly IBrowserAccessibleContext Context;
    protected BrowserAccessibleDescriptor Descriptor;
    protected BrowserAccessible(IBrowserAccessibleContext context)
    {
        Context = context ?? throw new ArgumentNullException(nameof(context));
        Descriptor = context.GetDescriptor();
    }
    public override void Record(object component)
    {
    }

    public override AccessibleComponent? FindComponent(Accessible accessible)
    {
        return null;
    }
}