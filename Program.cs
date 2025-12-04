using System;
using System.Threading.Tasks;

namespace TcpClientServer
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("1 - Server");
            Console.WriteLine("2 - Client");
            Console.Write("Choice: ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Port: ");
                string portStr = Console.ReadLine();
                int port = string.IsNullOrEmpty(portStr) ? 8080 : int.Parse(portStr);

                TcpServer server = new TcpServer(port);
                server.Start();
            }
            else if (choice == "2")
            {
                Console.Write("Address: ");
                string address = Console.ReadLine();
                if (string.IsNullOrEmpty(address))
                    address = "127.0.0.1";

                Console.Write("Port: ");
                string portStr = Console.ReadLine();
                int port = string.IsNullOrEmpty(portStr) ? 8080 : int.Parse(portStr);

                TcpClientApp client = new TcpClientApp(address, port);
                await client.Connect();
            }
        }
    }
}