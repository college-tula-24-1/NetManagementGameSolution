using System.Net;
using System.Net.Sockets;
using System.Text;

const int udpPort = 5001;
const int tcpPort = 5000;
const string password = "game";
const string review = "welcome";
const int timeout = 6;


using UdpClient udpClient = new(0);
udpClient.EnableBroadcast = true;

var clientEndPoint = new IPEndPoint(IPAddress.Broadcast, udpPort);


byte[] buffer = Encoding.UTF8.GetBytes(password);

IPEndPoint? serverEndPoint = null;

var answerTask = Task.Run(async () =>
{
    while (serverEndPoint is null)
    {
        UdpReceiveResult result = await udpClient.ReceiveAsync();
        string answer = Encoding.UTF8.GetString(result.Buffer);
        if (answer == review)
            serverEndPoint = result.RemoteEndPoint;
    }
});

for(int i = 0; i < timeout && serverEndPoint is null; i++)
{
    await udpClient.SendAsync(buffer, buffer.Length, clientEndPoint);
    await Task.Delay(500);
}

await answerTask.WaitAsync(TimeSpan.FromSeconds(2));

if(serverEndPoint is null)
{
    Console.WriteLine("Server not found");
    return;
}

TcpClient tcpClient = new();
await tcpClient.ConnectAsync(serverEndPoint.Address, tcpPort);
Console.WriteLine($"We connected to server { serverEndPoint }");
byte[] messageBytes = Encoding.UTF8.GetBytes("Hello");
await tcpClient.GetStream().WriteAsync(messageBytes);

var reader = new StreamReader(tcpClient.GetStream());
string? message = await reader.ReadLineAsync();
Console.WriteLine(message);


