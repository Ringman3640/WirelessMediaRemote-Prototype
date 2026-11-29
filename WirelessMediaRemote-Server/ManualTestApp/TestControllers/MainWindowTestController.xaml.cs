using ManualTestApp.TestServices;
using System.Windows;
using ViewModels;
using ViewModels.Dependencies;

namespace ManualTestApp.TestControllers;

/// <summary>
/// Interaction logic for MainWindowTestController.xaml
/// </summary>
public partial class MainWindowTestController : Window
{
    IServiceGroup _serviceGroup;

    public MainWindowTestController()
    {
        InitializeComponent();
        this.Loaded += OnLoad;

        ServerServicer serverServicer = new();

        this.NofityConnectedButton.Click += NotifyServerConnected;
        this.NofityDisconnectedButton.Click += NotifyServerDisconnected;

        _serviceGroup = new ServiceGroup()
        {
            ServerService = new ServerServicer(),
            WindowService = new WindowServicer(),
            ImageSetService = new ImageSetServicer([]),
            MediaPlayerService = new MediaPlayerServicer(),
        };
    }

    public void OnLoad(object sender, RoutedEventArgs e)
    {
        Wpf.Windows.MainWindow window = new();
        window.DataContext = new MainWindowVM(_serviceGroup);
        window.Closed += (object? sender, EventArgs e) => this.Close();
        this.Closed += (object? sender, EventArgs e) => window.Close();
        window.Show();
    }

    public void NotifyServerConnected(object sender, RoutedEventArgs e)
    {
        ServerServicer servicer = (ServerServicer)_serviceGroup.ServerService;
        servicer.NofityServerConnected();
    }

    public void NotifyServerDisconnected(object sender, RoutedEventArgs e)
    {
        ServerServicer servicer = (ServerServicer)_serviceGroup.ServerService;
        servicer.NofityServerDisconnected();
    }
}
