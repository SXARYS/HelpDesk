using System.Windows;
using HelpDesk.Core.Exceptions;
using HelpDesk.Core.Models;

namespace HelpDesk.UI;

public partial class AddTicketWindow : Window
{
    public AddTicketWindow() => InitializeComponent();

    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            CbAuthor.ItemsSource = (await AppServices.EmployeeRepository.GetAllAsync()).ToList();
            _ = ((List<Employee>)CbAuthor.ItemsSource).First().FullName;
            CbEquipment.ItemsSource = (await AppServices.EquipmentRepository.GetAllAsync()).ToList();
            CbPriority.ItemsSource = Enum.GetValues<Priority>();
            CbPriority.SelectedItem = Priority.Normal;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка загрузки");
        }
    }

    private async void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (CbAuthor.SelectedItem is not Employee author ||
                CbEquipment.SelectedItem is not Equipment eq ||
                CbPriority.SelectedItem is not Priority pr)
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            var ticket = new Ticket
            {
                AuthorId = author.Id,
                EquipmentId = eq.Id,
                Title = TxtTitle.Text,
                Description = TxtDescription.Text,
                Priority = pr
            };

            await AppServices.TicketService.CreateTicketAsync(ticket);
            DialogResult = true;
            Close();
        }
        catch (DomainException ex)
        {
            MessageBox.Show(ex.Message, "Ошибка валидации");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка");
        }
    }
}