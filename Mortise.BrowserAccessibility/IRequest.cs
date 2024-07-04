namespace Mortise.BrowserAccessibility;

public interface IRequest
{
    public IResponse Response { get; }

    public string Id { get; }

    public bool IsNavigationRequest { get; }

    IRequest[] RedirectChain { get; }

    public string FailureText { get; }

    Task BeforeRequestingAsync();
}