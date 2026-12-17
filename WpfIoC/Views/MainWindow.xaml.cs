using System.Windows;
using WpfIoC.ViewModels;

namespace WpfIoC.Views;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        DataContext = viewModel;
        InitializeComponent();
    }
}