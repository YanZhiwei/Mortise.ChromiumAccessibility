using System.Diagnostics;

namespace Mortise.BrowserAccessibility;

public interface IBrowserAccessibleAction
{
    public Process Process { get; }
    public string UniqueId { get; }
    public Task<IPageAccessibleAction[]?> GetAllAsync();
    public Task<IPageAccessibleAction> NewAsync(string url);
    public Task<IPageAccessibleAction> GetActiveAsync();
    public Task<bool> CloseAsync();

    Task<IBrowserAccessibleAction?> LaunchAsync(LaunchOptions options, int timeoutSeconds = 30);
}