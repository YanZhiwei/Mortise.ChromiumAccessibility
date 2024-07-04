namespace Mortise.BrowserAccessibility;

public interface IPageAccessibleAction
{
    public bool IsActive { get; }

    public bool IsReady { get; }

    public string Url { get; }

    public Task<string> GetTitleAsync();

    public Task SetActivateAsync();

    public Task GotoAsync(string url);

    public Task CloseAsync();

    public Task<bool> GoBackAsync();

    public Task<bool> GoForwardAsync();

    public Task<bool> ReloadAsync();
}