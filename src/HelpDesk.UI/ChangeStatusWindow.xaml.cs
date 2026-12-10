using System.Windows;
using HelpDesk.Core.Exceptions;
using HelpDesk.Core.Models;

namespace HelpDesk.UI;

public partial class ChangeStatusWindow : Window
{
    private readonly Ticket _ticket;

    public ChangeStatusWindow(Ticket ticket)
    {
        InitializeComponent();
        _ticket = ticket;
        TxtInfo.Text = $"Заявка #{ticket.Id}: {ticket.Title}\nТекущий статус: {ticket.Status}";
        CbNewStatus.ItemsSource = Enum.GetValues<Status>();
    }

    private async void BtnOk_Click(object sender, RoutedEventArgs e)
    {
        if (CbNewStatus.SelectedItem is not Status newStatus ||
            !int.TryParse(TxtChangedBy.Text, out var changedBy))
        {
            MessageBox.Show("Введите корректные данные");
            return;
        }

        try
        {
            await AppServices.TicketService.ChangeStatusAsync(_ticket.Id, newStatus, changedBy);
            DialogResult = true;
            Close();
        }
        catch (DomainException ex)
        {
            MessageBox.Show(ex.Message, "Недопустимый переход");
        }
        catch (NotFoundException ex)
        {
            MessageBox.Show(ex.Message, "Не найдено");
        }
    }
}