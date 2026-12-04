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
        public ConfigRoot Config { get; private set; }

        public GameServer()
        {
            Config = ConfigRoot.Instance;

            listener = new(IPAddress.Any, Config.DiscoverySettings.TcpPort);
        }

        public async Task<List<TcpClient>> DiscoveryAndConnectionAsync()
        {
            List<TcpClient> clients = new();

            CancellationTokenSource tokenDiscoverySource = new();
            CancellationToken tokenDiscovery = tokenDiscoverySource.Token;

            _ = Task.Run(() => DiscoveryListenerAsync(tokenDiscovery), tokenDiscovery);

            listener.Start();
            AnsiConsole.MarkupLine($"[red](TCP) Game Server[/] waiting accepts at port [green]{Config.DiscoverySettings.TcpPort}[/]");

            var startPoint = DateTime.Now;

            CancellationToken tokenListener = default;
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(tokenListener);
            cts.CancelAfter(Config.DiscoverySettings.DiscoveryTimeout);

            while (!cts.IsCancellationRequested)
            {
                if(listener.Pending())
                {
                    var client = await listener.AcceptTcpClientAsync();
                    AnsiConsole.MarkupLine($"(TCP) [red]Game Client[/] connecting from [blue]{client.Client.RemoteEndPoint}[/]");
                    clients.Add(client);

                    if (clients.Count >= Config.GameSettings.MaxPlayerCount)
                    {
                        tokenDiscoverySource.Cancel();
                        break;
                    }
                }              

            }
            return clients;
        }
        public async Task DiscoveryListenerAsync(CancellationToken token)
        {
            var discoveryPort = Config.DiscoverySettings.DiscoveryPort;
            using UdpClient discoveryListener = new(discoveryPort);
            AnsiConsole.MarkupLine($"(UDP) [red]Discovery Listener[/] started at port [green]{discoveryPort}[/]");

            while (true)
            {
                if (token.IsCancellationRequested)
                    break;

                var result = await discoveryListener.ReceiveAsync();
                string clientMessage = Encoding.UTF8.GetString(result.Buffer);
                if (clientMessage == Config.DiscoverySettings.DiscoveryClientMessage)
                {
                    AnsiConsole.MarkupLine($"[red]Discovery Client[/] requesting a connection from address [green]{result.RemoteEndPoint.Address}[/]");
                    var response = Encoding.UTF8.GetBytes(Config.DiscoverySettings.DiscoveryServerMessage);
                    await discoveryListener.SendAsync(response, response.Length, result.RemoteEndPoint);
                }
            }

            AnsiConsole.MarkupLine($"(UDP) [red]Discovery Listener[/] finished at port [green]{discoveryPort}[/]");
        }
        public async Task WriteMessageAsync(TcpClient client, GameMessage message)
        {
            try
            {
                StreamWriter writer = new(client.GetStream());
                await writer.WriteLineAsync(JsonSerializer.Serialize<GameMessage>(message));
                await writer.FlushAsync();
            }
            catch(Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Client error:[/] {ex.Message}");
            }
            
        }
        public async Task<GameMessage?> ReadMessageAsync(TcpClient client)
        {
            try
            {
                StreamReader reader = new(client.GetStream());
                var message = await reader.ReadLineAsync();

                if (message is not null)
                    return JsonSerializer.Deserialize<GameMessage>(message);
            }
            catch(Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Client error:[/] {ex.Message}");
            }
            
            return null;
        }
    }
}
