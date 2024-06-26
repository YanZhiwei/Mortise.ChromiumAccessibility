using System.Diagnostics;
using System.Drawing;
using Mortise.Accessibility.Abstractions;

namespace Mortise.ChromiumAccessibility;

public abstract class ChromiumAccessibleMetadata : IAccessibleMetadata
{
    public string[] SupportedProcessNames { get; protected set; }
    public string IdentityString { get; protected set; }

    public abstract Process[] GetRunningProcess();

    public abstract IReadOnlySet<string> GetInstalled();


    /// <summary>
    ///     获取Chromium矩形框
    /// </summary>
    /// <returns></returns>
    public abstract Rectangle GetBoundingRectangle();


    /// <summary>
    ///     获取Chromium RenderWidget矩形框
    /// </summary>
    /// <returns></returns>
    public abstract Rectangle GetRenderWidgetBoundingRectangle();
}