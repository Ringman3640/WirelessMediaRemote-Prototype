using Microsoft.Win32;
using System.Windows;
using ViewModels.Dependencies;
using ViewModels.Windows;

namespace MainApp.Services;

public class WindowService : IWindowService
{
    private Dictionary<BaseWindowVM, Window> _windowRegister = [];

    private object _accessLock = new();

    public void ShowWindow(BaseWindowVM windowVM)
    {
        lock (_accessLock)
        {
            if (_windowRegister.ContainsKey(windowVM))
            {
                _windowRegister[windowVM].Show();
                return;
            }

            Window newWindow = WindowFactory.CreateWindow(windowVM);
            _windowRegister[windowVM] = newWindow;
            newWindow.DataContext = windowVM;
            newWindow.Show();
        }
    }

    public void CloseWindow(BaseWindowVM windowVM)
    {
        lock ( _accessLock)
        {
            if (!_windowRegister.ContainsKey(windowVM))
            {
                return;
            }

            _windowRegister[windowVM].Close();
            _windowRegister[windowVM].DataContext = null;
            _windowRegister.Remove(windowVM);
        }
    }

    public string? GetFolder()
    {
        OpenFolderDialog dialog = new();
        dialog.Multiselect = false;
        if (dialog.ShowDialog() == true)
        {
            return dialog.FolderName;
        }
        return null;
    }

    public string[]? GetFolders()
    {
        OpenFolderDialog dialog = new();
        dialog.Multiselect = true;
        if (dialog.ShowDialog() == true)
        {
            return dialog.FolderNames;
        }
        return null;
    }
}
