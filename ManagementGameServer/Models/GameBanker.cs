using ManagementGameCore;
using ManagementGameLibrary;
using Microsoft.Extensions.Configuration;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ManagementGameServer.Models
{
    public class GameBanker
    {
        Banker banker = new();
        List<GamePlayer> players = new();
        GameServer gameServer = new();

        public async Task<bool> Setup()
        {
            var clients = gameServer.DiscoveryAndConnectionAsync();

            if (clients == null || clients.Result.Count < 2)
                return false;

            foreach (var client in clients.Result)
            {
                var playerName = gameServer.ReceiveMessageAsync(client).Result;
                if (playerName is null || playerName.Code != GameMessageCode.PlayerName)
                {
                    client.Close();
                    continue;
                }

                players.Add(new GamePlayer(new Player(playerName.Message), client));
            }

            return true;
        }

        

        
    }
}
