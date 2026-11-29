namespace ViewModels.Dependencies;

public interface IServiceGroup
{
    IServerService ServerService { get; }

    IWindowService WindowService { get; }

    IMediaPlayerService MediaPlayerService { get; }

    IImageSetService ImageSetService { get; }
}
