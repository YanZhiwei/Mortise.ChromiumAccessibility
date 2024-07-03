using System.Collections.Concurrent;
using Mortise.BrowserAccessibility;
using Mortise.BrowserAccessibility.Options;

namespace Mortise.ChromiumAccessibility;

public interface IChromiumAccessibleAction
{
    ConcurrentDictionary<SupportedBrowser, List<IBrowserAccessibleAction>> BrowserAccessible { get; }
    Task<IBrowserAccessibleAction?> LaunchAsync(LaunchOptions options, int timeoutSeconds = 30);
}