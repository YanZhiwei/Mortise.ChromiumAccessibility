using Microsoft.Extensions.DependencyInjection;
using Mortise.ChromiumAccessibility.Configurations;

namespace Mortise.ChromiumAccessibility.Puppeteer.Extensions;

internal class PuppeteerAccessibleOptionsExtension(ChromiumAccessibleOptions options)
    : IChromiumAccessibleOptionsExtension
{
    private readonly ChromiumAccessibleOptions _options = options;

    public void AddAccessible(IServiceCollection services)
    {
        services.AddSingleton<ChromiumAccessible, PuppeteerAccessible>();
        services.AddSingleton<IBrowserAccessible, PuppeteerBrowserAccessible>();
        services.AddSingleton<IPageAccessible, PuppeteerPageAccessible>();
    }
}