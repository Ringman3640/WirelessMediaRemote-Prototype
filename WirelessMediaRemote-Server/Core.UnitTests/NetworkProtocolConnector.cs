using System.Net;
using System.Net.Sockets;

namespace Core.IntegrationTests;

internal class NetworkProtocolConnector
{
    /// <summary>
    /// Amount of MS until the <see cref="NetworkProtocolConnector"/> automatically exits and closes all connections. Assumes no timeout if provided 0 or negative.
    /// </summary>
    public static int TimeoutMs = 0;

    /// <summary>
    /// Stream to be consumed by the testing NetworkProtocol
    /// </summary>
    public NetworkStream ConnectorStream;

    public NetworkProtocolConnector(Action<NetworkStream> connectorProcess)
    {
        using TcpListener listener = new(IPAddress.Any, 0);
        TcpClient clientConnection = new();
        listener.Start();

        int listenerPort = ((IPEndPoint)listener.LocalEndpoint).Port;
        clientConnection.ConnectAsync(IPAddress.Loopback, listenerPort);

        TcpClient serverConnection = listener.AcceptTcpClient();
        listener.Stop();

        ConnectorStream = serverConnection.GetStream();

        Task.Run(() =>
        {
            connectorProcess.Invoke(clientConnection.GetStream());
        });

        if (TimeoutMs > 0)
        {
            Task.Run(async () =>
            {
                await Task.Delay(TimeoutMs);
                clientConnection.Close();
                serverConnection.Close();
            });
        }
    }
}
