namespace Mortise.ChromiumAccessibility.Models;

public sealed class InstalledChromium
{
    public required string Name { get; set; }
    public string Description { get; set; }
    public required Version Version { get; set; }
    public required string Path { get; set; }
}