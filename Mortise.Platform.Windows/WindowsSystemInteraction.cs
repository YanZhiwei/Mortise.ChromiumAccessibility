using System.Diagnostics;
using System.Drawing;
using Tenon.Infra.Windows.Win32;
using Process = System.Diagnostics.Process;

namespace Mortise.Platform.Windows;

public class WindowsSystemInteraction : ISystemInteraction
{
    public IntPtr GetWindowHandle(Point point = default)
    {
        return Window.GetTop(point);
    }

    public Process? GetProcess(Point point = default)
    {
        var handle = Window.GetTop(point);
        if (handle == IntPtr.Zero)
            return null;
        var processId = Window.GetProcessId(handle);
        return Process.GetProcessById((int)processId);
    }

    public Point ScreenPointToWebPoint(Point point)
    {
        var displayDevice = DisplayMonitor.FromPoint(point);
        Debug.WriteLine($"point:{point.ToString()}=>{displayDevice.ScaleX}");
        displayDevice.ScaleX = 2;
        displayDevice.ScaleY = 2;
        if (displayDevice == null) return point;
        var locationY = point.Y / displayDevice.ScaleY;
        float locationX = point.X;
        if (locationX < 0)
            locationX = (locationX + displayDevice.VirtualResolution.Width) / displayDevice.ScaleX;
        else if (locationX > displayDevice.VirtualResolution.Width)
            locationX = (locationX - displayDevice.VirtualResolution.Width) / displayDevice.ScaleX;
        return new Point((int)locationX, (int)locationY);
    }

    public Point WebPointToScreenPoint(Point point)
    {
        throw new NotImplementedException();
    }
}