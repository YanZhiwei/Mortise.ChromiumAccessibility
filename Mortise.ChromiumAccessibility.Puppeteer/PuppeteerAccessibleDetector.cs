using System.Drawing;
using Mortise.Accessibility.Abstractions;

namespace Mortise.ChromiumAccessibility.Puppeteer;

public sealed class PuppeteerAccessibleDetector : AccessibleDetector
{
    public override AccessibleComponent? FromPoint(Point location)
    {
        throw new NotImplementedException();
    }

    public override AccessibleComponent? DtoAccessibleComponent(object element, Accessible? accessibility = null)
    {
        throw new NotImplementedException();
    }
}