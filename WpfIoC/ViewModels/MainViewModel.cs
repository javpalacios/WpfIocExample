using CommunityToolkit.Mvvm.ComponentModel;
using WpfIoC.Models;
using WpfIoC.Services;

namespace WpfIoC.ViewModels;

public partial class MainViewModel(CosaService cosaService) : ObservableObject
{

    [ObservableProperty]
    private List<Cosa> _cosas = cosaService.GetAll();
}
