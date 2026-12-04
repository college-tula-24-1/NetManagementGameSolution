using ManagementGameCore;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace ManagementGameServer.Models
{
    public class GamePlayer
    {
        public Player Player { get; set; }
        public TcpClient Client { get; set; }

        public GamePlayer(Player player, TcpClient client)
        {
            Player = player;
            Client = client;
        }

        public async Task Process()
        {
            try
            {
                while(true)
                {

                }
            }
            catch(Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Exception:[/] {ex.Message}");
            }
        }
    }
}
