using Google.Protobuf;
using System.Net;
using System.Net.Sockets;

namespace Core.Connections;

internal class DiscoveryResponder
{
    public bool Listening
    {
        get { return _responderThread is not null; }
    }

    private readonly int _listeningPort;

    private readonly int _redirectPort;

    private Thread? _responderThread;

    private UdpClient? _udpClient;

    private readonly object _changeStateLock;

    public DiscoveryResponder(int listeningPort, int redirectToPort)
    {
        _listeningPort = listeningPort;
        _redirectPort = redirectToPort;
        _responderThread = null;
        _changeStateLock = new object();
        _udpClient = null;
    }

    public void Start()
    {
        lock (_changeStateLock)
        {
            if (Listening)
            {
                return;
            }

            _udpClient = new UdpClient();
            _udpClient.Client.Bind(new IPEndPoint(IPAddress.Any, _listeningPort));

            _responderThread = new Thread(ResponderThreadProcess)
            {
                IsBackground = true
            };

            _responderThread.Start();
        }
    }

    public void Stop()
    {
        lock ( _changeStateLock)
        {
            if (!Listening)
            {
                return;
            }

            _udpClient?.Dispose();
            _responderThread?.Join();
            _udpClient = null;
            _responderThread = null;
        }
    }

    private void ResponderThreadProcess()
    {
        try
        {
            IPEndPoint receivedFrom = new(IPAddress.Any, 0);

            while (true)
            {
                byte[] received = _udpClient!.Receive(ref receivedFrom);
                DiscoveryRequest discoveryRequest = DiscoveryRequest.Parser.ParseFrom(received);

                DiscoveryResponse discoveryResponse = new()
                {
                    ConnectPort = _redirectPort,
                    HostName = Dns.GetHostName()
                };
                byte[] responseBytes = discoveryResponse.ToByteArray();
                IPEndPoint sendTo = new(receivedFrom.Address, discoveryRequest.ResponsePort);

                lock ( _changeStateLock)
                {
                    _udpClient.Send(
                        dgram: responseBytes,
                        bytes: responseBytes.Length,
                        endPoint: sendTo);
                }
                
            }
        }
        catch
        {
            return;
        }
    }
}
