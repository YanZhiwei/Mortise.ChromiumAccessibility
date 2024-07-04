using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mortise.BrowserAccessibility
{
    public interface IResponse
    {
        string Url { get; }

        bool Ok { get; }

        IRequest Request { get; }
    }
}
