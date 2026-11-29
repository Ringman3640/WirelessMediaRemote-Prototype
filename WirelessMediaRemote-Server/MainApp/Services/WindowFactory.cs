using System.Windows;
using ViewModels;
using ViewModels.Windows;
using Wpf.Windows;

namespace MainApp.Services;

internal static class WindowFactory
{

    private delegate Window ViewCreator();

    private static Dictionary<Type, ViewCreator> _viewModelToViewCreator = [];

    static WindowFactory()
    {
        _viewModelToViewCreator[typeof(MainWindowVM)] = () => new MainWindow();
        _viewModelToViewCreator[typeof(MediaWindowVM)] = () => new MediaWindow();
    }

    public static Window CreateWindow(BaseWindowVM viewModel)
    {
        Type vmType = viewModel.GetType();
        if (!_viewModelToViewCreator.ContainsKey(vmType))
        {
            throw new InvalidOperationException($"WindowFactory does not have a registered Window for the type { viewModel.GetType() }");
        }

        return _viewModelToViewCreator[vmType]();
    }
}
