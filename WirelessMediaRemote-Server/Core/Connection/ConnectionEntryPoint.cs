namespace Core.Connection;

internal class ConnectionEntryPoint
{
    internal delegate void ConnectionHandler(Connection connection);

    private ConnectionHandler _connectionHandler;

    private object _stateLock;


    public ConnectionEntryPoint(ConnectionHandler connectionHandler)
    {
        _connectionHandler = connectionHandler;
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
        throw new NotImplementedException();
    }

    /// <summary>
    /// Stops listening for a connection. Does nothing if not currently listening.
    /// </summary>
    public void Stop()
    {
        throw new NotImplementedException();
    }
}
