<h1 align="center">Mortise.ChromiumAccessibility</h1>

<p align="center">
  Locate real DOM elements in Chromium pages from screen coordinates
</p>

<p align="center">
  <a href="https://www.nuget.org/packages/Mortise.ChromiumAccessibility"><img src="https://img.shields.io/nuget/vpre/Mortise.ChromiumAccessibility?label=nuget&color=004880" alt="NuGet" /></a>
  <a href="https://github.com/YanZhiwei/Mortise.ChromiumAccessibility/actions/workflows/dotnet.yml"><img src="https://github.com/YanZhiwei/Mortise.ChromiumAccessibility/actions/workflows/dotnet.yml/badge.svg?branch=dev" alt="Build" /></a>
  <img src="https://img.shields.io/github/license/YanZhiwei/Mortise.ChromiumAccessibility" alt="License" />
  <img src="https://img.shields.io/badge/.NET-8.0-512BD4" alt=".NET 8" />
</p>

<p align="center">
  <a href="README.md">简体中文</a> · <b>English</b>
</p>

> **Status: early preview (0.0.1-alpha).** Browser launch, page operations, and `elementFromPoint` are usable today. Element recording, re-location, and attaching to a running browser are still under construction, and public APIs may change between releases.

## Overview

Mortise.ChromiumAccessibility is the Chromium browser provider for the [Mortise](https://github.com/YanZhiwei/Mortise) accessibility automation framework. It turns "a point on the screen" into "a DOM element inside the page" and shapes the result like a desktop control, ready for RPA recorders, element pickers, page highlighting, and automated tests.

Desktop applications expose the control under the cursor through Windows UI Automation, but a browser paints the whole page into a single `Chrome_RenderWidgetHostHWND`; UIA only sees one canvas. This library takes a different route:

1. Find the browser window and its page rendering area with Win32.
2. Convert physical screen coordinates into page CSS coordinates.
3. Run `document.elementFromPoint` through PuppeteerSharp (CDP), descending into nested iframes to hit the real element.
4. Convert the element rectangle back to screen coordinates and map the tag to an `AccessibleControlType`.

So you keep the familiar "pick by point" workflow while gaining DOM-level tag names, rectangles, and stable identifiers.

## Features

- **Screen point → DOM element**: given a screen coordinate, return the real tag name, rectangle, and stable `customid` under the cursor.
- **Iframe-aware hit testing**: the embedded JS plugin walks `frame` / `iframe` layers and accumulates frame offsets instead of stopping at the outer container.
- **Stable element identity**: hit elements are tagged with a `customid` attribute so the same element can be found again later.
- **Bidirectional coordinate mapping**: window frame, page render offset, DPI scaling, and negative multi-monitor coordinates are handled together.
- **Tag → control type**: 70+ HTML tags map to `AccessibleControlType` (link, button, input, table, heading, media, and more).
- **Full page model**: enumerate pages, find by title wildcard, switch the active page, navigate, go back/forward, reload, inject scripts, and run a `Ping` health check; URL lookup is available through the `IBrowser` extension methods.
- **Reuses the local browser**: launches the installed Chrome directly, with no extra Chromium download; supports headless and maximized windows.
- **Pluggable detectors**: implement `IChromiumAccessibleDetector` to take over element resolution for a specific browser by process name.
- **Dependency-injection first**: call `UsePuppeteerAccessible()` inside `AddChromiumAccessible` and the wiring is done.

## Architecture

```mermaid
flowchart TB
    subgraph Consumer["Your application"]
        RPA["RPA / recorder / tests"]
    end

    subgraph Chromium["Chromium adapters"]
        CA["Mortise.ChromiumAccessibility"]
        PP["Mortise.ChromiumAccessibility.Puppeteer"]
        CW["Mortise.ChromeAccessibility.Windows"]
    end

    subgraph Abstract["Abstractions"]
        BA["Mortise.BrowserAccessibility"]
        ABS["Mortise.Accessibility.Abstractions"]
    end

    subgraph Platform["Platform"]
        PB["Mortise.Browser.Platform"]
        PW["Mortise.Browser.Platform.Windows"]
        PL["Mortise.Browser.Platform.Linux (placeholder)"]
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

## Packages

| Package | Target | Description |
| --- | --- | --- |
| [Mortise.BrowserAccessibility](https://www.nuget.org/packages/Mortise.BrowserAccessibility) | `net8.0` | Browser / page / coordinate abstractions, `Dom`, `DomRect`, `Response<T>` models |
| [Mortise.Browser.Platform](https://www.nuget.org/packages/Mortise.Browser.Platform) | `net8.0` | `ISystemInteraction` platform contract |
| [Mortise.Browser.Platform.Windows](https://www.nuget.org/packages/Mortise.Browser.Platform.Windows) | `net8.0-windows` | Win32 implementation: window handles, processes, DPI and multi-monitor coordinate conversion |
| [Mortise.Browser.Platform.Linux](https://www.nuget.org/packages/Mortise.Browser.Platform.Linux) | `net8.0` | Linux placeholder |
| [Mortise.ChromiumAccessibility](https://www.nuget.org/packages/Mortise.ChromiumAccessibility) | `net8.0` | Chromium detector base, `ChromiumDescriptor` / `ChromiumBranch`, detector routing, DI entry point |
| Mortise.ChromiumAccessibility.Puppeteer | `net8.0` | PuppeteerSharp implementation and embedded JS plugin (source reference, not on NuGet yet) |
| Mortise.ChromeAccessibility.Windows | `net8.0-windows` | Chrome window context `WindowsChromeAccessibleContext` (source reference) |
| Mortise.EdgeAccessibility.Windows | `net8.0-windows` | Edge context placeholder (not implemented) |
| Mortise.ChromiumAccessibility.NativeMessageHost | `net8.0` | Native messaging host placeholder (not implemented) |

> Core abstractions come from [Mortise.Accessibility.Abstractions](https://www.nuget.org/packages/Mortise.Accessibility.Abstractions), which provides `Accessible`, `AccessibleComponent`, `AccessibleDetector`, and related types.

## Requirements

- .NET SDK 8.0 or later
- Windows 10 / 11 (only the Windows implementation exists today)
- Google Chrome installed locally (discovered via the registry and default install paths)
- No Chromium download is required; PuppeteerSharp is used purely as a CDP client

## Quick start

### 1. Get the source and reference the projects

```bash
git clone https://github.com/YanZhiwei/Mortise.ChromiumAccessibility.git
```

```bash
dotnet add reference <repo>/Mortise.ChromiumAccessibility.Puppeteer/Mortise.ChromiumAccessibility.Puppeteer.csproj
dotnet add reference <repo>/Mortise.ChromeAccessibility.Windows/Mortise.ChromeAccessibility.Windows.csproj
dotnet add reference <repo>/Mortise.Browser.Platform.Windows/Mortise.Browser.Platform.Windows.csproj
```

`Mortise.BrowserAccessibility`, `Mortise.ChromiumAccessibility`, and the platform packages are published as alpha versions. The Puppeteer implementation and the Chrome / Edge contexts are not published yet, so use project references.

### 2. Register services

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

### 3. Launch a browser, open a page, and hit an element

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

// Screen point -> DOM element
var response = await page.ElementFromPointAsync(new Point(640, 480));
if (response.Ok && response.Result is { BoundingRect: not null } dom)
{
    Console.WriteLine($"{dom.TagName} #{dom.CustomId}");
    Console.WriteLine($"x={dom.BoundingRect.X}, y={dom.BoundingRect.Y}, " +
                      $"w={dom.BoundingRect.Width}, h={dom.BoundingRect.Height}");
}
```

> The coordinate is in physical screen pixels. The library first converts it into page CSS coordinates using the window position, the render area offset, and the display scale, so coordinates from a mouse hook can be passed in directly.
>
> `ElementFromPointAsync` and `Ping` automatically inject the embedded `tenonplugin.js` before each call (script tag id `Mortise.ChromiumAccessibility`), so no manual injection is needed; after a navigation it is injected again on the next call.

### 4. Pick by point and map to an accessible component

If your scenario is "highlight the element under the cursor" (typical for RPA recorders), use the detector directly:

```csharp
var component = await accessible.Detector.FromPointAsync(new Point(640, 480));
if (component is not null)
{
    Console.WriteLine($"{component.ControlType} {component.BoundingRectangle}");
}
```

`ChromiumAccessibleDetector` resolves the process that owns the window at the point, then routes to the matching `IChromiumAccessibleDetector` by process name. The browser must currently have been launched and registered through this library's `LaunchAsync`.

A complete runnable demo lives in `sample/Mortise.ChromiumAccessibility.PuppeteerSample`: it uses a global mouse hook to pick the element under the cursor continuously and draws the highlight rectangle on screen through `Mortise.Accessibility.Highlighter.Windows`.

## Core concepts

| Type | Purpose |
| --- | --- |
| `ChromiumAccessible` | Browser automation entry point; keeps launched browsers per `ChromiumBranch` |
| `IBrowserAccessibleAction` | Browser instance operations: enumerate / create / activate pages, find by title, close |
| `IPageAccessibleAction` | Page operations: navigation, back/forward, reload, script injection, `Ping`, DOM lookup by point |
| `IBrowserAccessibleContext` | Supplies window bounds, page render bounds, and the browser descriptor |
| `WindowsChromeAccessibleContext` | Windows implementation: locates the Chrome main window and `Chrome_RenderWidgetHostHWND` |
| `ISystemInteraction` | Window / process lookup by point, and screen ↔ web coordinate conversion |
| `IChromiumAccessibleDetector` | Element detector contract, routed by process name |
| `ChromiumDescriptor` | Browser descriptor: process names, executable path, engine, and branch (Chrome / Edge) |
| `Response<Dom>` / `DomRect` | `elementFromPoint` result and element rectangle |

## How it works

1. **Find the window**: `Process.GetProcessesByName` locates the browser process with a main window, and `GetExtendedFrameBounds` returns the window frame.
2. **Locate the render area**: the `Chrome_RenderWidgetHostHWND` child window marks where page content is painted; the difference between the window height and the render height is the toolbar/tab strip.
3. **Convert coordinates**: `ScreenPointToWebPoint` uses the `DisplayMonitor` scale and virtual resolution to turn physical pixels into CSS pixels, handling negative multi-monitor coordinates.
4. **Hit the element**: the injected `tenonplugin.js` runs `document.elementFromPoint`; when it hits an `iframe`, it descends into the child document and accumulates offsets, finally returning `tagName`, `customid`, and `boundingRect`.
5. **Convert back and map**: `WebPointToScreenRectangle` turns the DOM rectangle back into a screen rectangle (re-adding the toolbar offset) for highlighting, while the tag name is mapped to an `AccessibleControlType`.

## Known limitations

- **Windows only**: window and coordinate logic depends on Win32; the Linux project is a placeholder.
- **Cannot attach to a running browser yet**: `ChromiumAccessible.AttachTo` is not implemented, so only new instances can be launched; consequently the detector only recognizes browsers launched by this library.
- **No element recording yet**: `Record` and `FindComponent` still throw `NotImplementedException`, so browser elements cannot yet be persisted and re-located like desktop UIA elements.
- **Some APIs are still placeholders**: `PuppeteerBrowserAccessible.GetPagesByUrlAsync` and `WindowsChromeAccessibleContext.SetMaximize` / `SetMinimize` are not implemented; use the `BrowserExtension` methods for URL lookups.
- **Edge is incomplete**: `EdgeAccessibleContext` is a placeholder and `ChromiumBranch.Edge` is not usable yet.
- **The page must be visible**: coordinate mapping relies on the real window position, so results drift when the browser is occluded, minimized, or the page zoom changes.
- **Mixed DPI may drift**: with different scale factors across monitors, rounding in the coordinate conversion can introduce small errors; calibrate on the target display.
- **Incomplete tests**: the test projects contain integration cases that require Windows and Chrome, and several are still `Assert.Fail` placeholders; CI only builds.

## Build and test

```bash
git clone https://github.com/YanZhiwei/Mortise.ChromiumAccessibility.git
cd Mortise.ChromiumAccessibility
dotnet restore
dotnet build Mortise.ChromiumAccessibility.sln
```

```bash
dotnet test
```

The tests require a Windows desktop and an installed Chrome; several cases are placeholders, and CI currently verifies the build only.

## Roadmap

- Implement `AttachTo` to attach to a running Chrome / Edge through the remote debugging port
- Browser element recording that reuses Mortise's locator model for persistence and structural re-location
- Finish Edge support and `EdgeAccessibleContext`
- Complete the native messaging host and browser extension channel
- Linux platform implementation
- Broader automated tests and unit tests for coordinate conversion

## Relationship to Mortise

Mortise uses a "core abstractions + pluggable providers" layering. This repository focuses on the Chromium side:

- Desktop UIA support lives in the [Mortise](https://github.com/YanZhiwei/Mortise) main repository;
- Both share the `Accessible`, `AccessibleComponent`, and `AccessibleDetector` models, so browser detection results can be consumed the same way;
- Serialization, object mapping, and Windows utilities come from [Tenon](https://github.com/YanZhiwei/Tenon).

## Contributing

Issues and pull requests are welcome. Development happens on the `dev` branch. Before submitting, please make sure that:

1. `dotnet build Mortise.ChromiumAccessibility.sln` succeeds;
2. new code follows the existing layering (Abstractions / Chromium / Puppeteer / Platform / Windows) and naming style;
3. public API changes come with an explanation or an example;
4. coordinate and window changes are verified on at least one 100% display and one scaled display.

## License

This project is released under the [Apache License 2.0](LICENSE.txt).

## Acknowledgements

- [PuppeteerSharp](https://github.com/hardkoded/puppeteer-sharp) for a solid CDP client on .NET.
- [Mortise](https://github.com/YanZhiwei/Mortise) for the accessibility abstractions and desktop UIA implementation.
- [Tenon](https://github.com/YanZhiwei/Tenon) for serialization, object mapping, and Windows platform utilities.
- Everyone who uses, reports issues against, and contributes to this project.
