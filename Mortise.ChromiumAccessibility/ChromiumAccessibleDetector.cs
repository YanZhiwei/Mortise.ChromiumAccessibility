using System.Drawing;
using Mortise.Accessibility.Abstractions;
using Mortise.BrowserAccessibility;
using Mortise.Platform;
using Tenon.Mapper.Abstractions;

namespace Mortise.ChromiumAccessibility;

public class ChromiumAccessibleDetector : AccessibleDetector
{
    private readonly BrowserDescriptor _descriptor;
    private readonly ISystemInteraction _systemInteraction;
    public readonly Dictionary<string, IChromiumAccessibleDetector> Applications;
    protected readonly IObjectMapper Mapper;

    public ChromiumAccessibleDetector(ISystemInteraction systemInteraction, IObjectMapper mapper,
        IEnumerable<IChromiumAccessibleDetector> appAccessibleDetectors, BrowserDescriptor descriptor)
    {
        _systemInteraction = systemInteraction ?? throw new ArgumentNullException(nameof(systemInteraction));
        Mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _descriptor = descriptor;
        if (appAccessibleDetectors?.Any() ?? false)
            Applications =
                appAccessibleDetectors.ToDictionary(key => key.Descriptor.IdentityString, value => value);
    }

    public override AccessibleComponent? FromPoint(Point location)
    {
        var runningProcess = _systemInteraction.GetProcess(location);
        if (runningProcess == null) return null;
        var processName = runningProcess.ProcessName;
        if (_descriptor.IdentityString.Contains(processName, StringComparison.OrdinalIgnoreCase))
            return new ChromiumAccessibleComponent
            {
                Id = processName
            };

        return null;
    }

    public override AccessibleComponent? DtoAccessibleComponent(object element, Accessible? accessibility = null)
    {
        throw new NotImplementedException();
    }
}