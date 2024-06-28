using System.Diagnostics;
using Mortise.Accessibility.Abstractions;
using Mortise.ChromiumAccessibility.Puppeteer.Options;
using PuppeteerSharp;

namespace Mortise.ChromiumAccessibility.Puppeteer;

[Serializable]
public sealed class PuppeteerChromiumAccessible : Accessible
{
    private readonly ChromiumAccessibleContext _context;
    private Lazy<ChromiumAccessibleMetadata> _metadata;

    public PuppeteerChromiumAccessible(ChromiumAccessibleContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _metadata = new Lazy<ChromiumAccessibleMetadata>(() => _context.GetMetadata());
    }

    public override void Record(object component)
    {
        throw new NotImplementedException();
    }

    public override AccessibleComponent? FindComponent(Accessible accessible)
    {
        throw new NotImplementedException();
    }

    public override async Task<Process> LaunchAsync<T>(T options)
    {
        if (options is not PuppeteerLaunchOptions puppeteerLaunchOptions)
            throw new NotSupportedException(nameof(options));
        var browser = await PuppeteerSharp.Puppeteer.LaunchAsync(
                new LaunchOptions
                {
                    Headless = puppeteerLaunchOptions.Headless,
                    IgnoreHTTPSErrors = puppeteerLaunchOptions.IgnoreHttpsErrors,
                    ExecutablePath = _metadata.Value.ExecutablePath
                })
            .ConfigureAwait(false);
        return browser.Process;
    }

    public override Task<Process> AttachAsync<T>(T options)
    {
        throw new NotImplementedException();
    }

    public override Task<bool> CloseAsync()
    {
        throw new NotImplementedException();
    }


    protected override string GenerateUniqueId()
    {
        throw new NotImplementedException();
    }
}