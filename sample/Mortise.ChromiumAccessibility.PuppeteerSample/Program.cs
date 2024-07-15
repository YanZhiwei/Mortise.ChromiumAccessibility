using Microsoft.Extensions.DependencyInjection;
using Mortise.Accessibility.Highlighter.Abstractions;
using Mortise.Accessibility.Highlighter.Windows;
using Mortise.ChromeAccessibility.Windows;
using Mortise.ChromiumAccessibility.Extensions;
using Mortise.ChromiumAccessibility.Puppeteer.Configurations;
using Mortise.Platform.Windows;
using Tenon.Serialization.Json.Extensions;

namespace Mortise.ChromiumAccessibility.PuppeteerSample;

internal static class Program
{
    /// <summary>
    ///     The main entry point for the application.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        Application.SetHighDpiMode(HighDpiMode.SystemAware);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        var services = new ServiceCollection();
        ConfigureServices(services);
        var serviceProvider = services.BuildServiceProvider();
        using (serviceProvider)
        {
            var form1 = serviceProvider.GetRequiredService<Form1>();
            Application.Run(form1);
        }
    }

    private static void ConfigureServices(ServiceCollection services)
    {
        services.AddScoped<Form1>();
        services.AddSystemTextJsonSerializer();
        services.AddSingleton<IHighlightRectangle, WindowsHighlightRectangle>();
        services.AddChromiumAccessible(option =>
        {
            option.AccessibleContext = new WindowsChromeAccessibleContext();
            option.SystemInteraction = new WindowsSystemInteraction();
            option.UsePuppeteerAccessible();
        });
    }
}