using System.Windows.Media.Imaging;

namespace ViewModels.Dependencies;

public interface IImageSetService
{
    List<string>? ImagePaths { get; }

    int CurrentIndex { get; }

    event Action? ImagePathsChanged;

    event Action? CurrentIndexChanged;
}
