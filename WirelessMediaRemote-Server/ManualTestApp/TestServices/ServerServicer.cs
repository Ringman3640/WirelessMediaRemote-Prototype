using ViewModels.Dependencies;

namespace ManualTestApp.TestServices;

internal class ServerServicer : IServerService
{
    public event Action? ServerConnected = null;
    public event Action? ServerDisconnected = null;

    public void NofityServerConnected()
    {
        ServerConnected?.Invoke();
    }

    public void NofityServerDisconnected()
    {
        ServerDisconnected?.Invoke();
    }
}
