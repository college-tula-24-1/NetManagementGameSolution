using ManagementGameCore;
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
    public class GameBanker
    {
        // Гейм менеджер
        Banker banker = new(); 

        // Список сетевых игроков
        List<GamePlayer> players = new();

        // Сетевой менеджер
        GameServer gameServer = new(); 

        public async Task<bool> SetupAsync()
        {
            var clients = await gameServer.DiscoveryAndConnectionAsync();

            if (clients == null) // || clients.Count < 2)
                return false;

            foreach (var client in clients)
            {
                var writer = new StreamWriter(client.GetStream());
                await writer.WriteLineAsync(gameServer.Config.GameSettings.GameServerMessage);
                await writer.FlushAsync();

                var playerName = await gameServer.ReadMessageAsync(client);

                if (playerName is null || playerName.Code != GameMessageCode.PlayerName)
                {
                    client.Close();
                    continue;
                }

                var player = new Player(playerName.Message);
                banker.AddPlayer(player);
                players.Add(new GamePlayer(player, client));
            }

            //if (players.Count < 2)
            //    return false;

            var playersTable = new Table()
                                    .AddColumns("Name", "EndPoint");
            foreach (var player in players)
            {
                playersTable.AddRow(player.Player.Name, player.Client.Client.RemoteEndPoint.ToString());  
            }
            AnsiConsole.Write(playersTable);
            AnsiConsole.WriteLine();

            return true;
        }

        public void RunPlayers()
        {
            foreach (var player in players)
                Task.Run(player.Process);
        }

        public async Task Process()
        {
            try
            {
                while(true)
                {
                    banker.Round++;
                    GameMessage message = new(GameMessageCode.Round, banker.Round.ToString());
                    await BroadcastMessageAsync(message);
                }
            }
            catch(Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Exception:[/] {ex.Message}");
            }
        }

        protected async Task BroadcastMessageAsync(GameMessage message)
        {
            foreach (var player in players)
                await gameServer.WriteMessageAsync(player.Client, message);
        }
    }
}
