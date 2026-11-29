using Microsoft.Win32;
using System.Windows;
using ViewModels;
using ViewModels.Dependencies;
using ViewModels.Windows;

namespace ManualTestApp.TestServices;

internal class WindowServicer : IWindowService
{
    private delegate Window CreateWindow();

    private Dictionary<object, Window> activeViewTable = [];

    private Dictionary<Type, CreateWindow> viewModelToViewCreator = [];

    public WindowServicer()
    {
        viewModelToViewCreator.Add(typeof(MainWindowVM), () => new Wpf.Windows.MainWindow());
        viewModelToViewCreator.Add(typeof(MediaWindowVM), () => new Wpf.Windows.MediaWindow());
    }

    public void ShowWindow(BaseWindowVM windowVM)
    {
        if (activeViewTable.ContainsKey(windowVM))
        {
            activeViewTable[windowVM].Show();
            return;
        }

        Window window = viewModelToViewCreator[windowVM.GetType()].Invoke();
        activeViewTable[windowVM] = window;
        window.DataContext = windowVM;
        window.Show();
    }

    public void CloseWindow(BaseWindowVM windowVM)
    {
        if (!activeViewTable.ContainsKey(windowVM))
        {
            return;
        }

        activeViewTable[windowVM].Close();
        activeViewTable.Remove(windowVM);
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
