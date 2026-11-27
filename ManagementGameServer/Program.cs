using ManagementGameCore;
using ManagementGameServer.Models;
using Microsoft.Extensions.Configuration;


GameServer gameServer = new GameServer();
var clients = await gameServer.DiscoveryAndConnectionAsync();


