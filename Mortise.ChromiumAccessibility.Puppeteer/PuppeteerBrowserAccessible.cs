using System.Diagnostics;
using AutoMapper;
using Mortise.BrowserAccessibility;
using Mortise.ChromiumAccessibility.Puppeteer.Extensions;
using PuppeteerSharp;
using Tenon.Mapper.Abstractions;
using Tenon.Serialization.Abstractions;

namespace Mortise.ChromiumAccessibility.Puppeteer;

public sealed class PuppeteerBrowserAccessible : IBrowserAccessibleAction
{
    private readonly IBrowser _browser;
    private readonly ChromiumDescriptor _descriptor;
    private readonly IObjectMapper _mapper;
    private readonly ISerializer _serializer;

    public PuppeteerBrowserAccessible(IBrowser browser, ChromiumDescriptor descriptor, IObjectMapper mapper, ISerializer serializer)
    {
        _browser = browser ?? throw new ArgumentNullException(nameof(browser));
        _descriptor = descriptor;
        _mapper = mapper;
        _serializer = serializer;
        Process = _browser.Process;
    }

    public bool IsConnected => _browser?.IsConnected ?? false;
    public Process Process { get; }
    public string UniqueId => _browser?.GetKeyId() ?? string.Empty;
    public IBrowserAccessibleContext Context { get; }

    public async Task<IPageAccessibleAction[]?> GetPagesAsync()
    {
        var pages = await _browser.PagesAsync().ConfigureAwait(false);

        // ReSharper disable once CoVariantArrayConversion
        return pages?.Select(p => new PuppeteerPageAccessible(_browser, p, _mapper, _serializer))?.ToArray();
    }

    public async Task<IPageAccessibleAction> NewPageAsync()
    {
        var page = await _browser.NewPageAsync();
        return new PuppeteerPageAccessible(_browser, page, _mapper, _serializer);
    }

    public async Task<IPageAccessibleAction> GetActivePageAsync()
    {
        var page = await _browser.GetActivePageAsync();
        return page != null ? new PuppeteerPageAccessible(_browser, page, _mapper, _serializer) : null;
    }

    public async Task<IPageAccessibleAction[]?> GetPagesByTitleAsync(string title)
    {
        var existPages = await GetPagesAsync();
        if (!(existPages?.Any() ?? false)) return null;
        var pageTitleTask = existPages.Select(async p =>
        {
            var pageTitle = await p.GetTitleAsync();
            return new
            {
                title = pageTitle,
                page = p
            };
        }).ToList();
        var pageTitles = await Task.WhenAll(pageTitleTask);
        return pageTitles
            .Where(p => !string.IsNullOrWhiteSpace(p.title) &&
                        (p.title.Contains(title, StringComparison.OrdinalIgnoreCase) ||
                         title.Contains(p.title, StringComparison.OrdinalIgnoreCase)))
            .Select(p => p.page).ToArray();
    }

    public Task<IPageAccessibleAction[]?> GetPagesByUrlAsync(string url)
    {
        throw new NotImplementedException();
    }

    public async Task CloseAsync()
    {
        await _browser.CloseAsync();
    }


    public override int GetHashCode()
    {
        return _browser.GetKeyId().GetHashCode();
    }
}