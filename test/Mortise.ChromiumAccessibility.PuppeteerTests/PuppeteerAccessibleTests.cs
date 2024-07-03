using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Mortise.Accessibility.Abstractions;
using Mortise.BrowserAccessibility;
using Mortise.ChromeAccessibility.Windows;
using Mortise.ChromiumAccessibility.Extensions;
using Mortise.ChromiumAccessibility.Puppeteer;
using Mortise.ChromiumAccessibility.Puppeteer.Configurations;
using Mortise.ChromiumAccessibility.Puppeteer.Options;

namespace Mortise.ChromiumAccessibility.PuppeteerTests;

[TestClass]
public class PuppeteerAccessibleTests
{
    private readonly IServiceProvider _serviceProvider;

    public PuppeteerAccessibleTests()
    {
        _serviceProvider = new ServiceCollection()
            .AddLogging(loggingBuilder => loggingBuilder.SetMinimumLevel(LogLevel.Debug))
            .AddChromiumAccessible(option =>
            {
                option.AddPuppeteerAccessible();
                option.Context = new ChromeAccessibleContext();
            })
            .BuildServiceProvider();
    }

    [TestMethod]
    public void PuppeteerChromiumAccessibleTest()
    {
        Assert.Fail();
    }

    [TestMethod]
    public void RecordTest()
    {
        Assert.Fail();
    }

    [TestMethod]
    public void FindComponentTest()
    {
        Assert.Fail();
    }

    [TestMethod]
    public async Task LaunchTest()
    {
        using (var scope = _serviceProvider.CreateScope())
        {
            var accessible = scope.ServiceProvider.GetRequiredService<IBrowserAccessibleAction>();
            if (accessible is PuppeteerBrowserAccessible browserAccessibleAction)
            {
                var browserAccessible = await browserAccessibleAction.LaunchAsync(new PuppeteerLaunchOptions
                {
                    IgnoreHttpsErrors = true
                });
                Assert.IsNotNull(browserAccessible);

            }
        }
    }

    [TestMethod]
    public void AttachTest()
    {
        Assert.Fail();
    }

    [TestMethod]
    public void CloseTest()
    {
        Assert.Fail();
    }
}