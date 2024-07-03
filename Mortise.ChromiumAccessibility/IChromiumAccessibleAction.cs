using System.Collections.Concurrent;
using Mortise.BrowserAccessibility;

namespace Mortise.ChromiumAccessibility;

public interface IChromiumAccessibleAction
{
    ConcurrentDictionary<SupportedBrowser, List<IBrowserAccessibleAction>> BrowserAccessible { get; }
    //Task<IBrowserAccessibleAction?> LaunchAsync(LaunchOptions options, int timeoutSeconds = 30);
}