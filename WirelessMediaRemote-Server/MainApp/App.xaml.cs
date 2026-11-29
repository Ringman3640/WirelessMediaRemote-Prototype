using System.Windows;
using Wpf.Windows;
using ViewModels;
using ViewModels.Dependencies;
using MainApp.Services;

namespace MainApp;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application, IServiceGroup
{
    public IWindowService WindowService { get; }

    public App()
    {
        WindowService = new WindowService();
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        MainWindow mainWindow = new();
        MainWindowVM mainWindowVM = new(this);

        mainWindow.DataContext = mainWindowVM;
        mainWindow.Show();
    }
}
