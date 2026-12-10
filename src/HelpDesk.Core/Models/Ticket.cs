using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Core.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public int AuthorId { get; set; }
        public int EquipmentId { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public Priority Priority { get; set; }
        public Status Status { get; set; } = Status.New;
        public DateTimeOffset CreatedAt { get; set; }
        public int? AssigneeId { get; set; }
        public List<TicketStatusHistory> StatusHistory { get; set; } = new();
    }
}
