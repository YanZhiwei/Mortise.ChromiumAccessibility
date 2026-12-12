<h1 align="center">Mortise.ChromiumAccessibility</h1>

<p align="center">
  用屏幕坐标定位 Chromium 页面里的真实 DOM 元素
</p>

<p align="center">
  <a href="https://www.nuget.org/packages/Mortise.ChromiumAccessibility"><img src="https://img.shields.io/nuget/vpre/Mortise.ChromiumAccessibility?label=nuget&color=004880" alt="NuGet" /></a>
  <a href="https://github.com/YanZhiwei/Mortise.ChromiumAccessibility/actions/workflows/dotnet.yml"><img src="https://github.com/YanZhiwei/Mortise.ChromiumAccessibility/actions/workflows/dotnet.yml/badge.svg?branch=dev" alt="Build" /></a>
  <img src="https://img.shields.io/github/license/YanZhiwei/Mortise.ChromiumAccessibility" alt="License" />
  <img src="https://img.shields.io/badge/.NET-8.0-512BD4" alt=".NET 8" />
</p>

<p align="center">
  <b>简体中文</b> · <a href="README.en.md">English</a>
</p>

> **项目状态：早期预览（0.0.1-alpha）**。浏览器启动、页面操作与 `elementFromPoint` 已经可用；元素录制、重定位与「附着到已运行浏览器」仍在建设中，公开 API 可能随版本调整。

## 简介

Mortise.ChromiumAccessibility 是 [Mortise](https://github.com/YanZhiwei/Mortise) 无障碍自动化框架的 Chromium 浏览器提供程序。它把「屏幕上的一个点」变成「页面里的一个 DOM 元素」，并把结果整理成与桌面控件一致的模型，供 RPA 录制、元素拾取、页面高亮和自动化测试使用。

桌面应用可以通过 Windows UI Automation 直接拿到光标下的控件；但浏览器把整个页面绘制在一个 `Chrome_RenderWidgetHostHWND` 里，UIA 只能看到一整块画布。本库换了一条路径：

1. 用 Win32 找到浏览器窗口和页面渲染区域；
2. 把物理屏幕坐标换算成页面 CSS 坐标；
3. 通过 PuppeteerSharp（CDP）执行 `document.elementFromPoint`，逐层进入 iframe 命中真实元素；
4. 再把元素矩形换算回屏幕坐标，并映射为 `AccessibleControlType`。

因此它既保留了「按坐标拾取」的使用方式，又拿得到 DOM 层的标签、矩形和稳定标识。

## 特性

- **屏幕坐标 → DOM 元素**：给定屏幕坐标，返回光标下真实的标签名、矩形与稳定 `customid`。
- **跨 iframe 命中**：内置 JS 插件逐层下钻 `frame` / `iframe`，累计 frame 偏移，避免只命中外层容器。
- **稳定元素标识**：命中时给元素打上 `customid` 属性，后续可据此重新找到同一个元素。
- **坐标双向换算**：窗口边框、页面渲染区偏移、DPI 缩放和多显示器负坐标统一处理。
- **标签 → 控件类型**：70+ 个 HTML 标签映射到 `AccessibleControlType`（链接、按钮、输入框、表格、标题、媒体等）。
- **完整的页面模型**：枚举页面、按标题通配符查找、切换活动页、导航、前进后退、刷新、注入脚本与 `Ping` 健康检查；URL 查找可通过 `IBrowser` 扩展方法完成。
- **复用本机浏览器**：直接启动已安装的 Chrome，不额外下载 Chromium；支持 headless 与最大化窗口。
- **可插拔检测器**：实现 `IChromiumAccessibleDetector` 即可按进程名接管特定浏览器的元素解析。
- **依赖注入优先**：在 `AddChromiumAccessible` 中调用 `UsePuppeteerAccessible()` 即可完成接线。

## 架构

```mermaid
flowchart TB
    subgraph Consumer["你的应用"]
        RPA["RPA / 录制器 / 测试"]
    end

    subgraph Chromium["Chromium 适配"]
        CA["Mortise.ChromiumAccessibility"]
        PP["Mortise.ChromiumAccessibility.Puppeteer"]
        CW["Mortise.ChromeAccessibility.Windows"]
    end

    subgraph Abstract["抽象层"]
        BA["Mortise.BrowserAccessibility"]
        ABS["Mortise.Accessibility.Abstractions"]
    end

    subgraph Platform["平台层"]
        PB["Mortise.Browser.Platform"]
        PW["Mortise.Browser.Platform.Windows"]
        PL["Mortise.Browser.Platform.Linux（占位）"]
    end

    RPA --> CA
    CW --> CA
    CA --> BA
    PP --> CA
    PP --> PW
    PW --> PB
    PL --> PB
    BA --> ABS
```

## 包一览

| Package | Target | 说明 |
| --- | --- | --- |
| [Mortise.BrowserAccessibility](https://www.nuget.org/packages/Mortise.BrowserAccessibility) | `net8.0` | 浏览器 / 页面 / 坐标抽象，`Dom`、`DomRect`、`Response<T>` 等模型 |
| [Mortise.Browser.Platform](https://www.nuget.org/packages/Mortise.Browser.Platform) | `net8.0` | `ISystemInteraction` 平台契约 |
| [Mortise.Browser.Platform.Windows](https://www.nuget.org/packages/Mortise.Browser.Platform.Windows) | `net8.0-windows` | Win32 实现：窗口句柄、进程、DPI 与多显示器坐标换算 |
| [Mortise.Browser.Platform.Linux](https://www.nuget.org/packages/Mortise.Browser.Platform.Linux) | `net8.0` | Linux 平台占位 |
| [Mortise.ChromiumAccessibility](https://www.nuget.org/packages/Mortise.ChromiumAccessibility) | `net8.0` | Chromium 检测基类、`ChromiumDescriptor` / `ChromiumBranch`、检测器路由与 DI 入口 |
| Mortise.ChromiumAccessibility.Puppeteer | `net8.0` | PuppeteerSharp 实现与内嵌 JS 插件（源码引用，尚未发布到 NuGet） |
| Mortise.ChromeAccessibility.Windows | `net8.0-windows` | Chrome 窗口上下文 `WindowsChromeAccessibleContext`（源码引用） |
| Mortise.EdgeAccessibility.Windows | `net8.0-windows` | Edge 上下文占位（尚未实现） |
| Mortise.ChromiumAccessibility.NativeMessageHost | `net8.0` | 原生消息宿主占位（尚未实现） |

> 核心抽象来自 [Mortise.Accessibility.Abstractions](https://www.nuget.org/packages/Mortise.Accessibility.Abstractions)，`Accessible`、`AccessibleComponent`、`AccessibleDetector` 等类型由它提供。

## 环境要求

- .NET SDK 8.0 或更高版本
- Windows 10 / 11（当前仅提供 Windows 实现）
- 本机安装 Google Chrome（通过注册表与默认安装路径发现 `chrome.exe`）
- 不需要额外下载 Chromium；PuppeteerSharp 只作为 CDP 客户端使用

## 快速开始

### 1. 获取源码并引用项目

```bash
git clone https://github.com/YanZhiwei/Mortise.ChromiumAccessibility.git
```

```bash
dotnet add reference <repo>/Mortise.ChromiumAccessibility.Puppeteer/Mortise.ChromiumAccessibility.Puppeteer.csproj
dotnet add reference <repo>/Mortise.ChromeAccessibility.Windows/Mortise.ChromeAccessibility.Windows.csproj
dotnet add reference <repo>/Mortise.Browser.Platform.Windows/Mortise.Browser.Platform.Windows.csproj
```

`Mortise.BrowserAccessibility`、`Mortise.ChromiumAccessibility` 与平台包已发布 alpha 版本；Puppeteer 实现、Chrome / Edge 上下文暂未发布，需通过项目引用使用。

### 2. 注册服务

```csharp
using Microsoft.Extensions.DependencyInjection;
using Mortise.ChromeAccessibility.Windows;
using Mortise.ChromiumAccessibility.Extensions;
using Mortise.ChromiumAccessibility.Puppeteer.Configurations;
using Mortise.Platform.Windows;

var services = new ServiceCollection();
services.AddChromiumAccessible(options =>
{
    options.AccessibleContext = new WindowsChromeAccessibleContext();
    options.SystemInteraction = new WindowsSystemInteraction();
    options.UsePuppeteerAccessible();
});

await using var provider = services.BuildServiceProvider();
var accessible = provider.GetRequiredService<ChromiumAccessible>();
```

### 3. 启动浏览器、打开页面并命中元素

```csharp
using System.Drawing;
using Mortise.ChromiumAccessibility;
using Mortise.ChromiumAccessibility.Puppeteer.Options;

var browser = await accessible.LaunchAsync(new PuppeteerLaunchOptions
{
    Headless = false
});
if (browser is null) return;

var page = await browser.NewPageAsync();
await page.GotoAsync("https://example.com");
Console.WriteLine(await page.GetTitleAsync());

// 屏幕坐标 → 页面 DOM 元素
var response = await page.ElementFromPointAsync(new Point(640, 480));
if (response.Ok && response.Result is { BoundingRect: not null } dom)
{
    Console.WriteLine($"{dom.TagName} #{dom.CustomId}");
    Console.WriteLine($"x={dom.BoundingRect.X}, y={dom.BoundingRect.Y}, " +
                      $"w={dom.BoundingRect.Width}, h={dom.BoundingRect.Height}");
}
```

> 坐标为当前屏幕的物理像素。库会先根据窗口位置、渲染区偏移与显示器缩放换算成页面 CSS 坐标，因此传入鼠标钩子拿到的坐标即可。
>
> `ElementFromPointAsync` 与 `Ping` 会在调用前自动注入内嵌的 `tenonplugin.js`（脚本标签 id 为 `Mortise.ChromiumAccessibility`），无需手动注入；页面跳转后会在下一次调用时重新注入。

### 4. 按坐标拾取并映射为无障碍组件

如果你的场景是「鼠标悬停即高亮元素」（RPA 录制器的常见交互），可以直接使用检测器：

```csharp
var component = await accessible.Detector.FromPointAsync(new Point(640, 480));
if (component is not null)
{
    Console.WriteLine($"{component.ControlType} {component.BoundingRectangle}");
}
```

`ChromiumAccessibleDetector` 会先按坐标取得窗口所属进程，再按进程名路由到对应的 `IChromiumAccessibleDetector`。目前要求浏览器是通过本库 `LaunchAsync` 启动并登记的实例。

完整可运行的演示见 `sample/Mortise.ChromiumAccessibility.PuppeteerSample`：它用全局鼠标钩子持续拾取光标下的元素，并通过 `Mortise.Accessibility.Highlighter.Windows` 在屏幕上画出高亮矩形。

## 核心概念

| 类型 | 作用 |
| --- | --- |
| `ChromiumAccessible` | 浏览器自动化入口，按 `ChromiumBranch` 维护已启动的浏览器实例 |
| `IBrowserAccessibleAction` | 浏览器实例操作：枚举 / 新建 / 激活页面、按标题查找、关闭 |
| `IPageAccessibleAction` | 页面操作：导航、前进后退、刷新、注入脚本、`Ping`、按坐标取 DOM |
| `IBrowserAccessibleContext` | 提供窗口矩形、页面渲染区矩形与浏览器描述符 |
| `WindowsChromeAccessibleContext` | Windows 实现：定位 Chrome 主窗口与 `Chrome_RenderWidgetHostHWND` |
| `ISystemInteraction` | 屏幕点查窗口 / 进程，屏幕坐标与 Web 坐标互转 |
| `IChromiumAccessibleDetector` | 元素检测器契约，按进程名参与路由 |
| `ChromiumDescriptor` | 浏览器描述符：进程名、可执行路径、引擎与分支（Chrome / Edge） |
| `Response<Dom>` / `DomRect` | `elementFromPoint` 的返回结构与元素矩形 |

## 工作原理

1. **发现窗口**：通过 `Process.GetProcessesByName` 找到带主窗口的浏览器进程，用 `GetExtendedFrameBounds` 取得窗口外框。
2. **定位渲染区**：在窗口内查找 `Chrome_RenderWidgetHostHWND`，它的矩形就是网页内容的绘制区域；窗口高度与渲染区高度之差即菜单栏与标签栏高度。
3. **换算坐标**：`ScreenPointToWebPoint` 依据 `DisplayMonitor` 的缩放比与虚拟分辨率，把屏幕物理像素转换为页面 CSS 像素，并处理多显示器的负坐标。
4. **命中元素**：注入的 `tenonplugin.js` 在页面中执行 `document.elementFromPoint`；若命中 `iframe`，则进入子文档继续查找并累计偏移，最终返回 `tagName`、`customid` 与 `boundingRect`。
5. **回算与映射**：`WebPointToScreenRectangle` 把 DOM 矩形换算回屏幕矩形并加回菜单栏偏移，供高亮使用；标签名通过映射表转换为 `AccessibleControlType`。

## 已知限制

- **仅 Windows**：窗口与坐标逻辑依赖 Win32；Linux 项目为空壳。
- **尚未附着已运行浏览器**：`ChromiumAccessible.AttachTo` 未实现，目前只能启动新实例；因此检测器也只识别本库启动的浏览器。
- **未实现元素录制**：`Record` 与 `FindComponent` 仍抛出 `NotImplementedException`，暂不能像桌面 UIA 那样持久化并重定位浏览器元素。
- **部分 API 仍是占位**：`PuppeteerBrowserAccessible.GetPagesByUrlAsync`、`WindowsChromeAccessibleContext.SetMaximize` / `SetMinimize` 未实现；URL 查找请使用 `BrowserExtension` 扩展方法。
- **Edge 未完成**：`EdgeAccessibleContext` 为占位实现，`ChromiumBranch.Edge` 尚不可用。
- **页面必须可见**：坐标换算基于窗口实际位置，浏览器被遮挡、最小化或页面缩放变化时结果会偏移。
- **混合 DPI 可能偏差**：多显示器不同缩放比例下，坐标系换算存在取整误差，建议在目标显示器上校准。
- **测试不完整**：测试项目包含依赖 Windows 与 Chrome 的集成用例，部分用例仍是 `Assert.Fail` 占位；CI 仅执行构建。

## 构建与测试

```bash
git clone https://github.com/YanZhiwei/Mortise.ChromiumAccessibility.git
cd Mortise.ChromiumAccessibility
dotnet restore
dotnet build Mortise.ChromiumAccessibility.sln
```

```bash
dotnet test
```

测试需要 Windows 桌面环境与已安装的 Chrome；部分用例为占位，CI 当前只验证构建。

## 路线图

- 实现 `AttachTo`：通过远程调试端口附着到已在运行的 Chrome / Edge
- 浏览器元素录制：复用 Mortise 的定位文件模型，实现持久化与结构化重定位
- 完成 Edge 支持与 `EdgeAccessibleContext`
- 补齐原生消息宿主与浏览器扩展通道
- Linux 平台实现
- 更完善的自动化测试与坐标换算单元测试

## 与 Mortise 的关系

Mortise 采用「核心抽象 + 可插拔提供程序」的分层。本仓库聚焦 Chromium 方向：

- 桌面 UIA 能力见 [Mortise](https://github.com/YanZhiwei/Mortise) 主仓库；
- 两者共享 `Accessible`、`AccessibleComponent`、`AccessibleDetector` 模型，浏览器检测结果可以按同一套结构消费；
- 通用序列化、对象映射与 Windows 工具来自 [Tenon](https://github.com/YanZhiwei/Tenon)。

## 贡献

欢迎提交 Issue 和 Pull Request。开发分支为 `dev`，提交前请确保：

1. `dotnet build Mortise.ChromiumAccessibility.sln` 通过；
2. 新代码遵循现有分层（Abstractions / Chromium / Puppeteer / Platform / Windows）与命名风格；
3. 涉及公开 API 的改动附带说明或示例；
4. 坐标与窗口相关改动在至少一台 100% 与一台缩放显示器上验证。

## 许可证

本项目基于 [Apache License 2.0](LICENSE.txt) 开源。

## 致谢

- [PuppeteerSharp](https://github.com/hardkoded/puppeteer-sharp)：.NET 上的 CDP 客户端。
- [Mortise](https://github.com/YanZhiwei/Mortise)：无障碍自动化抽象与桌面 UIA 实现。
- [Tenon](https://github.com/YanZhiwei/Tenon)：序列化、对象映射与 Windows 平台工具。
- 以及所有使用、反馈和贡献本项目的开发者。
