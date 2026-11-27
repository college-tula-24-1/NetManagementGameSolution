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
            using(UdpClient discoveryClient = new())
            {
                discoveryClient.EnableBroadcast = true;
                discoveryClient.Client.ReceiveTimeout 
                    = config.DiscoverySettings
                            .DiscoveryTimeout * 1000;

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
                    var serverResponse = await discoveryClient.ReceiveAsync();
                    AnsiConsole.MarkupLine($"(UDP) Server {serverResponse.RemoteEndPoint} answer");
                    string serverMessage = Encoding.UTF8.GetString(serverResponse.Buffer);
                    if (serverMessage == config.DiscoverySettings.GameServerMessage)
                        return serverResponse.RemoteEndPoint;
                }
                catch(Exception ex)
                {
                    AnsiConsole.MarkupLine($"(UDP) [red]Not Connnection[/] and finish Timeout");
                }
            }
            return null;
        }

        public async Task ConnectionGameServerAsync()
        {
            IPEndPoint serverEndPoint = await DiscoveryServerAsync();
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
