using Core.Connection;
using Core.Connection.NetworkProtocol;
using Shouldly;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

namespace Core.IntegrationTests;

public class ConnectionEntryPointTests
{
    [Fact]
    public void Start_ValidClientProtocol_ReturnsConnection()
    {
        TcpClient? mainLineClient = null;
        TcpClient? thumbnailLineClient = null;
        Connection.Connection? returnedConnection = null;
        Action<NetworkStream> validClientProtol = (clientStream) =>
        {
            _ = clientStream.ReadByte();
            clientStream.WriteByte(0);
            _ = clientStream.ReadByte();
            clientStream.WriteByte(1);

            byte[] timestampBuffer = new byte[8];
            clientStream.ReadExactly(timestampBuffer, 0, 8);

            clientStream.WriteByte(1);

            byte[] portBuffer = new byte[4];
            clientStream.ReadExactly(portBuffer, 0, 4);
            if (BitConverter.IsLittleEndian) Array.Reverse(portBuffer);
            int port = BitConverter.ToInt32(portBuffer);

            mainLineClient = new TcpClient();
            mainLineClient.Connect(IPAddress.Loopback, port);

            thumbnailLineClient = new TcpClient();
            thumbnailLineClient.Connect(IPAddress.Loopback, port);

            clientStream.WriteByte(1);
        };
        ConnectionEntryPoint connectionEntryPoint = new((connection) =>
        {
            returnedConnection = connection;
        });

        try
        {
            int port = connectionEntryPoint.Start();

            TcpClient clientConnector = new();
            clientConnector.Connect(IPAddress.Loopback, port);
            validClientProtol.Invoke(clientConnector.GetStream());

            // Wait for a little for the ConnectionEntryPoint to trigger the connectionHandler method
            Stopwatch sw = Stopwatch.StartNew();
            long maxWaitTimeMs = 1000;
            while (returnedConnection is null && sw.ElapsedMilliseconds < maxWaitTimeMs)
            {
                Thread.Sleep(50);
            }

            returnedConnection.ShouldNotBeNull();
        }
        finally
        {
            mainLineClient?.Close();
            thumbnailLineClient?.Close();
        }
    }
}
