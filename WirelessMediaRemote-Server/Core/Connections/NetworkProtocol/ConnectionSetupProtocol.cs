using System.Net;
using System.Net.Sockets;

namespace Core.Connections.NetworkProtocol;

internal static class ConnectionSetupProtocol
{
    /// <summary>
    /// Executes the connection setup network protocol on the given <see cref="Stream"/>.
    /// </summary>
    /// <returns>The resulting <see cref="Connection"/> on success.</returns>
    /// <remarks>
    /// This method blocks until the connection succeeds, or until an exception is generated.
    /// To cancel the process (such as for a timeout), dispose/close the provided stream object.
    /// </remarks>
    internal static Connection Process(Stream stream)
    {
        TcpClient? mainLineClient = null;
        TcpClient? thumbnailLineClient = null;

        try
        {
            // Read buffer
            // Buffer size is 1 since the remote connector should only be sending ack bytes
            byte[] readBuffer = new byte[1];

            // Send connection acknowledgement byte
            stream.WriteByte(1);

            // Read byte from client (indicates to start sending a byte to calculate latency) (val should be 0)
            // Use ReadExcalty instead of ReadByte since ReadByte does not throw on stream end
            stream.ReadExactly(readBuffer, 0, 1);

            // Send latency calculation byte
            stream.WriteByte(0);

            // Read byte from client (request for the server timestamp) (val should be 1)
            stream.ReadExactly(readBuffer, 0, 1);

            // Send the current Unix timestamp in ms.
            long timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            byte[] timestampPayload = BitConverter.GetBytes(timestamp);
            if (BitConverter.IsLittleEndian) Array.Reverse(timestampPayload); // Need to convert to big endian for network transmission
            stream.Write(timestampPayload, 0, timestampPayload.Length);

            // Read byte from client (indicates to start connection; latency timestamp calc is done) (val should be 1)
            stream.ReadExactly(readBuffer, 0, 1);

            // Setup connection listener, send port number for listener
            using TcpListener listener = new(IPAddress.Any, 0);
            listener.Start();
            int port = ((IPEndPoint)listener.LocalEndpoint).Port;
            byte[] portPayload = BitConverter.GetBytes(port);
            if (BitConverter.IsLittleEndian) Array.Reverse(portPayload); // Same endianness shit from above
            stream.Write(portPayload, 0, portPayload.Length);

            // Accept connections from client
            // Order: (1. Main line)  (2. Thumbnail line)
            Thread acceptClientThread = new(() =>
            {
                mainLineClient = listener.AcceptTcpClient();
                thumbnailLineClient = listener.AcceptTcpClient();
                listener.Stop();
            });
            acceptClientThread.Start();

            // Read byte from client (completed connections) (val should be 1)
            stream.ReadExactly(readBuffer, 0, 1);

            acceptClientThread.Join();

            // Connection created, return connection values
            return new Connection(mainLineClient!, thumbnailLineClient!);
        }
        catch
        {
            mainLineClient?.Close();
            thumbnailLineClient?.Close();
            throw;
        }
    }
}
