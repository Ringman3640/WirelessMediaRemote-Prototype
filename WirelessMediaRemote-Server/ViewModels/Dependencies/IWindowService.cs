using ViewModels.Windows;

namespace ViewModels.Dependencies;

public interface IWindowService
{
    void ShowWindow(BaseWindowVM windowVM);

    void CloseWindow(BaseWindowVM windowVM);

    string? GetFolder();

    string[]? GetFolders();
}
