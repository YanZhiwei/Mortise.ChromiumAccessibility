using System.Diagnostics;
using System.Drawing;

namespace Mortise.ChromiumAccessibility;

public abstract class ChromiumAccessibleContext
{
    public abstract Process[] GetRunningProcess();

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

    public abstract void SetMaximize();

    public abstract void SetMinimize();

    public abstract ChromiumAccessibleMetadata GetMetadata();
}