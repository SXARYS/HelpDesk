using HelpDesk.Core.Interfaces;
using HelpDesk.Core.Models;
using HelpDesk.Data.Models;
using Microsoft.EntityFrameworkCore;
using DbTicket = HelpDesk.Data.Models.Ticket;
using DbTicketStatusHistory = HelpDesk.Data.Models.TicketStatusHistory;
using Priority = HelpDesk.Core.Models.Priority;
using Status = HelpDesk.Core.Models.Status;
using Ticket = HelpDesk.Core.Models.Ticket;
using TicketStatusHistory = HelpDesk.Core.Models.TicketStatusHistory;

namespace HelpDesk.Data;

public class EfTicketRepository : ITicketRepository
{
    private readonly HelpDeskContext _context;

    public EfTicketRepository(HelpDeskContext context) => _context = context;

    public async Task<Ticket?> GetByIdAsync(int id)
    {
        var t = await _context.Tickets.FindAsync(id);
        if (t == null) return null;

        return new Ticket
        {
            Id = t.Id,
            AuthorId = t.AuthorId,
            EquipmentId = t.EquipmentId,
            Title = t.Title,
            Description = t.Description,
            Priority = Enum.Parse<Priority>(t.Priority),
            Status = Enum.Parse<Status>(t.Status),
            CreatedAt = t.CreatedAt,
            AssigneeId = t.AssigneeId
        };
    }

    public async Task<IEnumerable<Ticket>> GetAllAsync()
    {
        var list = await _context.Tickets.OrderByDescending(t => t.CreatedAt).ToListAsync();
        return list.Select(t => new Ticket
        {
            Id = t.Id,
            AuthorId = t.AuthorId,
            EquipmentId = t.EquipmentId,
            Title = t.Title,
            Description = t.Description,
            Priority = Enum.Parse<Priority>(t.Priority),
            Status = Enum.Parse<Status>(t.Status),
            CreatedAt = new DateTimeOffset(t.CreatedAt, TimeSpan.Zero),
            AssigneeId = t.AssigneeId
        });
    }

    public async Task<int> CreateAsync(Ticket ticket)
    {
        var dbTicket = new DbTicket
        {
            AuthorId = ticket.AuthorId,
            EquipmentId = ticket.EquipmentId,
            Title = ticket.Title,
            Description = ticket.Description,
            Priority = ticket.Priority.ToString(),
            Status = ticket.Status.ToString(),
            CreatedAt = ticket.CreatedAt.UtcDateTime,
            AssigneeId = ticket.AssigneeId
        };
        _context.Tickets.Add(dbTicket);
        await _context.SaveChangesAsync();
        return dbTicket.Id;
    }

    public async Task UpdateAsync(Ticket ticket)
    {
        var dbTicket = await _context.Tickets.FindAsync(ticket.Id);
        if (dbTicket != null)
        {
            dbTicket.Title = ticket.Title;
            dbTicket.Description = ticket.Description;
            dbTicket.Priority = ticket.Priority.ToString();
            dbTicket.Status = ticket.Status.ToString();
            dbTicket.AssigneeId = ticket.AssigneeId;
            await _context.SaveChangesAsync();
        }
    }

    public async Task AddHistoryAsync(TicketStatusHistory history)
    {
        var dbHistory = new DbTicketStatusHistory
        {
            TicketId = history.TicketId,
            FromStatus = history.FromStatus.ToString(),
            ToStatus = history.ToStatus.ToString(),
            ChangedAt = history.ChangedAt.UtcDateTime,
            ChangedBy = history.ChangedBy
        };
        _context.TicketStatusHistories.Add(dbHistory);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<TicketStatusHistory>> GetHistoryAsync(int ticketId)
    {
        var list = await _context.TicketStatusHistories
            .Where(h => h.TicketId == ticketId).OrderBy(h => h.ChangedAt).ToListAsync();

        return list.Select(h => new TicketStatusHistory
        {
            Id = h.Id,
            TicketId = h.TicketId,
            FromStatus = Enum.Parse<Status>(h.FromStatus),
            ToStatus = Enum.Parse<Status>(h.ToStatus),
            ChangedAt = h.ChangedAt,
            ChangedBy = h.ChangedBy
        });
    }

    public async Task<Dictionary<Status, int>> GetCountsByStatusAsync()
    {
        var counts = await _context.Tickets.GroupBy(t => t.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() }).ToListAsync();

        var result = new Dictionary<Status, int>();
        foreach (Status s in Enum.GetValues<Status>()) result[s] = 0;
        foreach (var c in counts) result[Enum.Parse<Status>(c.Status)] = c.Count;
        return result;
    }
}