using System;
using System.Net.Sockets;
using System.Text;

namespace TcpClientServer
{
    public static class SocketMessageHelper
    {
        public static void SendMessage(Socket socket, string message)
        {
            if (socket == null)
                throw new ArgumentNullException(nameof(socket));

            byte[] data = Encoding.UTF8.GetBytes(message);
            byte[] length = BitConverter.GetBytes(data.Length);

            socket.Send(length);
            socket.Send(data);
        }

        public static string ReceiveMessage(Socket socket)
        {
            byte[] lengthBuffer = new byte[4];
            int read = 0;

            while (read < 4)
            {
                int result = socket.Receive(lengthBuffer, read, 4 - read, SocketFlags.None);
                if (result == 0)
                    throw new SocketException((int)SocketError.ConnectionReset);
                read += result;
            }

            int messageLength = BitConverter.ToInt32(lengthBuffer, 0);

            if (messageLength <= 0 || messageLength > 1024 * 1024)
                throw new InvalidOperationException("Invalid message length");

            byte[] messageBuffer = new byte[messageLength];
            read = 0;

            while (read < messageLength)
            {
                int result = socket.Receive(messageBuffer, read, messageLength - read, SocketFlags.None);
                if (result == 0)
                    throw new SocketException((int)SocketError.ConnectionReset);
                read += result;
            }

            return Encoding.UTF8.GetString(messageBuffer);
        }
    }
}