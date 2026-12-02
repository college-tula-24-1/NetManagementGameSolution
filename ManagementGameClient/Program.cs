using ManagementGameClient.Models;

GamePlayer gamePlayer = new();
await gamePlayer.Setup();
gamePlayer.GameLoop();
