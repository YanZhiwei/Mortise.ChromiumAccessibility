using Microsoft.Extensions.DependencyInjection;
using Mortise.Accessibility.Abstractions;
using Mortise.BrowserAccessibility;
using Mortise.ChromiumAccessibility.Configurations;

namespace Mortise.ChromiumAccessibility.Puppeteer.Extensions;

internal class PuppeteerAccessibleOptionsExtension(ChromiumAccessibleOptions options)
    : IChromiumAccessibleOptionsExtension
{
    private readonly ChromiumAccessibleOptions _options = options;

    public void AddAccessible(IServiceCollection services)
    {
        services.AddSingleton<AccessibleDetector, PuppeteerAccessibleDetector>();
        services.AddSingleton<IChromiumAccessibleAction, PuppeteerAccessibleAction>();
        services.AddSingleton<IBrowserAccessibleAction, PuppeteerBrowserAccessible>();
        services.AddSingleton<IPageAccessibleAction, PuppeteerPageAccessible>();
    }
}