using ManagementGameCore;
using ManagementGameServer.Models;
using Microsoft.Extensions.Configuration;


GameBanker gameBanker = new GameBanker();
var result = await gameBanker.SetupAsync();
gameBanker.RunPlayers();




