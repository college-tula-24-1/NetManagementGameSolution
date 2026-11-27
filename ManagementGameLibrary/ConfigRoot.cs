using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace ManagementGameLibrary
{
    public class ConfigRoot
    {
        public DiscoverySettings DiscoverySettings { get; set; } = new();
        public GameSettings GameSettings {  get; set; } = new();

        public static ConfigRoot Instance
        {
            get
            {
                ConfigRoot config = new ConfigurationBuilder()
                 .SetBasePath(Directory.GetCurrentDirectory())
                 .AddJsonFile("appsettings.json", false, true)
                 .Build()
                 .Get<ConfigRoot>()!;

                if (config is null)
                    throw new FileNotFoundException("appsettings.json");

                return config;
            }
        }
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
