namespace Mortise.BrowserAccessibility;

public abstract class Request<TResponse>
    : IRequest
    where TResponse : IResponse

{
    public IResponse Response { get; }
    public string Id { get; }
    public bool IsNavigationRequest { get; }
    public IRequest[] RedirectChain { get; }
    public string FailureText { get; }

    public Task BeforeRequestingAsync()
    {
        throw new NotImplementedException();
    }
}