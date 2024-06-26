using Mortise.Accessibility.Abstractions;

namespace Mortise.ChromiumAccessibility.Puppeteer;

[Serializable]
public sealed class PuppeteerChromiumAccessible : Accessible
{
    private readonly ChromiumAccessibleMetadata _metadata;

    public PuppeteerChromiumAccessible(ChromiumAccessibleMetadata metadata)
    {
        _metadata = metadata ?? throw new ArgumentNullException(nameof(metadata));
    }

    public override void Record(object component)
    {
        throw new NotImplementedException();
    }

    public override AccessibleComponent? FindComponent(Accessible accessible)
    {
        throw new NotImplementedException();
    }

    public override void Launch()
    {
        throw new NotImplementedException();
    }


    public override void Attach()
    {
        throw new NotImplementedException();
    }

    public override void Close()
    {
        throw new NotImplementedException();
    }

    protected override string GenerateUniqueId()
    {
        throw new NotImplementedException();
    }
}