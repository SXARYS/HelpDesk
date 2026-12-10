using HelpDesk.Core.Exceptions;
using HelpDesk.Core.Interfaces;
using HelpDesk.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Core.Services
{
    public class TicketService
    {
        private readonly ITicketRepository _ticketRepo;
        private readonly IEmployeeRepository _employeeRepo;
        private readonly StatusTransitionValidator _transitionValidator;
        private readonly SlaCalculator _sla;
        private readonly Func<DateTimeOffset> _now;

        public TicketService(
            ITicketRepository ticketRepo,
            IEmployeeRepository employeeRepo,
            StatusTransitionValidator transitionValidator,
            SlaCalculator sla,
            Func<DateTimeOffset>? now = null)
        {
            _ticketRepo = ticketRepo;
            _employeeRepo = employeeRepo;
            _transitionValidator = transitionValidator;
            _sla = sla;
            _now = now ?? (() => DateTimeOffset.UtcNow);
        }

        public async Task<int> CreateTicketAsync(Ticket ticket)
        {
            if (string.IsNullOrWhiteSpace(ticket.Title))
                throw new DomainException("Заголовок не может быть пустым.");

            if (ticket.Title.Length > 200)
                throw new DomainException("Заголовок не должен превышать 200 символов.");

            if (ticket.Description?.Length > 2000)
                throw new DomainException("Описание не должно превышать 2000 символов.");

            if (!Enum.IsDefined(typeof(Priority), ticket.Priority))
                throw new DomainException("Неизвестный приоритет.");

            ticket.Status = Status.New;
            ticket.CreatedAt = _now();

            return await _ticketRepo.CreateAsync(ticket);
        }

        public async Task AssignExecutorAsync(int ticketId, int employeeId)
        {
            var ticket = await _ticketRepo.GetByIdAsync(ticketId);
            if (ticket == null)
                throw new NotFoundException($"Заявка с ID {ticketId} не найдена.");

            var employee = await _employeeRepo.GetByIdAsync(employeeId);
            if (employee == null || employee.IsDeleted)
                throw new NotFoundException($"Сотрудник с ID {employeeId} не найден.");

            ticket.AssigneeId = employeeId;
            await _ticketRepo.UpdateAsync(ticket);
        }

        public async Task ChangeStatusAsync(int ticketId, Status newStatus, int changedBy)
        {
            var ticket = await _ticketRepo.GetByIdAsync(ticketId);
            if (ticket == null)
                throw new NotFoundException($"Заявка с ID {ticketId} не найдена.");

            if (!_transitionValidator.IsTransitionAllowed(ticket.Status, newStatus))
                throw new DomainException($"Недопустимый переход из {ticket.Status} в {newStatus}.");

            var history = new TicketStatusHistory
            {
                TicketId = ticketId,
                FromStatus = ticket.Status,
                ToStatus = newStatus,
                ChangedAt = _now(),
                ChangedBy = changedBy
            };

            ticket.Status = newStatus;
            await _ticketRepo.UpdateAsync(ticket);
            await _ticketRepo.AddHistoryAsync(history);
        }

        public async Task<IEnumerable<Ticket>> GetOverdueTicketsAsync()
        {
            var all = await _ticketRepo.GetAllAsync();
            var now = _now();
            return all
                .Where(t => t.Status != Status.Closed && t.Status != Status.Cancelled)
                .Where(t => _sla.CalculateSlaDeadline(t.CreatedAt, t.Priority) < now)
                .ToList();
        }

        public async Task<Dictionary<Status, int>> GetStatisticsAsync()
            => await _ticketRepo.GetCountsByStatusAsync();

        public async Task SoftDeleteEmployeeAsync(int employeeId)
        {
            var employee = await _employeeRepo.GetByIdAsync(employeeId);
            if (employee == null)
                throw new NotFoundException($"Сотрудник с ID {employeeId} не найден.");

            if (await _employeeRepo.HasOpenTicketsAsync(employeeId))
                throw new DomainException("Нельзя удалить сотрудника, на котором висят незакрытые заявки.");

            await _employeeRepo.SoftDeleteAsync(employeeId);
        }
    }
}
