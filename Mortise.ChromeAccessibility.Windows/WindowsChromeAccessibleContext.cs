using System.Drawing;
using Microsoft.Win32;
using Mortise.BrowserAccessibility;
using Mortise.ChromiumAccessibility;
using Tenon.Infra.Windows.Win32;
using Process = System.Diagnostics.Process;

namespace Mortise.ChromeAccessibility.Windows;

public sealed class WindowsChromeAccessibleContext : IBrowserAccessibleContext
{
    public Process[] GetRunningProcess()
    {
        return Process.GetProcessesByName("chrome");
    }

    public Rectangle GetBoundingRectangle()
    {
        var mainWindowHandle = GetMainWindowHandle();
        if (mainWindowHandle == IntPtr.Zero)
            return Rectangle.Empty;
        var rectangle = Window.GetExtendedFrameBounds(mainWindowHandle);
        return rectangle ?? Rectangle.Empty;
    }

    public Rectangle GetRenderingBoundingRectangle()
    {
        var mainWindowHandle = GetMainWindowHandle();
        if (mainWindowHandle == IntPtr.Zero)
            return Rectangle.Empty;
        var renderWidgetHostHWnd = Window.FindEx(mainWindowHandle, "Chrome_RenderWidgetHostHWND");
        if (renderWidgetHostHWnd == IntPtr.Zero)
            return Rectangle.Empty;
        var rect = Window.GetRect(renderWidgetHostHWnd);
        if (rect == null || rect.Value.IsEmpty) return Rectangle.Empty;
        return new Rectangle(rect.Value.X, rect.Value.Y, rect.Value.Width, rect.Value.Height);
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
        var descriptor = new ChromiumDescriptor
        {
            SupportedProcessNames = ["chrome"],
            IdentityString = "chrome",
            ExecutablePath = GetExecutablePath(),
            Engine = BrowserEngine.Chromium,
            Branch = ChromiumBranch.Chrome
        };
        return descriptor;
    }

    private string? GetExecutablePath()
    {
        var path = Registry.GetValue(@"HKEY_CLASSES_ROOT\ChromeHTML\shell\open\command", null, null) as string;
        if (path != null)
        {
            var split = path.Split('\"');
            path = split.Length >= 2 ? split[1] : null;
        }

        if (path != null) return path;
        const string suffix = @"Google\Chrome\Application\chrome.exe";
        var prefixes = new[] { Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) };
        var programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
        var programFilesX86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
        if (programFilesX86 != programFiles)
        {
            prefixes = (string[])prefixes.Concat(new[] { programFiles });
        }
        else
        {
            if (Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion",
                    "ProgramW6432Dir", null) is string programFilesDirFromReg)
                prefixes = (string[])prefixes.Concat(new[] { programFilesDirFromReg });
        }

        prefixes = (string[])prefixes.Concat(new[] { programFilesX86 });
        path = prefixes.Select(prefix => Path.Combine(prefix, suffix)).FirstOrDefault(File.Exists);
        return path;
    }

    private IntPtr GetMainWindowHandle()
    {
        var chromeProcesses = Process.GetProcessesByName("chrome");
        foreach (var chromeProcess in chromeProcesses)
            if (chromeProcess.MainWindowHandle != IntPtr.Zero)
                return chromeProcess.MainWindowHandle;

        return IntPtr.Zero;
    }
}