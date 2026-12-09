using Core.Connection.NetworkProtocol;
using Shouldly;
using System.Net;
using System.Net.Sockets;

namespace Core.IntegrationTests;

public class ConnectionSetupProtocolTests
{
    public ConnectionSetupProtocolTests()
    {
        //NetworkProtocolConnector.TimeoutMs = 1000;
    }

    [Fact]
    public void Process_ValidCommunication_ShouldCompleteConnection()
    {
        TcpClient? mainLineClient = null;
        TcpClient? thumbnailLineClient = null;
        try
        {
            NetworkProtocolConnector connector = new((client) =>
            {
                _ = client.ReadByte();
                client.WriteByte(0);
                _ = client.ReadByte();
                client.WriteByte(1);

                byte[] timestampBuffer = new byte[8];
                client.ReadExactly(timestampBuffer, 0, 8);

                client.WriteByte(1);

                byte[] portBuffer = new byte[4];
                client.ReadExactly(portBuffer, 0, 4);
                if (BitConverter.IsLittleEndian) Array.Reverse(portBuffer);
                int port = BitConverter.ToInt32(portBuffer);

                mainLineClient = new TcpClient();
                mainLineClient.Connect(IPAddress.Loopback, port);

                thumbnailLineClient = new TcpClient();
                thumbnailLineClient.Connect(IPAddress.Loopback, port);
            });

            Core.Connection.Connection? connection = ConnectionSetupProtocol.Process(connector.ConnectorStream);

            connection.ShouldNotBeNull();
        }
        finally
        {
            mainLineClient?.Close();
            thumbnailLineClient?.Close();
        }
    }
}
