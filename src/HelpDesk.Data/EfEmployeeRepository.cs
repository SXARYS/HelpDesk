using HelpDesk.Core.Interfaces;
using HelpDesk.Core.Models;
using HelpDesk.Data.Models;
using HelpDesk.Data.Models;
using Microsoft.EntityFrameworkCore;
using Employee = HelpDesk.Core.Models.Employee;

namespace HelpDesk.Data;

public class EfEmployeeRepository : IEmployeeRepository
{
    private readonly HelpDeskContext _context;
    public EfEmployeeRepository(HelpDeskContext context) => _context = context;

    public async Task<Employee?> GetByIdAsync(int id)
    {
        var e = await _context.Employees.FindAsync(id);
        if (e == null) return null;
        return new Employee { Id = e.Id, FullName = e.FullName, Position = e.Position, Department = e.Department, IsDeleted = e.IsDeleted };
    }

    public async Task<IEnumerable<Employee>> GetAllAsync()
    {
        return await _context.Employees.Where(e => !e.IsDeleted)
            .Select(e => new Employee { Id = e.Id, FullName = e.FullName, Position = e.Position, Department = e.Department, IsDeleted = e.IsDeleted })
            .ToListAsync();
    }

    public async Task<bool> HasOpenTicketsAsync(int employeeId)
    {
        return await _context.Tickets.AnyAsync(t => t.AssigneeId == employeeId && t.Status != "Closed" && t.Status != "Cancelled");
    }

    public async Task SoftDeleteAsync(int employeeId)
    {
        var emp = await _context.Employees.FindAsync(employeeId);
        if (emp != null) { emp.IsDeleted = true; await _context.SaveChangesAsync(); }
    }
}