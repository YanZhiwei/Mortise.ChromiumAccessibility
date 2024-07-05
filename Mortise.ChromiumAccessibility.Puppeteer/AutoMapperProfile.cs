using AutoMapper;
using Mortise.BrowserAccessibility.Options;
using PuppeteerSharp;

namespace Mortise.ChromiumAccessibility.Puppeteer;

internal class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<InjectScriptOptions, AddTagOptions>();
    }
}