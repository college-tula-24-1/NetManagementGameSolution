using ManagementGameCore;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace ManagementGameServer.Models
{
    public class GamePlayer
    {
        public Guid Id { get; private set; }
        public Player Player { get; set; }
        public TcpClient Client { get; set; }

        public GamePlayer(Player player, TcpClient client)
        {
            Id = Guid.NewGuid();
            Player = player;
            Client = client;
        }
    }
}
