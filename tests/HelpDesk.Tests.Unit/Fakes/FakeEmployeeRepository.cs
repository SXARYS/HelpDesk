using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HelpDesk.Core.Interfaces;
using HelpDesk.Core.Models;

namespace HelpDesk.Tests.Unit.Fakes
{
    public class FakeEmployeeRepository : IEmployeeRepository
    {
        public List<Employee> Storage { get; } = new();
        public bool HasOpenTickets { get; set; }

        public Task<Employee?> GetByIdAsync(int id)
            => Task.FromResult(Storage.FirstOrDefault(e => e.Id == id));

        public Task<IEnumerable<Employee>> GetAllAsync()
            => Task.FromResult<IEnumerable<Employee>>(
                Storage.Where(e => !e.IsDeleted));

        public Task<bool> HasOpenTicketsAsync(int employeeId)
            => Task.FromResult(HasOpenTickets);

        public Task SoftDeleteAsync(int employeeId)
        {
            var emp = Storage.FirstOrDefault(e => e.Id == employeeId);
            if (emp != null) emp.IsDeleted = true;
            return Task.CompletedTask;
        }
    }
}
