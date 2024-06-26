using System.Diagnostics;
using System.Drawing;
using Mortise.ChromiumAccessibility;

namespace Mortise.EdgeAccessibility.Windows
{
    public sealed class EdgeAccessibleMetadata : ChromiumAccessibleMetadata
    {
        public override Process[] GetRunningProcess()
        {
            throw new NotImplementedException();
        }

        public override IReadOnlySet<string> GetInstalled()
        {
            throw new NotImplementedException();
        }

        public override Rectangle GetBoundingRectangle()
        {
            throw new NotImplementedException();
        }

        public override Rectangle GetRenderWidgetBoundingRectangle()
        {
            throw new NotImplementedException();
        }
    }
}
