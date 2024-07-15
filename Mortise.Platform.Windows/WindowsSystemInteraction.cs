using System.Drawing;
using Tenon.Infra.Windows.Win32;

namespace Mortise.Platform.Windows;

public class WindowsSystemInteraction : ISystemInteraction
{
    public IntPtr GetWindowHandle(Point point = default)
    {
        return Window.GetTop(point);
    }
}