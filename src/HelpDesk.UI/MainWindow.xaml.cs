using System.Windows;
using HelpDesk.Core.Exceptions;
using HelpDesk.Core.Models;

namespace HelpDesk.UI;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        CbStatus.ItemsSource = Enum.GetValues<Status>();
        CbStatus.SelectedIndex = -1;
        await LoadTicketsAsync();
    }

    private async Task LoadTicketsAsync()
    {
        try
        {
            TxtError.Text = "";
            var all = await AppServices.TicketRepository.GetAllAsync();
            var filtered = CbStatus.SelectedItem is Status s
                ? all.Where(t => t.Status == s)
                : all;
            GridTickets.ItemsSource = filtered.ToList();
        }
        catch (Exception ex)
        {
            TxtError.Text = ex.Message;
        }
    }

    private async void BtnRefresh_Click(object sender, RoutedEventArgs e)
        => await LoadTicketsAsync();

    private void BtnAdd_Click(object sender, RoutedEventArgs e)
    {
        var w = new AddTicketWindow { Owner = this };
        if (w.ShowDialog() == true) _ = LoadTicketsAsync();
    }

    private void BtnChangeStatus_Click(object sender, RoutedEventArgs e)
    {
        if (GridTickets.SelectedItem is not Ticket t)
        {
            TxtError.Text = "Выберите заявку";
            return;
        }
        var w = new ChangeStatusWindow(t) { Owner = this };
        if (w.ShowDialog() == true) _ = LoadTicketsAsync();
    }

    private void BtnReports_Click(object sender, RoutedEventArgs e)
    {
        var w = new ReportsWindow { Owner = this };
        w.ShowDialog();
    }
}