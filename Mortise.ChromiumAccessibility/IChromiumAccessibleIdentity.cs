using Mortise.Accessibility.Abstractions;

namespace Mortise.ChromiumAccessibility;

public interface IChromiumAccessibleIdentity
{
    public IAccessibleMetadata Metadata { get; }
}