using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class netTestCSharp
{
    private const int port = 11000;
    private static IPAddress broadcast = IPAddress.Parse("127.0.0.1");
    
    static void Main(string[] args)
    {
        Console.Write("Is this a Server? (y/n): ");
        while (true)
        {
            switch (Console.ReadKey().Key)
            {
                case ConsoleKey.Y:
                    ServerLogic();
                    break;
                case ConsoleKey.N:
                    ClientLogic();
                    break;
                default:
                    Console.WriteLine("\nWrong input! Try again.");
                    break;
            }
        }
    }

    static void ServerLogic()
    {
        Console.WriteLine("\nServer is starting...");
        
        UdpClient listener = new UdpClient(port);
        IPEndPoint groupEP = new IPEndPoint(IPAddress.IPv6Any, port);

        try
        {
            while (true)
            {
                Console.WriteLine("Waiting for broadcast");
                byte[] bytes = listener.Receive(ref groupEP);

                Console.WriteLine($"Received broadcast from {groupEP} :");
                Console.WriteLine($" {Encoding.ASCII.GetString(bytes, 0, bytes.Length)}");
            }
        }
        catch (SocketException e)
        {
            Console.WriteLine(e);
        }
        finally
        {
            listener.Close();
        }
    }
    
    static void ClientLogic()
    {
        Console.WriteLine("\nClient is starting...");
        
        Socket s = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        s.EnableBroadcast = true;

        string testString = "Hello World!";
        byte[] sendbuf = Encoding.ASCII.GetBytes(testString);
        IPEndPoint ep = new IPEndPoint(broadcast, port);

        s.SendTo(sendbuf, ep);

        Console.WriteLine("Message sent to the broadcast address");
        Console.ReadKey();
    }
}