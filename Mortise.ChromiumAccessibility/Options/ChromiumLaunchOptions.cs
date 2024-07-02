using Mortise.Accessibility.Abstractions.Options;

namespace Mortise.ChromiumAccessibility.Options;

public class ChromiumLaunchOptions : LaunchOptions
{
    public bool Headless { get; set; }
}