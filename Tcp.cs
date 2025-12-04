using System;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace TcpClientServer
{
    public class TcpServer
    {
        private Socket serverSocket;
        private bool running = false;
        private int port;

        public TcpServer(int port)
        {
            this.port = port;
        }

        public void Start()
        {
            try
            {
                serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                serverSocket.Bind(new IPEndPoint(IPAddress.Any, port));
                serverSocket.Listen(10);
                running = true;

                Console.WriteLine($"Server started on port {port}");

                Task.Run(() => AcceptClients());

                Console.ReadKey();
                Stop();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private void AcceptClients()
        {
            while (running)
            {
                try
                {
                    Socket client = serverSocket.Accept();
                    Console.WriteLine($"Client connected: {client.RemoteEndPoint}");
                    Task.Run(() => HandleClient(client));
                }
                catch
                {
                    break;
                }
            }
        }

        private void HandleClient(Socket client)
        {
            try
            {
                while (client.Connected && running)
                {
                    string message = SocketMessageHelper.ReceiveMessage(client);
                    Console.WriteLine($"Received: {message}");

                    if (message.ToLower() == "exit")
                        break;

                    string response = $"Echo: {message}";
                    SocketMessageHelper.SendMessage(client, response);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Client error: {ex.Message}");
            }
            finally
            {
                try
                {
                    if (client.Connected)
                        client.Shutdown(SocketShutdown.Both);
                    client.Close();
                }
                catch { }
            }
        }

        public void Stop()
        {
            running = false;
            if (serverSocket != null)
            {
                serverSocket.Close();
            }
        }
    }
}