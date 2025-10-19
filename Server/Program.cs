using System;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Collections.Generic;


namespace Server;

internal class Program
{
    private const int Port = 8888;
    private static UdpClient udpServer;
    private static Dictionary<string, string> components = new()
    {
        { "CPU", "Intel Core i9-13900K - $589" },
        { "GPU", "NVIDIA GeForce RTX 4090 - $1599" },
        { "RAM", "Corsair Vengeance LPX 32GB - $149" },
        { "Motherboard", "ASUS ROG Strix Z790-E - $399" },
        { "SSD", "Samsung 980 Pro 1TB - $199" }
    };
    private static Dictionary<IPEndPoint, (int request, DateTime lastrequest)> clientRequest = new();
    private static int maxRequestsPerHour = 10;
    private static TimeSpan inactiveTimeout = TimeSpan.FromMinutes(10);
    private static System.Timers.Timer cleanupTimer;
    private static void CleanupInactiveClients(object? sender, System.Timers.ElapsedEventArgs e)
    {
        DateTime now = DateTime.Now;
        List<IPEndPoint> toRemove = new();
        foreach (var kvp in clientRequest)
        {
            if (now - kvp.Value.lastrequest > inactiveTimeout)
            {
                toRemove.Add(kvp.Key);
            }
        }
        foreach (var endpoint in toRemove)
        {
            clientRequest.Remove(endpoint);
        }
    }
    private static void Main(string[] args)
    {
        udpServer = new UdpClient(Port);
        Console.WriteLine("UDP Server is running on port " + Port);

        cleanupTimer = new System.Timers.Timer(60000); 
        cleanupTimer.Elapsed += CleanupInactiveClients;
        cleanupTimer.Start();
        Listen();

    }
    private static void Listen()
    {
        while (true)
        {
            IPEndPoint remoteEndPoint = null;
            byte[] data = udpServer.Receive(ref remoteEndPoint);
            string result = Encoding.UTF8.GetString(data);
            Console.WriteLine("Received request from " + remoteEndPoint + ": " + result);
            if (!clientRequest.ContainsKey(remoteEndPoint))
            {
                clientRequest[remoteEndPoint] = (0, DateTime.Now);
            }
            var (requestCount, lastRequestTime) = clientRequest[remoteEndPoint];
            if (DateTime.Now - lastRequestTime > TimeSpan.FromHours(1))
            {
                requestCount = 0;
            }
            if (requestCount >= maxRequestsPerHour)
            {
                string responseText = "Request limit exceeded. Try again later.";
                byte[] responseData = Encoding.UTF8.GetBytes(responseText);
                udpServer.Send(responseData, responseData.Length, remoteEndPoint);
                Console.WriteLine("Sent to " + remoteEndPoint + ": " + responseText);
                continue;
            }
            clientRequest[remoteEndPoint] = (requestCount + 1, DateTime.Now);
            string response;
            if (components.TryGetValue(result, out string price))
            {
                response = price;
            }
            else
            {
                response = "Component not found.";
            }
            byte[] responseBytes = Encoding.UTF8.GetBytes(response);
            udpServer.Send(responseBytes, responseBytes.Length, remoteEndPoint);
        }
    }
}