using System.Diagnostics;
using System.Drawing;

namespace Mortise.ChromiumAccessibility;

public interface IAccessibleContext
{
    public Process[] GetRunningProcess();

    /// <summary>
    ///     获取Chromium矩形框
    /// </summary>
    /// <returns></returns>
    public Rectangle GetBoundingRectangle();

    /// <summary>
    ///     获取Chromium RenderWidget矩形框
    /// </summary>
    /// <returns></returns>
    public Rectangle GetRenderWidgetBoundingRectangle();

    public void SetMaximize();

    public void SetMinimize();

    public ChromiumAccessibleDescriptor GetMetadata();
}