using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Core.Models
{
    public class TicketStatusHistory
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public Status FromStatus { get; set; }
        public Status ToStatus { get; set; }
        public DateTimeOffset ChangedAt { get; set; }
        public int ChangedBy { get; set; }
    }
}
