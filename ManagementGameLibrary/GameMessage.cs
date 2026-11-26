using System;
using System.Collections.Generic;
using System.Text;

namespace ManagementGameLibrary
{
    public enum GameMessageCode
    {
        PlayerName
    }
    public class GameMessage
    {
        public GameMessageCode Code { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
