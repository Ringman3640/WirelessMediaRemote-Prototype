using LibVLCSharp.Shared;

namespace ViewModels.Dependencies;

public interface IMediaPlayerService
{
    public MediaPlayer? Player { get; }

    public void OnMediaPlayerElementLoaded();

    public void OnMediaPlayerElementUnloaded();

    public event Action? PlayerChanged;
}
