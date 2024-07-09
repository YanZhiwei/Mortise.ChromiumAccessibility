using System.Diagnostics;
using System.Drawing;
using Mortise.BrowserAccessibility;
using Mortise.ChromiumAccessibility;

namespace Mortise.EdgeAccessibility.Windows
{
    public sealed class EdgeAccessibleContext : IBrowserAccessibleContext
    {
        public  Process[] GetRunningProcess()
        {
            throw new NotImplementedException();
        }

      

        public  Rectangle GetBoundingRectangle()
        {
            throw new NotImplementedException();
        }

        public  Rectangle GetRenderBoundingRectangle()
        {
            throw new NotImplementedException();
        }

        public  void SetMaximize()
        {
            throw new NotImplementedException();
        }

        public  void SetMinimize()
        {
            throw new NotImplementedException();
        }

        public  BrowserAccessibleDescriptor GetDescriptor()
        {
            throw new NotImplementedException();
        }
    }
}
