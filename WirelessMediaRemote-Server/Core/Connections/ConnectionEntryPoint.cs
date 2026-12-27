using Core.Connections.NetworkProtocol;
using System.Net;
using System.Net.Sockets;

namespace Core.Connections;

internal class ConnectionEntryPoint
{
    internal static readonly TimeSpan ConnectionTimeout = TimeSpan.FromSeconds(5);

    internal delegate void ConnectionHandler(Connection connection);

    private readonly ConnectionHandler _connectionHandler;

    private readonly TcpListener _listener;

    private readonly Thread _listeningThread;

    // For some fucking reason the Active command on TcpListener is protected so I can't access it.
    // Need to create a separate bool for knowing if the listener is running. 
    private bool _listenerActive;

    private object _stateLock;

    public ConnectionEntryPoint(ConnectionHandler connectionHandler)
    {
        _connectionHandler = connectionHandler;
        _listener = new TcpListener(IPAddress.Any, 0); // 0 indicates use ephemeral port
        _listeningThread = new Thread(ListenerThreadProcess);
        _listenerActive = false;
        _stateLock = new object();
    }

    /// <summary>
    /// Starts listening for a connection.
    /// </summary>
    /// <returns>The port number being listened.</returns>
    /// <remarks>
    /// Listing only lasts for one completed connection. Calls the provided ConnectionHandler when connection is established.
    /// </remarks>
    public int Start()
    {
        lock (_stateLock)
        {
            if (!_listenerActive)
            {
                _listener.Start();
                _listenerActive = true;
                _listeningThread.Start();
            }

            return ((IPEndPoint)_listener.LocalEndpoint).Port;
        }
    }

    /// <summary>
    /// Stops listening for a connection. Does nothing if not currently listening.
    /// </summary>
    public void Stop()
    {
        lock (_stateLock)
        {
            if (!_listenerActive)
            {
                return;
            }

            _listenerActive = false;
            _listener.Stop();
        }

        _listeningThread.Join();
    }

    private void ListenerThreadProcess()
    {
        while (true)
        {
            lock (_stateLock)
            {
                if (!_listenerActive)
                {
                    return;
                }
            }

            try
            {
                TcpClient client = _listener.AcceptTcpClient();
                client.NoDelay = true;

                using System.Threading.Timer timeoutTimer = new((state) =>
                {
                    client.Close();
                });
                timeoutTimer.Change(ConnectionTimeout, Timeout.InfiniteTimeSpan); // Start timeout
                Connection connection = ConnectionSetupProtocol.Process(client.GetStream()); // Process connection
                timeoutTimer.Change(Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan); // Stop timeout
                _connectionHandler.Invoke(connection);
            }
            catch
            {
                // InvalidOperationException shouldn't ever be thrown since the listener is always started
                // Only exception possible is SocketException, which means the connecting socket failed
                // In this case, keep the listner running
                // Expected behavior is to keep running until a successful connection is made
                // Basically do nothing with the exception
                continue;
            }
        }
    }
}
