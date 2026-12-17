using System.Windows;
using WpfIoC.Views;

namespace WpfIoC;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        var view = new MainWindow(new ViewModels.MainViewModel(new Services.CosaService(new Repositories.CosaRepository())));
        view.Show();
    }
}
