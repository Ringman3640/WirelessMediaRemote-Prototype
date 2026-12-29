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
    public NetworkStream ConnectorStream
    {
        get { return _serverConnection.GetStream(); }
    }

    private TcpClient _clientConnection;

    private TcpClient _serverConnection;

    public NetworkProtocolConnector(Action<NetworkStream> connectorProcess)
    {
        InitializeConnections();

        Task.Run(() =>
        {
            connectorProcess.Invoke(_clientConnection!.GetStream());
        });

        StartTimeout();
    }

    public NetworkProtocolConnector(Action<NetworkStream, TcpClient> connectorProcess)
    {
        InitializeConnections();

        Task.Run(() =>
        {
            connectorProcess.Invoke(_clientConnection!.GetStream(), _serverConnection!);
        });

        StartTimeout();
    }

    private void InitializeConnections()
    {
        using TcpListener listener = new(IPAddress.Any, 0);
        _clientConnection = new();

        listener.Start();
        int listenerPort = ((IPEndPoint)listener.LocalEndpoint).Port;
        _clientConnection.ConnectAsync(IPAddress.Loopback, listenerPort);
        _serverConnection = listener.AcceptTcpClient();
    }

    private void StartTimeout()
    {
        if (TimeoutMs <= 0)
        {
            return;
        }

        Task.Run(async () =>
        {
            await Task.Delay(TimeoutMs);
            _clientConnection!.Close();
            _serverConnection!.Close();
        });
    }
}
