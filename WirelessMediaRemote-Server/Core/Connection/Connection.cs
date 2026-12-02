using System.Net.Sockets;

namespace Core.Connection;

internal class Connection
{
    public TcpClient MainLine { get; }

    public TcpClient ThumbnailLine { get; }

    public Connection(TcpClient mainLine, TcpClient thumbnailLine)
    {
        MainLine = mainLine;
        ThumbnailLine = thumbnailLine;
    }
}
