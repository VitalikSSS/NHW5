using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace NHW5;
internal class Program
{
    private const int Port = 8888;
    private static void Main(string[] args)
    {
        UdpClient udpClient = new UdpClient();
        IPEndPoint serverEndPoint = new IPEndPoint(IPAddress.Loopback, Port);

        Console.WriteLine("Enter the name of the component to request a price.Write exit to exit");
        while (true)
        {
            Console.WriteLine("Request: ");
            string request = Console.ReadLine();
            if (request.ToLower() == "exit") break;

            byte[] data = Encoding.UTF8.GetBytes(request);
            udpClient.Send(data, data.Length, serverEndPoint);

            IPEndPoint remoteEndPoint = null;
            byte[] response = udpClient.Receive(ref remoteEndPoint);
            string responseText = Encoding.UTF8.GetString(response);
            
            Console.WriteLine("Response from the server: " + responseText);
        }
        udpClient.Close();
    }
}
