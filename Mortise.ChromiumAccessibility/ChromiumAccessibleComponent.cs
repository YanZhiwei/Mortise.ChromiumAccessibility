using Mortise.Accessibility.Abstractions;

namespace Mortise.ChromiumAccessibility;

public class ChromiumAccessibleComponent : AccessibleComponent, Accessibility.Abstractions.IAccessibleAction
{
    public void Click()
    {
        throw new NotImplementedException();
    }
}