using ManagementGameLibrary;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Text.Json;

namespace ManagementGameClient.Models
{
    public class GameClient
    {
        TcpClient client;
        public StreamWriter Writer { get; set; }
        public StreamReader Reader { get; set; }
        ConfigRoot config = ConfigRoot.Instance;

        public IPEndPoint? DiscoveryServer()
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

                discoveryClient.Send(
                        discoveryRequest,
                        discoveryRequest.Length,
                        broadcastEndPoint);

                AnsiConsole.MarkupLine($"(UDP) We sended bradcast request");

                try
                {
                    var serverResponse = discoveryClient.ReceiveAsync();

                    var delayTask = Task.Delay(timeout, cts.Token);
                    var completed = Task.WhenAny(serverResponse, delayTask);
                    if(completed == delayTask || cts.IsCancellationRequested)
                    {
                        cts.Cancel();
                        throw new TimeoutException($"Timeout {timeout}ms. is over");
                    }

                    AnsiConsole.MarkupLine($"(UDP) Server {serverResponse.Result.RemoteEndPoint} answer");
                    string serverMessage = Encoding.UTF8.GetString(serverResponse.Result.Buffer);
                    if (serverMessage == config.DiscoverySettings.DiscoveryServerMessage)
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

        public bool ConnectionGameServer()
        {
            IPEndPoint? serverEndPoint = DiscoveryServer();
            if (serverEndPoint is null) return false;

            this.client = new();
            try
            {
                client.Connect(serverEndPoint.Address, config.DiscoverySettings.TcpPort);
                AnsiConsole.MarkupLine($"(TCP) We connected!");

                Writer = new StreamWriter(client.GetStream());
                Reader = new StreamReader(client.GetStream());

            }
            catch(Exception ex)
            {
                AnsiConsole.MarkupLine($"[red](TCP) Error: [/]{ex.Message}");
                client?.Dispose();
                return false;
            }

            return true;
        }

        public async Task WriteMessageAsync(GameMessage message)
        {
            await Writer.WriteAsync(JsonSerializer.Serialize(message));
            await Writer.FlushAsync();
        }

        public async Task<GameMessage> ReadMessageAsync()
        {
            while (true)
            {
                var message = await Reader.ReadToEndAsync();

                if (message is not null)
                    return JsonSerializer.Deserialize<GameMessage>(message)!;
            }
        }

    }
}
