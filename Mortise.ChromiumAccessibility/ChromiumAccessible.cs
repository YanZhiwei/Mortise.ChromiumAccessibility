using Mortise.Accessibility.Abstractions;
using Mortise.BrowserAccessibility;
using Mortise.BrowserAccessibility.Options;

namespace Mortise.ChromiumAccessibility;

[Serializable]
public class ChromiumAccessible : Accessible
{
    private readonly IChromiumAccessibleAction _accessibleAction;
    private readonly IAccessibleContext _context;
    private Lazy<ChromiumAccessibleDescriptor> _descriptor;

    public ChromiumAccessible(IAccessibleContext context, IChromiumAccessibleAction accessibleAction,
        AccessibleDetector detector)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _accessibleAction = accessibleAction ?? throw new ArgumentNullException(nameof(accessibleAction));
        Detector = detector ?? throw new ArgumentNullException(nameof(detector));
        _descriptor = new Lazy<ChromiumAccessibleDescriptor>(() => _context.GetMetadata());
    }


    public override void Record(object component)
    {
        throw new NotImplementedException();
    }

    public override AccessibleComponent? FindComponent(Accessible accessible)
    {
        throw new NotImplementedException();
    }


    protected override string GenerateUniqueId()
    {
        throw new NotImplementedException();
    }

    public async Task<IBrowserAccessibleAction?> LaunchAsync(LaunchOptions options, int timeoutSeconds = 30)
    {
        if (string.IsNullOrEmpty(options.ExecutablePath))
            options.ExecutablePath = _descriptor.Value.ExecutablePath;
        return await _accessibleAction.LaunchAsync(options, timeoutSeconds);
    }

    public async Task<IPageAccessibleAction[]?> GetPagesByTitleAsync(string title)
    {
        var browsers = _accessibleAction.BrowserAccessible.SelectMany(c => c.Value).ToArray();
        if (browsers?.Any() ?? false)
        {
            var pages = new List<IPageAccessibleAction>();
            foreach (var browser in browsers)
            {
                if (browser.IsConnected == false) continue;
                var pagesByBrowser = await browser.GetPagesAsync();
                if (pagesByBrowser != null)
                    pages.AddRange(pagesByBrowser);
            }

            return await pages.ToAsyncEnumerable()
                .WhereAwait(async c => (await c.GetTitleAsync())?.Equals(title) ?? false)
                .ToArrayAsync();
        }

        return null;
    }
}