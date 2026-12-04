using ManagementGameCore;
using ManagementGameLibrary;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace ManagementGameClient.Models
{
    public class GamePlayer
    {
        GameClient client = new();
        Player? player;

        public async Task SetupAsync()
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
            //await client.WriteMessageAsync(message);

            string? messageGameServer = null;

            while (true)
            {
                messageGameServer = await client.Reader.ReadLineAsync();
                if (!String.IsNullOrEmpty(messageGameServer))
                    break;
            }
            AnsiConsole.MarkupLine($"{messageGameServer}");
            await client.Writer.WriteLineAsync(JsonSerializer.Serialize<GameMessage>(message));
            await client.Writer.FlushAsync();
        }

        public void GameLoop()
        {
            try
            {
                while (true)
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
