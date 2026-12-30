using Google.Protobuf;

namespace Core.Connections.NetworkProtocol;

internal static class SendMessageProtocol
{
    internal static void Process(Stream sendingStream, Message message)
    {
        byte[] messageBytes = message.ToByteArray();
        int messageSize = messageBytes.Length;

        // Send message byte size
        byte[] messageSizePayload = BitConverter.GetBytes(messageSize);
        if (BitConverter.IsLittleEndian) Array.Reverse(messageSizePayload); // Convert to network endianness if needed
        sendingStream.Write(messageSizePayload);

        // Send message
        sendingStream.Write(messageBytes);
    }
}
