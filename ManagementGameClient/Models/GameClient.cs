using ManagementGameLibrary;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ManagementGameClient.Models
{
    public class GameClient
    {
        TcpClient client;
        StreamWriter writer;
        StreamReader reader;
        ConfigRoot config = ConfigRoot.Instance;

        public async Task<IPEndPoint> DiscoveryServerAsync()
        {
            int timeout = config.DiscoverySettings.DiscoveryTimeout;
            CancellationToken cancellationToken = default;
            var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cts.CancelAfter(timeout);

            using (UdpClient discoveryClient = new())
            {
                discoveryClient.EnableBroadcast = true;

                IPEndPoint broadcastEndPoint 
                    = new(IPAddress.Broadcast, 
                          config.DiscoverySettings
                                .DiscoveryPort);

                byte[] discoveryRequest
                    = Encoding.UTF8.GetBytes(config.DiscoverySettings
                                                   .DiscoveryClientMessage);

                await discoveryClient.SendAsync(
                        discoveryRequest,
                        discoveryRequest.Length,
                        broadcastEndPoint);

                AnsiConsole.MarkupLine($"(UDP) We sended bradcast request");

                try
                {
                    var serverResponse = discoveryClient.ReceiveAsync();

                    var delayTask = Task.Delay(timeout, cts.Token);
                    var completed = await Task.WhenAny(serverResponse, delayTask);
                    if(completed == delayTask || cts.IsCancellationRequested)
                    {
                        cts.Cancel();
                        throw new TimeoutException($"Timeout {timeout}ms. is over");
                    }

                    AnsiConsole.MarkupLine($"(UDP) Server {serverResponse.Result.RemoteEndPoint} answer");
                    string serverMessage = Encoding.UTF8.GetString(serverResponse.Result.Buffer);
                    if (serverMessage == config.DiscoverySettings.GameServerMessage)
                        return serverResponse.Result.RemoteEndPoint;

                }
                catch(Exception ex)
                {
                    AnsiConsole.MarkupLine(ex.Message);
                    AnsiConsole.MarkupLine($"(UDP) [red]Not Connnection[/] and finish Timeout");
                }
            }
            return null;
        }

        public async Task ConnectionGameServerAsync()
        {
            IPEndPoint serverEndPoint = await DiscoveryServerAsync();
            if (serverEndPoint is null) return;

            using (this.client = new())
            {
                client.Connect(serverEndPoint.Address, config.DiscoverySettings.TcpPort);
                AnsiConsole.MarkupLine($"(TCP) We connected!");
                using (NetworkStream stream = client.GetStream())
                {
                    writer = new StreamWriter(stream);
                    reader = new StreamReader(stream);
                }
            }
        }
    }
}
