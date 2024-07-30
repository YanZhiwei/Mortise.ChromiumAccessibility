using System.Collections.Concurrent;
using Mortise.Accessibility.Abstractions;
using Mortise.Accessibility.Highlighter.Abstractions;
using Mortise.Browser.Platform;
using Mortise.BrowserAccessibility;
using Mortise.ChromiumAccessibility.Puppeteer;
using Mortise.ChromiumAccessibility.Puppeteer.Options;
using Tenon.Infra.Windows.Form.Common;
using Tenon.Infra.Windows.Win32;
using Tenon.Infra.Windows.Win32.Hooks;
using Tenon.Serialization.Abstractions;
using Point = System.Drawing.Point;
using Process = System.Diagnostics.Process;

namespace Mortise.ChromiumAccessibility.PuppeteerSample;

public partial class Form1 : Form
{
    private static readonly object SyncRoot = new();
    protected static readonly ManualResetEvent Mre = new(true);
    private readonly PuppeteerAccessible _accessible;
    private readonly Dictionary<string, Point> _elecFromPoints = new();
    private readonly string[] _ignoreProcessNames;
    private readonly ISerializer _serializer;
    private readonly ISystemInteraction _systemInteraction;
    private readonly IHighlightRectangle _windowsHighlight;
    protected readonly ConcurrentStack<MouseEventArgs> MouseDownQueue = new();
    protected readonly ConcurrentStack<MouseEventArgs> MouseMoveQueue = new();
    private IBrowserAccessibleAction? _browser;
    private Point _eleFromPoint;
    private bool _isLeftControl;
    private IPageAccessibleAction? _page;
    private bool _shutdown;
    protected Thread? WorkerThread;

    public Form1(ChromiumAccessible accessible, ISerializer serializer, IHighlightRectangle highlightRectangle,
        ISystemInteraction systemInteraction)
    {
        _serializer = serializer ?? throw new ArgumentNullException(nameof(serializer));
        _windowsHighlight = highlightRectangle;
        _systemInteraction = systemInteraction;
        accessible = accessible ?? throw new ArgumentNullException(nameof(accessible));
        if (accessible is PuppeteerAccessible puppeteerAccessible)
            _accessible = puppeteerAccessible;
        else
            throw new NotSupportedException(nameof(accessible));
        InitializeComponent();
        //_elecFromPoints.Add("http://www.baidu.com", new Point
        //{
        //    Y = 239,
        //    X = 904
        //});
        _elecFromPoints.Add("http://www.baidu.com", new Point
        {
            Y = (700 - 293) / 2,
            X = (-2088 + 2880) / 2
        });
        _elecFromPoints.Add("https://seleniumbase.io/w3schools/iframes", new Point
        {
            Y = 236,
            X = 1050
        });
        _eleFromPoint = _elecFromPoints["http://www.baidu.com"];
        _ignoreProcessNames = [Process.GetCurrentProcess().ProcessName, "devenv"];
    }

    private async void button1_Click(object sender, EventArgs e)
    {
        _browser = await _accessible.LaunchAsync(new PuppeteerLaunchOptions
        {
            IgnoreHttpsErrors = true
        });
        if (_browser == null)
        {
            AddLog("Launch failed.");
            return;
        }

        _page = await _browser.NewPageAsync();
        await _page.GotoAsync("https://www.baidu.com");
        var pageTitle = await _page.GetTitleAsync();
        AddLog($"GoToAsync title:{pageTitle}");
    }

    private void AddLog(string message)
    {
        listBox1.UIBeginThread(ls => ls.AddItemSelected($"{DateTime.Now:HH:mm:ss} {message}"));
    }

    private async void button2_Click(object sender, EventArgs e)
    {
        await _browser.CloseAsync();
    }

    private void button3_Click(object sender, EventArgs e)
    {
        //var script = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Script", "tenon.js"));
        //var result = _page.InjectScriptTagAsync(new AddTagOptions
        //{
        //    Id = "formartStr",
        //    Content = script
        //}).ConfigureAwait(false).GetAwaiter().GetResult();
        //AddLog($"InjectScript Result:{result}");
    }

    private void button4_Click(object sender, EventArgs e)
    {
        //var output = _page.EvaluateExpressionAsync<string>("formartStr('hello')").ConfigureAwait(false).GetAwaiter()
        //    .GetResult();
        //var result = _page.EvaluateExpressionAsync(new PerformRequest<string>
        //{
        //    FunctionName = "formartStr",
        //    FunctionParameter = "hello"
        //}).ConfigureAwait(false).GetAwaiter().GetResult();
        //AddLog($"EvaluateFunction Result: {result}");
    }

    private void button5_Click(object sender, EventArgs e)
    {
        //var result = _page.IsReadyAsync().GetAwaiter().GetResult();
        //AddLog($"IsReady Result: {result}");
    }

    private void button6_Click(object sender, EventArgs e)
    {
        //var result = _page.IsActiveAsync().GetAwaiter().GetResult();
        //AddLog($"IsActive Result: {result}");
    }

    private void button7_Click(object sender, EventArgs e)
    {
        //_page.BringToFrontAsync().GetAwaiter().GetResult();
    }

    private async void button8_Click(object sender, EventArgs e)
    {
        var pages = await _browser.GetPagesByTitleAsync("google");
        if (pages?.Any() ?? false)
            foreach (var page in pages)
            {
                var title = await page.GetTitleAsync();
                AddLog($"search page title:{title}");
            }
    }

    private void button9_Click(object sender, EventArgs e)
    {
        //var pages = _browser.GetPagesByUrlAsync("https://www.google.com.hk/search?q*").GetAwaiter().GetResult();
        //if (pages?.Any() ?? false)
        //{
        //    foreach (var page in pages)
        //    {
        //        AddLog($"search page url:{page.Url}");
        //    }
        //}
    }

    private void button10_Click(object sender, EventArgs e)
    {
        //Point point = new Point((int)numericUpDown1.Value, (int)numericUpDown2.Value);
        //IBrowser connectBrowser = WindowsPuppeteer.AttachToAsync(point).ConfigureAwait(false).GetAwaiter().GetResult();
        //if (connectBrowser != null)
        //{
        //    AddLog($"from point:{point} connectBrowser succeeded.");
        //    var page = _browser.NewPageAsync().ConfigureAwait(false).GetAwaiter().GetResult();
        //    page.GoToAsync("https://twitter.com/home").ConfigureAwait(false).GetAwaiter().GetResult();
        //}
        //else
        //{
        //    AddLog($"from point:{point} connectBrowser failed.");
        //}
    }

    private void button11_Click(object sender, EventArgs e)
    {
        //var script = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Script", "tenonplugin.js"));
        //var result = _page.InjectScriptTagAsync(new AddTagOptions
        //{
        //    Id = "tenon_call_plugin",
        //    Content = script
        //}).ConfigureAwait(false).GetAwaiter().GetResult();
        //AddLog($"Inject plugin script Result:{result}");
    }

    private void button12_Click(object sender, EventArgs e)
    {
        //try
        //{
        //    var result = _page.EvaluateFunctionAsync(new PluginPerformRequest<string>
        //    {
        //        FunctionName = "pingTab",
        //        FunctionParameter = "hello"
        //    }).ConfigureAwait(false).GetAwaiter().GetResult();
        //    AddLog($"pingTab Result: {result}");
        //}
        //catch (Exception ex)
        //{
        //    AddLog($"pingTab failed,error: {ex.Message}");
        //}
    }

    private async void button13_Click(object sender, EventArgs e)
    {
        try
        {
            _windowsHighlight.Hide();
            var domRectResult = await _page.ElementFromPointAsync(_eleFromPoint);
            var domRectangle = domRectResult?.Ok == false || domRectResult?.Result == null
                ? Rectangle.Empty
                : new Rectangle(domRectResult.Result.BoundingRect.X * 2 - 2880, domRectResult.Result.BoundingRect.Y * 2 + 293,
                    domRectResult.Result.BoundingRect.Width * 2,
                    domRectResult.Result.BoundingRect.Height * 2);
            _windowsHighlight.SetLocation(domRectangle, "test");
            AddLog($"elementFromPoint Result: {_serializer.SerializeObject(domRectangle)}");
        }
        catch (Exception ex)
        {
            AddLog($"elementFromPoint failed,error: {ex.Message}");
        }
    }

    private void button14_Click(object sender, EventArgs e)
    {
        var json = _serializer.SerializeObject(new PingResponse
        {
            Frame = null,
            Result = "hello world"
        });
        AddLog(json);
    }

    private async void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (sender is ComboBox comboBox)
        {
            var key = comboBox.SelectedItem?.ToString();
            if (key != null && _page != null)
            {
                await _page.GotoAsync(key);
                _eleFromPoint = _elecFromPoints[key];
            }
        }
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        comboBox1.SelectedIndex = 0;
    }

    private void button15_Click(object sender, EventArgs e)
    {
        var json = _serializer.SerializeObject(new PingResponse
        {
            Frame = null,
            Result = "hello world"
        });
        AddLog(json);
    }

    private async void button16_Click(object sender, EventArgs e)
    {
        var result = await _page.Ping();
        AddLog($"Ping Result:{result}");
    }

    private async void button17_Click(object sender, EventArgs e)
    {
        var activePage = await _browser.GetActivePageAsync();
        if (activePage == null)
            AddLog("get active page failed");
        else
            AddLog($"get active page:{activePage.Url}");
    }

    private void button18_Click(object sender, EventArgs e)
    {
        lock (SyncRoot)
        {
            _shutdown = true;
            MouseHook.Install();
            KeyboardHook.Install();
            MouseHook.MouseMove += Hook_MouseMove;
            MouseHook.LeftButtonDown += Hook_MouseDown;
            MouseHook.RightButtonDown += Hook_MouseDown;
            MouseHook.LeftButtonUp += Hook_ButtonUp;
            MouseHook.RightButtonUp += Hook_ButtonUp;
            KeyboardHook.KeyDown += Hook_KeyDown;
            KeyboardHook.KeyUp += Hook_KeyUp;
            if (WorkerThread == null)
            {
                WorkerThread = new Thread(ThreadProcedure)
                {
                    Priority = ThreadPriority.AboveNormal,
                    IsBackground = true
                };
                WorkerThread.SetApartmentState(ApartmentState.STA);
            }

            WorkerThread.Start();
            Mre.Set();
        }
    }

    private void ThreadProcedure(object? obj)
    {
        var currentPosition = Cursor.Position;
        MouseMoveQueue.Push(
            new MouseEventArgs(MouseButtons.None, 0, currentPosition.X, currentPosition.Y, 0));
        while (_shutdown)
            try
            {
                Mre.WaitOne(); //µÈ´ýÐÅºÅ
                AccessibleComponent? element;
                //if (MouseDownQueue.TryPop(out var ee))
                //{
                //    MouseMoveQueue.Clear();
                //    MouseDownQueue.Clear();
                //    if (ee.Location.IsEmpty)
                //    {
                //        _windowsHighlight.Hide();
                //        continue;
                //    }

                //    if (_isLeftControl)
                //    {
                //        element = ElementFromPointAsync(ee.Location).ConfigureAwait(false).GetAwaiter().GetResult();
                //        if (element is { BoundingRectangle.IsEmpty: false })
                //        {
                //            _windowsHighlight.SetLocation(element.BoundingRectangle, element.ControlType.ToString());
                //            _accessible.Record(element.NativeElement);
                //            var jsonString = _serializer.SerializeObject(_accessible);
                //            AddLog($"capture element:{jsonString}");
                //        }
                //        else
                //        {
                //            _windowsHighlight.Hide();
                //        }
                //    }
                //}

                if (MouseMoveQueue.TryPop(out var e))
                {
                    MouseMoveQueue.Clear();
                    if (e.Location.IsEmpty) continue;
                    var handle = _systemInteraction.GetWindowHandle(e.Location);
                    AddLog($"handle:{handle}");
                    element = ElementFromPointAsync(e.Location).ConfigureAwait(false).GetAwaiter().GetResult();
                    if (element == null || element.BoundingRectangle.IsEmpty)
                    {
                        _windowsHighlight.Hide();
                        continue;
                    }

                    _windowsHighlight.SetLocation(element.BoundingRectangle, element.ControlType.ToString());
                }
            }
            catch
            {
                // ignored
            }
    }

    private async Task<AccessibleComponent?> ElementFromPointAsync(Point location)
    {
        var hwNd = Window.Get(location);
        if (hwNd == IntPtr.Zero) return null;
        var higherProcessName = Process.GetProcessById((int)Window.GetProcessId(hwNd)).ProcessName;
        if (_ignoreProcessNames.Contains(higherProcessName, StringComparer.OrdinalIgnoreCase))
            return null;
        var hoveredElement = await _accessible.Detector.FromPointAsync(location);
        return hoveredElement;
    }

    private void Hook_ButtonUp(object? sender, MouseEventArgs e)
    {
        _isLeftControl = false;
        MouseDownQueue.Clear();
    }

    private void Hook_KeyUp(object? sender, KeyEventArgs e)
    {
        _isLeftControl = false;
        MouseDownQueue.Clear();
    }

    private void Hook_KeyDown(object? sender, KeyEventArgs e)
    {
        _isLeftControl = true;
    }

    private void Hook_MouseDown(object? sender, MouseEventArgs e)
    {
        MouseDownQueue.Push(e);
    }

    private void Hook_MouseMove(object? sender, MouseEventArgs e)
    {
        MouseMoveQueue.Push(e);
    }

    private void button19_Click(object sender, EventArgs e)
    {
        lock (SyncRoot)
        {
            _shutdown = false;
            _windowsHighlight.Hide();
            WorkerThread?.Interrupt();
            WorkerThread = null;
            MouseMoveQueue.Clear();
            MouseDownQueue.Clear();
            MouseHook.MouseMove -= Hook_MouseMove;
            MouseHook.LeftButtonDown -= Hook_MouseDown;
            MouseHook.RightButtonDown -= Hook_MouseDown;
            MouseHook.LeftButtonUp -= Hook_ButtonUp;
            MouseHook.RightButtonUp -= Hook_ButtonUp;
            KeyboardHook.KeyDown -= Hook_KeyDown;
            KeyboardHook.KeyUp -= Hook_KeyUp;
            MouseHook.Uninstall();
            KeyboardHook.Uninstall();
        }
    }

    private void button20_Click(object sender, EventArgs e)
    {
        //foreach (var screen in Screen.AllScreens)
        //{
        //    AddLog($"{screen.DeviceName} {screen.Bounds.Width}x{screen.Bounds.Height}");
        //    AddLog($"{screen.Primary} {screen.WorkingArea.Width}x{screen.WorkingArea.Height}");
        //    AddLog($"{screen.Bounds.Width}x{screen.Bounds.Height}");
        //    float dpiX = screen.Bounds.Width / screen.WorkingArea.Width;
        //    float dpiY = screen.Bounds.Height / screen.WorkingArea.Height;
        //    AddLog($"{dpiX}x{dpiY}");
        //}
        var devices = DisplayMonitor.GetDisplayDevices();
        foreach (var device in devices)
        {
            AddLog(Name + device.Name);
            AddLog(device.ScaleX + "x" + device.ScaleY);
        }
    }
}

public sealed class PingResponse : Response<string>
{
}