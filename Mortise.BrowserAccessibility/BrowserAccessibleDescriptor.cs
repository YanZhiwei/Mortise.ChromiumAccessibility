using Mortise.Accessibility.Abstractions;

namespace Mortise.BrowserAccessibility;

public class BrowserAccessibleDescriptor : IAccessibleDescriptor
{
    public string ExecutablePath { get; set; }

    public HashSet<string> Profiles { get; set; }

    public Version Version { get; set; }

    public BrowserTypes BrowserType { get; set; }
    public string[] SupportedProcessNames { get; set; }
    public string IdentityString { get; set; }
}