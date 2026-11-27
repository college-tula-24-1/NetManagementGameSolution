using ManagementGameLibrary;
using Microsoft.Extensions.Configuration;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace ManagementGameServer.Models
{
    public class GameServer
    {
        TcpListener listener;
        ConfigRoot config;

        public GameServer()
        {
            config = ConfigRoot.Instance;

            listener = new(IPAddress.Any, config.DiscoverySettings.TcpPort);
        }

        public async Task<List<TcpClient>> DiscoveryAndConnectionAsync()
        {
            List<TcpClient> clients = new();

            CancellationTokenSource tokenSource = new();
            CancellationToken token = tokenSource.Token;

            _ = Task.Run(() => DiscoveryListenerAsync(token), token);

            listener.Start();
            AnsiConsole.MarkupLine($"[red](TCP) Game Server[/] waiting accepts at port [green]{config.DiscoverySettings.TcpPort}[/]");

            var startPoint = DateTime.Now;

            CancellationToken listenerToken = default;
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(listenerToken);
            cts.CancelAfter(config.DiscoverySettings.DiscoveryTimeout);

            while (!cts.IsCancellationRequested)
            {
                if(listener.Pending())
                {
                    var client = await listener.AcceptTcpClientAsync();
                    AnsiConsole.MarkupLine($"(TCP) [red]Game Client[/] connecting from [blue]{client.Client.RemoteEndPoint}[/]");
                    clients.Add(client);

                    if (clients.Count >= config.GameSettings.MaxPlayerCount)
                    {
                        tokenSource.Cancel();
                        break;
                    }
                }
                

                //var duration = startPoint - DateTime.Now;
                //if(duration.Seconds > config.DiscoverySettings.DiscoveryTimeout)
                //{
                //    tokenSource.Cancel();
                //    break;
                //}
            }

            return clients;
        }
        public async Task DiscoveryListenerAsync(CancellationToken token)
        {
            var discoveryPort = config.DiscoverySettings.DiscoveryPort;
            using UdpClient discoveryListener = new(discoveryPort);
            AnsiConsole.MarkupLine($"[red]Discovery Listener (UDP)[/] started at port [green]{discoveryPort}[/]");

            while (true)
            {
                if (token.IsCancellationRequested)
                    break;

                var result = await discoveryListener.ReceiveAsync();
                string clientMessage = Encoding.UTF8.GetString(result.Buffer);
                if (clientMessage == config.DiscoverySettings.DiscoveryClientMessage)
                {
                    AnsiConsole.MarkupLine($"[red]Discovery Client[/] requesting a connection from address [green]{result.RemoteEndPoint.Address}[/]");
                    var response = Encoding.UTF8.GetBytes(config.DiscoverySettings.GameServerMessage);
                    await discoveryListener.SendAsync(response, response.Length, result.RemoteEndPoint);
                }
            }
        }
        public async Task SendMessageAsync(TcpClient client, GameMessage message)
        {
            StreamWriter writer = new(client.GetStream());
            await writer.WriteAsync(JsonSerializer.Serialize<GameMessage>(message));
            await writer.FlushAsync();
        }
        public async Task<GameMessage> ReceiveMessageAsync(TcpClient client)
        {
            StreamReader reader = new(client.GetStream());

            while(true)
            {
                var message = await reader.ReadToEndAsync();

                if(message is not null)
                    return JsonSerializer.Deserialize<GameMessage>(message);
            }
        }
    }
}
