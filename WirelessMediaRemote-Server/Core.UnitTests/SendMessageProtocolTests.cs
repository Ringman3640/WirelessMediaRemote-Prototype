using Core.Connections.NetworkProtocol;
using Google.Protobuf;
using Shouldly;

namespace Core.UnitTests;

public class SendMessageProtocolTests
{
    private Message _testMessage1;

    public SendMessageProtocolTests()
    {
        _testMessage1 = new()
        {
            TransactionId = 100,
            Type = MessageType.Unspecified
        };
    }

    [Fact]
    public void Process_TestMessage1_SentCorrectMessageBytesLength()
    {
        int messageBytesLength = _testMessage1.ToByteArray().Length;
        using MemoryStream memStream = new();

        SendMessageProtocol.Process(memStream, _testMessage1);
        memStream.Seek(0, SeekOrigin.Begin);
        byte[] sentMessageLengthBytes = new byte[4];
        memStream.ReadExactly(sentMessageLengthBytes);
        if (BitConverter.IsLittleEndian) Array.Reverse(sentMessageLengthBytes);
        int sentMessageLength = BitConverter.ToInt32(sentMessageLengthBytes);

        sentMessageLength.ShouldBe(messageBytesLength);
    }

    [Fact]
    public void Process_TestMessage1_SentCorrentMessageContents()
    {
        int messageBytesLength = _testMessage1.ToByteArray().Length;
        using MemoryStream memStream = new();

        SendMessageProtocol.Process(memStream, _testMessage1);
        memStream.Seek(4, SeekOrigin.Begin); // Seek to begining + 4 (skip message length bytes)
        byte[] sentMessageBytes = new byte[messageBytesLength];
        memStream.ReadExactly(sentMessageBytes);
        Message sentMessage = Message.Parser.ParseFrom(sentMessageBytes);

        sentMessage.TransactionId.ShouldBe(_testMessage1.TransactionId);
        sentMessage.Type.ShouldBe(_testMessage1.Type);
    }
}
