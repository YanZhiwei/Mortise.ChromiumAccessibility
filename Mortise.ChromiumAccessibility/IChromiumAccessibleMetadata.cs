using Mortise.Accessibility.Abstractions;

namespace Mortise.ChromiumAccessibility;

public class ChromiumAccessibleMetadata : IAccessibleMetadata
{
    public string Name { get; set; }

    public string ExecutablePath { get; set; }

    public HashSet<string> Profiles { get; set; }

    public Version Version { get; set; }
    public string[] SupportedProcessNames { get; set; }
    public string IdentityString { get; set; }
}