namespace Mortise.ChromiumAccessibility.Configurations;

public sealed class ChromiumAccessibleOptions
{
    internal IList<IChromiumAccessibleOptionsExtension> AccessibleOptions { get; } =
        new List<IChromiumAccessibleOptionsExtension>();

    public ChromiumAccessibleMetadata Metadata { get; set; }
    public void RegisterAccessible(IChromiumAccessibleOptionsExtension accessibleOptionsExtension)
    {
        if (accessibleOptionsExtension == null)
            throw new ArgumentNullException(nameof(accessibleOptionsExtension));

        AccessibleOptions.Add(accessibleOptionsExtension);
    }
}