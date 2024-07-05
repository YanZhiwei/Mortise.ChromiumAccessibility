using Mortise.ChromiumAccessibility.Puppeteer.Resources;

namespace Mortise.ChromiumAccessibility.Puppeteer;

internal sealed class ResourceDefaults
{
    public static string PluginScriptContent;

    static ResourceDefaults()
    {
        PluginScriptContent = Resource.tenonplugin;
    }
}