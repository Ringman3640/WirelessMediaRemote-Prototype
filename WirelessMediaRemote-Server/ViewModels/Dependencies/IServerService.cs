namespace ViewModels.Dependencies;

public interface IServerService
{
    event Action? ServerConnected;

    event Action? ServerDisconnected;
}
