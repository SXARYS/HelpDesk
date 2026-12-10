using System.Windows;
using HelpDesk.Core.Models;

namespace HelpDesk.UI;

public partial class ReportsWindow : Window
{
    public ReportsWindow() => InitializeComponent();

    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            var stats = await AppServices.TicketService.GetStatisticsAsync();
            GridStats.ItemsSource = stats
                .Select(kv => new { Status = kv.Key.ToString(), Count = kv.Value })
                .ToList();

            var overdue = await AppServices.TicketService.GetOverdueTicketsAsync();
            GridOverdue.ItemsSource = overdue.ToList();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка");
        }
    }
}