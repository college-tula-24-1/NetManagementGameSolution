using System.Net;
using System.Net.Sockets;
using System.Text;

const int udpPort = 5001;
const int tcpPort = 5000;
const string password = "game";
const string review = "welcome";

List <TcpClient> clients = new();


// TcpListener
TcpListener tcpServer = new(IPAddress.Any, tcpPort);
tcpServer.Start();

var tcpTask = Task.Run(async () =>
{
    Console.WriteLine("Tcp Server listen....");

    while (true)
    {
        TcpClient client = await tcpServer.AcceptTcpClientAsync();
        clients.Add(client);
        Console.WriteLine($"Client {client.Client.RemoteEndPoint} accept");
        Console.WriteLine("Tcp Server Accept Client");

        NetworkStream stream = client.GetStream();
        StreamReader reader = new StreamReader(stream);
        StreamWriter writer = new StreamWriter(stream);

        string? message = await reader.ReadLineAsync();
        Console.WriteLine($"Client {client.Client.RemoteEndPoint} sended message: {message}");

        await writer.WriteLineAsync(review);
        await writer.FlushAsync();
        Console.WriteLine("Tcp Server Answer To Client");
    }

    
});

// UpdDiscovery
using UdpClient udpDiscovery = new UdpClient();
udpDiscovery.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
udpDiscovery.Client.Bind(new IPEndPoint(IPAddress.Any, udpPort));

while(true)
{
    Console.WriteLine("Udp Server listen...");
    UdpReceiveResult result = await udpDiscovery.ReceiveAsync();
    string message = Encoding.UTF8.GetString(result.Buffer);
    Console.WriteLine("Udp Server Receive Client");

    if(message == password)
    {
        byte[] buffer = Encoding.UTF8.GetBytes(review);
        await udpDiscovery.SendAsync(buffer, buffer.Length, result.RemoteEndPoint);
        Console.WriteLine("Udp Server answer");
    }
}



