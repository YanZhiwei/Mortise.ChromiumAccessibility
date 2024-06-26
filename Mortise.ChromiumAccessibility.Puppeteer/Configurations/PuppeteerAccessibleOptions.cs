using Mortise.ChromiumAccessibility.Configurations;
using Mortise.ChromiumAccessibility.Puppeteer.Extensions;

namespace Mortise.ChromiumAccessibility.Puppeteer.Configurations;

public static class PuppeteerAccessibleOptions
{
    public static ChromiumAccessibleOptions AddPuppeteerAccessible(this ChromiumAccessibleOptions options)
    {
        if (options == null)
            throw new ArgumentNullException(nameof(options));
        options.RegisterAccessible(new PuppeteerAccessibleOptionsExtension(options));
        return options;
    }
}