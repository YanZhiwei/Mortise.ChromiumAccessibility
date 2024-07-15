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
}