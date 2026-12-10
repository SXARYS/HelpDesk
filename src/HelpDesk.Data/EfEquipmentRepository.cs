using HelpDesk.Core.Interfaces;
using HelpDesk.Core.Models;
using HelpDesk.Data.Models;
using HelpDesk.Data.Models;
using Microsoft.EntityFrameworkCore;
using Equipment = HelpDesk.Core.Models.Equipment;

namespace HelpDesk.Data;

public class EfEquipmentRepository : IEquipmentRepository
{
    private readonly HelpDeskContext _context;
    public EfEquipmentRepository(HelpDeskContext context) => _context = context;

    public async Task<Equipment?> GetByIdAsync(int id)
    {
        var e = await _context.Equipment.FindAsync(id);
        if (e == null) return null;
        return new Equipment { Id = e.Id, InventoryNumber = e.InventoryNumber, Name = e.Name, Department = e.Department, IsDeleted = e.IsDeleted };
    }

    public async Task<IEnumerable<Equipment>> GetAllAsync()
    {
        return await _context.Equipment.Where(e => !e.IsDeleted)
            .Select(e => new Equipment { Id = e.Id, InventoryNumber = e.InventoryNumber, Name = e.Name, Department = e.Department, IsDeleted = e.IsDeleted })
            .ToListAsync();
    }
}