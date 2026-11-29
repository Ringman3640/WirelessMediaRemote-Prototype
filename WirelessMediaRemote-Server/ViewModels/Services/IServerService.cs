namespace ViewModels.Services;

public interface IServerService
{
    event Action? ServerConnected;

    event Action? ServerDisconnected;
}
