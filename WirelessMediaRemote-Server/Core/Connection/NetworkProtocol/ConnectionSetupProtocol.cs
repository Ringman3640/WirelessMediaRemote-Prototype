using System.Net;
using System.Net.Sockets;

namespace Core.Connection.NetworkProtocol;

internal static class ConnectionSetupProtocol
{
    internal static Connection Process(Stream stream)
    {
        // Send connection acknowledgement byte
        stream.WriteByte(1);

        // Read byte from client (indicates to start sending a byte to calculate latency) (val should be 0)
        _ = stream.ReadByte();

        // Send latency calculation byte
        stream.WriteByte(0);

        // Read byte from client (request for the server timestamp) (val should be 1)
        _ = stream.ReadByte();

        // Send the current Unix timestamp in ms.
        long timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        byte[] timestampPayload = BitConverter.GetBytes(timestamp);
        if (BitConverter.IsLittleEndian) Array.Reverse(timestampPayload); // Need to convert to big endian for network transmission
        stream.Write(timestampPayload, 0, timestampPayload.Length);

        // Read byte from client (indicates to start connection; latency timestamp calc is done) (val should be 1)
        _ = stream.ReadByte();

        // Setup connection listener, send port number for listener
        using TcpListener listener = new(IPAddress.Any, 0);
        listener.Start();
        int port = ((IPEndPoint)listener.LocalEndpoint).Port;
        byte[] portPayload = BitConverter.GetBytes(port);
        if (BitConverter.IsLittleEndian) Array.Reverse(timestampPayload); // Same endianness shit from above
        stream.Write(portPayload, 0, portPayload.Length);

        // Wait for connections form client
        // Order: (1. Main line)  (2. Thumbnail line)
        TcpClient mainLineClient = listener.AcceptTcpClient();
        TcpClient thumbnailLineClient = listener.AcceptTcpClient();
        listener.Stop();

        // Connection created, return connection values
        return new Connection(mainLineClient, thumbnailLineClient);
    }
}
