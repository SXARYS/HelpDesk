using System.Configuration;
using System.Data;
using System.Windows;

namespace HelpDesk.UI;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        try
        {
            AppServices.Init();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка подключения к БД:\n{ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
        }
    }
}

