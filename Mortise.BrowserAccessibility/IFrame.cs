using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mortise.BrowserAccessibility
{
    public interface IFrame
    {
        IFrame? ParentFrame { get; }
        public string Name { get; internal set; }

        public string Url { get; internal set; }

        bool IsDetached { get; }

        IReadOnlyList<IFrame> ChildFrames { get; }

        Task<string> ContentAsync();
    }
}
