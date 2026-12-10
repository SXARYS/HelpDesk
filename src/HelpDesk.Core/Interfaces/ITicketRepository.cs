using HelpDesk.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Core.Interfaces
{
    public interface ITicketRepository
    {
        Task<Ticket?> GetByIdAsync(int id);
        Task<IEnumerable<Ticket>> GetAllAsync();
        Task<int> CreateAsync(Ticket ticket);
        Task UpdateAsync(Ticket ticket);
        Task AddHistoryAsync(TicketStatusHistory history);
        Task<IEnumerable<TicketStatusHistory>> GetHistoryAsync(int ticketId);
        Task<Dictionary<Status, int>> GetCountsByStatusAsync();
    }
}
