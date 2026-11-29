using ViewModels.Dependencies;

namespace ManualTestApp.TestServices;

internal class ServiceGroup : IServiceGroup
{
    public IServerService ServerService { get; set; }

    public IWindowService WindowService { get; set; }

    public IMediaPlayerService MediaPlayerService { get; set; }

    public IImageSetService ImageSetService { get; set; }

}
