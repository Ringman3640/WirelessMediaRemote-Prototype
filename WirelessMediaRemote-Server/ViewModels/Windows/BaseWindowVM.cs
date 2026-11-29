using CommunityToolkit.Mvvm.ComponentModel;
using ViewModels.Dependencies;

namespace ViewModels.Windows;

public abstract partial class BaseWindowVM : ObservableObject
{
    protected IWindowService _winService;

    protected BaseWindowVM(IWindowService winService)
    {
        _winService = winService;
    }
}
