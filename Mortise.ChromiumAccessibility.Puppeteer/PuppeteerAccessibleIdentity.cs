using Mortise.Accessibility.Abstractions;

namespace Mortise.ChromiumAccessibility.Puppeteer
{
    public class PuppeteerAccessibleIdentity : IChromiumAccessibleIdentity
    {
        public IAccessibleMetadata Metadata { get; }

        public required Version SupportedMinVersion { get; set; }
    }
}
