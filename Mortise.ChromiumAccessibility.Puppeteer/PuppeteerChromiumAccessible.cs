using Mortise.Accessibility.Abstractions;

namespace Mortise.ChromiumAccessibility.Puppeteer;

[Serializable]
public sealed class PuppeteerChromiumAccessible : Accessible
{
    private readonly ChromiumAccessibleContext _context;

    public PuppeteerChromiumAccessible(ChromiumAccessibleContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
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