using System;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace TcpClientServer
{
    public class TcpClientApp
    {
        private Socket clientSocket;
        private string serverAddress;
        private int serverPort;

        public TcpClientApp(string address, int port)
        {
            serverAddress = address;
            serverPort = port;
        }

        public async Task Connect()
        {
            try
            {
                clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

                IPAddress ip = IPAddress.Parse(serverAddress);
                IPEndPoint endPoint = new IPEndPoint(ip, serverPort);

                await clientSocket.ConnectAsync(endPoint);
                Console.WriteLine("Connected to server");

                Task.Run(() => ReceiveMessages());

                while (clientSocket.Connected)
                {
                    string input = Console.ReadLine();
                    if (string.IsNullOrEmpty(input))
                        continue;

                    SocketMessageHelper.SendMessage(clientSocket, input);

                    if (input.ToLower() == "exit")
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                Disconnect();
            }
        }

        private void ReceiveMessages()
        {
            while (clientSocket != null && clientSocket.Connected)
            {
                try
                {
                    string message = SocketMessageHelper.ReceiveMessage(clientSocket);
                    Console.WriteLine($"Server: {message}");
                }
                catch
                {
                    break;
                }
            }
        }

        private void Disconnect()
        {
            try
            {
                if (clientSocket != null)
                {
                    if (clientSocket.Connected)
                        clientSocket.Shutdown(SocketShutdown.Both);
                    clientSocket.Close();
                }
            }
            catch { }
        }
    }
}