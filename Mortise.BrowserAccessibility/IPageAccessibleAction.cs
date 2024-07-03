namespace Mortise.BrowserAccessibility;

public interface IPageAccessibleAction
{
    public bool IsActive { get; }

    public bool IsReady { get; }

    public string Title { get; }

    public string Url { get; }

    public Task<bool> SetActivateAsync(bool bringWindowToFront = false);

    public Task<bool> CloseAsync();

    public Task<bool> GoBackAsync();

    public Task<bool> GoForwardAsync();

    public Task<bool> ReloadAsync();
}