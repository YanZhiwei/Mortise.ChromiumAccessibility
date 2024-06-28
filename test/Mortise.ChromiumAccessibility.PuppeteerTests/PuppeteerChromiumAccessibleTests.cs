using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Mortise.Accessibility.Abstractions;
using Mortise.ChromeAccessibility.Windows;
using Mortise.ChromiumAccessibility.Puppeteer;
using Mortise.ChromiumAccessibility.Puppeteer.Options;

namespace Mortise.ChromiumAccessibility.PuppeteerTests;

[TestClass]
public class PuppeteerChromiumAccessibleTests
{
    private readonly IServiceProvider _serviceProvider;

    public PuppeteerChromiumAccessibleTests()
    {
        _serviceProvider = new ServiceCollection()
            .AddLogging(loggingBuilder => loggingBuilder.SetMinimumLevel(LogLevel.Debug))
            .AddSingleton<Accessible, PuppeteerChromiumAccessible>()
            .AddSingleton<ChromiumAccessibleContext, ChromeAccessibleContext>()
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
            var accessible = scope.ServiceProvider.GetRequiredService<Accessible>();
            var process = await accessible.LaunchAsync(new PuppeteerLaunchOptions
            {
                IgnoreHttpsErrors = true
            });
            Assert.IsNotNull(process);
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