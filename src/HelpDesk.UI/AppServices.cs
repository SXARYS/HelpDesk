using HelpDesk.Core.Interfaces;
using HelpDesk.Core.Services;
using HelpDesk.Data;
using HelpDesk.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace HelpDesk.UI;

public static class AppServices
{
    public static TicketService TicketService { get; private set; } = null!;
    public static ITicketRepository TicketRepository { get; private set; } = null!;
    public static IEmployeeRepository EmployeeRepository { get; private set; } = null!;
    public static IEquipmentRepository EquipmentRepository { get; private set; } = null!;

    public static void Init()
    {
        var cs = "Host=localhost;Port=5432;Database=helpdesk;Username=postgres;Password=postgres";

        var optionsBuilder = new DbContextOptionsBuilder<HelpDeskContext>();
        optionsBuilder.UseNpgsql(cs);

        var context = new HelpDeskContext(optionsBuilder.Options);

        TicketRepository = new EfTicketRepository(context);
        EmployeeRepository = new EfEmployeeRepository(context);
        EquipmentRepository = new EfEquipmentRepository(context);

        TicketService = new TicketService(
            TicketRepository,
            EmployeeRepository,
            new StatusTransitionValidator(),
            new SlaCalculator());
    }
}