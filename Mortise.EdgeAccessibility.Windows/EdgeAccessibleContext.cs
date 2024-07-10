using System.Diagnostics;
using System.Drawing;
using Mortise.BrowserAccessibility;

namespace Mortise.EdgeAccessibility.Windows;

public sealed class EdgeAccessibleContext : IBrowserAccessibleContext
{
    public Process[] GetRunningProcess()
    {
        throw new NotImplementedException();
    }

    public Rectangle GetBoundingRectangle()
    {
        throw new NotImplementedException();
    }

    public Rectangle GetRenderingBoundingRectangle()
    {
        throw new NotImplementedException();
    }

    public void SetMaximize()
    {
        throw new NotImplementedException();
    }

    public void SetMinimize()
    {
        throw new NotImplementedException();
    }

    public BrowserDescriptor GetDescriptor()
    {
        throw new NotImplementedException();
    }
}