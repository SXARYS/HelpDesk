using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HelpDesk.Core.Interfaces;
using HelpDesk.Core.Models;

namespace HelpDesk.Tests.Unit.Fakes
{
    public class FakeTicketRepository : ITicketRepository
    {
        public List<Ticket> Storage { get; } = new();
        public List<TicketStatusHistory> History { get; } = new();

        public Task<Ticket?> GetByIdAsync(int id)
            => Task.FromResult(Storage.FirstOrDefault(t => t.Id == id));

        public Task<IEnumerable<Ticket>> GetAllAsync()
            => Task.FromResult<IEnumerable<Ticket>>(Storage);

        public Task<int> CreateAsync(Ticket ticket)
        {
            ticket.Id = Storage.Count == 0 ? 1 : Storage.Max(t => t.Id) + 1;
            Storage.Add(ticket);
            return Task.FromResult(ticket.Id);
        }

        public Task UpdateAsync(Ticket ticket) => Task.CompletedTask;

        public Task AddHistoryAsync(TicketStatusHistory history)
        {
            History.Add(history);
            return Task.CompletedTask;
        }

        public Task<IEnumerable<TicketStatusHistory>> GetHistoryAsync(int ticketId)
            => Task.FromResult<IEnumerable<TicketStatusHistory>>(
                History.Where(h => h.TicketId == ticketId));

        public Task<Dictionary<Status, int>> GetCountsByStatusAsync()
        {
            var result = new Dictionary<Status, int>();

            // Сначала заполняем все возможные статусы нулями
            foreach (Status s in Enum.GetValues<Status>())
                result[s] = 0;

            // Затем считаем реальные заявки
            foreach (var group in Storage.GroupBy(t => t.Status))
            {
                result[group.Key] = group.Count();
            }

            return Task.FromResult(result);
        }
    }
}
