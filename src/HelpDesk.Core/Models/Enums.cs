using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Core.Models
{
    public enum Status
    {
        New,
        InProgress,
        Resolved,
        Closed,
        Cancelled
    }

    public enum Priority
    {
        Low,
        Normal,
        High,
        Critical
    }
}
