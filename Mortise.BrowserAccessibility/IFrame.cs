namespace Mortise.BrowserAccessibility;

public interface IFrame
{
    IFrame? ParentFrame { get; }
    public string Name { get; }
    public string Src { get; }
    public string Id { get; }
    IReadOnlyList<IFrame> ChildFrames { get; }
    Task<string> ContentAsync();
}