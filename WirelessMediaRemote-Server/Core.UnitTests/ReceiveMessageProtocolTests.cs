using Core.Connections.NetworkProtocol;
using Shouldly;

namespace Core.UnitTests;

public class ReceiveMessageProtocolTests
{
    private Message _testMessage1;

    public ReceiveMessageProtocolTests()
    {
        _testMessage1 = new()
        {
            TransactionId = 100,
            Type = MessageType.Unspecified
        };
    }

    [Fact]
    public void Process_StreamWithTestMessage1_ReturnsEquivalentMessage()
    {
        using MemoryStream memStream = new();
        SendMessageProtocol.Process(memStream, _testMessage1);
        memStream.Seek(0, SeekOrigin.Begin);

        Message receivedMessage = ReceiveMessageProtocol.Process(memStream);

        receivedMessage.TransactionId.ShouldBe(_testMessage1.TransactionId);
        receivedMessage.Type.ShouldBe(_testMessage1.Type);
    }

    [Fact]
    public void Process_StreamWithTestMessage1_ReadsToEndOfStream()
    {
        using MemoryStream memStream = new();
        SendMessageProtocol.Process(memStream, _testMessage1);
        memStream.Seek(0, SeekOrigin.Begin);

        _ = ReceiveMessageProtocol.Process(memStream);

        memStream.Position.ShouldBe(memStream.Length);
    }
}
