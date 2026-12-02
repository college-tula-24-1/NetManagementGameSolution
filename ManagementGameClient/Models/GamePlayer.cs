using ManagementGameCore;
using ManagementGameLibrary;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace ManagementGameClient.Models
{
    public class GamePlayer
    {
        GameClient client = new();
        Player? player;

        public async Task Setup()
        {
            bool resultOk = client.ConnectionGameServer();
            if(!resultOk)
            {
                AnsiConsole.MarkupLine("Sorry, not fount game server, or connection error");
                return;
            }

            var name = AnsiConsole.Ask<string>("Input your [green]name: [/]");
            player = new Player(name);
            var message = new GameMessage()
            {
                Code = GameMessageCode.PlayerName,
                Message = name
            };
            await client.WriteMessageAsync(message);
        }

        public void GameLoop()
        {
            while(true)
            {

            }
        }
    }
}
