using System.Drawing;
using Mortise.Accessibility.Abstractions;

namespace Mortise.ChromiumAccessibility;

public interface IChromiumAccessibleDetector
{
    public IAccessibleDescriptor Descriptor { get; }

    public ChromiumAccessibleComponent? FromHoveredElement(Point location, IntPtr hoveredHandle);
}