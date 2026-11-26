using System;
using System.Collections.Generic;
using System.Text;

namespace ManagementGameLibrary
{
    public class ConfigRoot
    {
        public DiscoverySettings DiscoverySettings { get; set; } = new();
        public GameSettings GameSettings {  get; set; } = new();
    }
    public class DiscoverySettings
    {
        public int TcpPort { get; set; }
        public int DiscoveryPort { get; set; }
        public string GameServerMessage { get; set; } = string.Empty;
        public string DiscoveryClientMessage { get; set; } = string.Empty;
        public int DiscoveryTimeout { get; set; }
    }

    public class GameSettings
    {
        public int MaxPlayerCount { get; set; }
    }


}
