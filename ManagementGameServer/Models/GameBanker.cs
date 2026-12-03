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

                var reader = new StreamReader(client.GetStream());
                var playerNameJson = await reader.ReadLineAsync();
                var playerName = JsonSerializer.Deserialize<GameMessage>(playerNameJson);

                if (playerName is null || playerName.Code != GameMessageCode.PlayerName)
                {
                    client.Close();
                    continue;
                }

                players.Add(new GamePlayer(new Player(playerName.Message), client));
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

            return true;
        }

        

        
    }
}
