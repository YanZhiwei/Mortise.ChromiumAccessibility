using System.Diagnostics;

namespace Mortise.ChromiumAccessibility;

public interface IBrowserAccessible
{
    public Process Process { get; }
    public string UniqueId { get; }
    public Task<IPageAccessible[]?> GetAllAsync();
    public Task<IPageAccessible> NewAsync(string url);
    public Task<IPageAccessible> GetActiveAsync();
    public Task<bool> CloseAsync();
}