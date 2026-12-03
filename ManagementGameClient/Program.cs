using ManagementGameClient.Models;

GamePlayer gamePlayer = new();
await gamePlayer.SetupAsync();
gamePlayer.GameLoop();
