namespace Core.Connections.NetworkProtocol;

internal static class ReceiveMessageProtocol
{
    internal static Message Process(Stream receivingStream)
    {
        // Get length of message bytes
        byte[] messageLengthBytes = new byte[4]; // Message length is a signed int32
        receivingStream.ReadExactly(messageLengthBytes);
        if (BitConverter.IsLittleEndian) Array.Reverse(messageLengthBytes); // Convert from network endianness if needed
        int messageLength = BitConverter.ToInt32(messageLengthBytes);

        // Read message
        byte[] messageBytes = new byte[messageLength];
        receivingStream.ReadExactly(messageBytes);
        return Message.Parser.ParseFrom(messageBytes);
    }
}
