using System.Windows;
using ViewModels.Dependencies;
using ViewModels.UserControls;

namespace ManualTestApp.TestWindows;

/// <summary>
/// Interaction logic for ImageSetDisplayTestWindow.xaml
/// </summary>
public partial class ImageSetDisplayTestWindow : Window
{
    private IImageSetService _imageSetService;

    public ImageSetDisplayTestWindow(IImageSetService imageSetService)
    {
        InitializeComponent();
        _imageSetService = imageSetService;
        this.Loaded += OnLoad;
    }

    public void OnLoad(object sender, EventArgs e)
    {
        ImageSetDisplayElement.DataContext = new ImageSetDisplayVM(_imageSetService);
    }
}
