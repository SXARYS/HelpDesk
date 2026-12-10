using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Core.Models
{
    public class Equipment
    {
        public int Id { get; set; }
        public string InventoryNumber { get; set; } = "";
        public string Name { get; set; } = "";
        public string Department { get; set; } = "";
        public bool IsDeleted { get; set; }
    }
}
