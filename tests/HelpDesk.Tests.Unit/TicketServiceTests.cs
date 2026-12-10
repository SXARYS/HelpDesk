using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using HelpDesk.Core.Exceptions;
using HelpDesk.Core.Models;
using HelpDesk.Core.Services;
using HelpDesk.Tests.Unit.Fakes;

namespace HelpDesk.Tests.Unit
{
    public class TicketServiceTests
    {
        private static readonly DateTimeOffset FixedNow =
            new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

        private static TicketService CreateSut(
            out FakeTicketRepository tickets,
            out FakeEmployeeRepository employees)
        {
            tickets = new FakeTicketRepository();
            employees = new FakeEmployeeRepository();
            return new TicketService(tickets, employees,
                                     new StatusTransitionValidator(),
                                     new SlaCalculator(),
                                     () => FixedNow);
        }

        private static Ticket NewTicket(
            string title = "Тестовая заявка",
            string description = "Описание",
            Priority priority = Priority.Normal)
            => new() { Title = title, Description = description, Priority = priority };

        [Fact]
        public async Task CreateTicket_ValidData_ReturnsIdAndSetsStatusNew()
        {
            // Arrange
            var sut = CreateSut(out var tickets, out _);
            var ticket = NewTicket();

            // Act
            var id = await sut.CreateTicketAsync(ticket);

            // Assert
            id.Should().BePositive();
            ticket.Status.Should().Be(Status.New);
            tickets.Storage.Should().ContainSingle();
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public async Task CreateTicket_EmptyTitle_ThrowsDomainException(string title)
        {
            // Arrange
            var sut = CreateSut(out _, out _);
            var ticket = NewTicket(title);

            // Act
            Func<Task> act = () => sut.CreateTicketAsync(ticket);

            // Assert
            await act.Should().ThrowAsync<DomainException>().WithMessage("*Заголовок*");
        }

        [Fact]
        public async Task CreateTicket_TitleTooLong_ThrowsDomainException()
        {
            // Arrange
            var sut = CreateSut(out _, out _);
            var ticket = NewTicket(new string('a', 201)); // 201 символ

            // Act
            Func<Task> act = () => sut.CreateTicketAsync(ticket);

            // Assert
            await act.Should().ThrowAsync<DomainException>().WithMessage("*200*");
        }

        [Fact]
        public async Task CreateTicket_DescriptionTooLong_ThrowsDomainException()
        {
            // Arrange
            var sut = CreateSut(out _, out _);
            var ticket = NewTicket(description: new string('a', 2001)); // 2001 символ

            // Act
            Func<Task> act = () => sut.CreateTicketAsync(ticket);

            // Assert
            await act.Should().ThrowAsync<DomainException>().WithMessage("*2000*");
        }

        [Fact]
        public async Task ChangeStatus_ValidTransition_AddsHistoryAndChangesStatus()
        {
            // Arrange
            var sut = CreateSut(out var tickets, out _);
            tickets.Storage.Add(new Ticket
            {
                Id = 1,
                Title = "T",
                Description = "D",
                Priority = Priority.Normal,
                Status = Status.New
            });

            // Act
            await sut.ChangeStatusAsync(1, Status.InProgress, changedBy: 99);

            // Assert
            tickets.Storage[0].Status.Should().Be(Status.InProgress);
            tickets.History.Should().ContainSingle();
            tickets.History[0].FromStatus.Should().Be(Status.New);
            tickets.History[0].ToStatus.Should().Be(Status.InProgress);
            tickets.History[0].ChangedBy.Should().Be(99);
            tickets.History[0].ChangedAt.Should().Be(FixedNow);
        }

        [Fact]
        public async Task ChangeStatus_ClosedToNew_ThrowsDomainException()
        {
            // Arrange
            var sut = CreateSut(out var tickets, out _);
            tickets.Storage.Add(new Ticket
            {
                Id = 1,
                Title = "T",
                Description = "D",
                Priority = Priority.Normal,
                Status = Status.Closed
            });

            // Act
            Func<Task> act = () => sut.ChangeStatusAsync(1, Status.New, 1);

            // Assert
            await act.Should().ThrowAsync<DomainException>().WithMessage("*Недопустимый*");
        }

        [Fact]
        public async Task ChangeStatus_TicketNotFound_ThrowsNotFoundException()
        {
            // Arrange
            var sut = CreateSut(out _, out _);

            // Act
            Func<Task> act = () => sut.ChangeStatusAsync(999, Status.InProgress, 1);

            // Assert
            await act.Should().ThrowAsync<NotFoundException>();
        }

        [Fact]
        public async Task AssignExecutor_ValidEmployee_Assigns()
        {
            // Arrange
            var sut = CreateSut(out var tickets, out var employees);
            tickets.Storage.Add(new Ticket { Id = 1, Status = Status.New });
            employees.Storage.Add(new Employee { Id = 5, FullName = "Test" });

            // Act
            await sut.AssignExecutorAsync(1, 5);

            // Assert
            tickets.Storage[0].AssigneeId.Should().Be(5);
        }

        [Fact]
        public async Task AssignExecutor_DeletedEmployee_ThrowsNotFoundException()
        {
            // Arrange
            var sut = CreateSut(out var tickets, out var employees);
            tickets.Storage.Add(new Ticket { Id = 1, Status = Status.New });
            employees.Storage.Add(new Employee { Id = 5, IsDeleted = true });

            // Act
            Func<Task> act = () => sut.AssignExecutorAsync(1, 5);

            // Assert
            await act.Should().ThrowAsync<NotFoundException>();
        }

        [Fact]
        public async Task SoftDeleteEmployee_WithOpenTickets_ThrowsDomainException()
        {
            // Arrange
            var sut = CreateSut(out _, out var employees);
            employees.Storage.Add(new Employee { Id = 1, FullName = "X" });
            employees.HasOpenTickets = true;

            // Act
            Func<Task> act = () => sut.SoftDeleteEmployeeAsync(1);

            // Assert
            await act.Should().ThrowAsync<DomainException>().WithMessage("*незакрытые*");
        }

        [Fact]
        public async Task SoftDeleteEmployee_NotFound_ThrowsNotFoundException()
        {
            // Arrange
            var sut = CreateSut(out _, out _);

            // Act
            Func<Task> act = () => sut.SoftDeleteEmployeeAsync(999);

            // Assert
            await act.Should().ThrowAsync<NotFoundException>();
        }

        [Fact]
        public async Task SoftDeleteEmployee_WithoutOpenTickets_SetsIsDeleted()
        {
            // Arrange
            var sut = CreateSut(out _, out var employees);
            employees.Storage.Add(new Employee { Id = 1, FullName = "X" });
            employees.HasOpenTickets = false;

            // Act
            await sut.SoftDeleteEmployeeAsync(1);

            // Assert
            employees.Storage[0].IsDeleted.Should().BeTrue();
        }

        [Fact]
        public async Task GetOverdueTickets_CriticalOlderThan4Hours_ReturnsTicket()
        {
            // Arrange
            var sut = CreateSut(out var tickets, out _);
            tickets.Storage.Add(new Ticket
            {
                Id = 1,
                Status = Status.New,
                Priority = Priority.Critical,
                CreatedAt = FixedNow.AddHours(-5)
            });

            // Act
            var result = await sut.GetOverdueTicketsAsync();

            // Assert
            result.Should().ContainSingle();
        }

        [Fact]
        public async Task GetOverdueTickets_CriticalExactly4Hours_NotReturned()
        {
            // Arrange
            var sut = CreateSut(out var tickets, out _);
            tickets.Storage.Add(new Ticket
            {
                Id = 1,
                Status = Status.New,
                Priority = Priority.Critical,
                CreatedAt = FixedNow.AddHours(-4)
            });

            // Act
            var result = await sut.GetOverdueTicketsAsync();

            // Assert
            result.Should().BeEmpty();
        }

        [Fact]
        public async Task GetStatistics_ReturnsCountsByStatus()
        {
            // Arrange
            var sut = CreateSut(out var tickets, out _);
            tickets.Storage.Add(new Ticket { Id = 1, Status = Status.New });
            tickets.Storage.Add(new Ticket { Id = 2, Status = Status.New });
            tickets.Storage.Add(new Ticket { Id = 3, Status = Status.Closed });

            // Act
            var stats = await sut.GetStatisticsAsync();

            // Assert
            stats[Status.New].Should().Be(2);
            stats[Status.Closed].Should().Be(1);
            stats[Status.InProgress].Should().Be(0);
        }
    }
}
