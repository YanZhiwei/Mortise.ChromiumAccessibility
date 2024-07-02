using System.Collections.Concurrent;
using Mortise.ChromiumAccessibility.Options;

namespace Mortise.ChromiumAccessibility;

public interface IAccessibleAction
{
    ConcurrentDictionary<SupportedBrowser, List<IBrowserAccessible>> BrowserAccessible { get; }
    Task<IBrowserAccessible?> LaunchAsync(LaunchOptions options, int timeoutSeconds = 30);
}