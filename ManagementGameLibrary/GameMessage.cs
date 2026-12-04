using System;
using System.Collections.Generic;
using System.Text;

namespace ManagementGameLibrary
{
    public enum GameMessageCode
    {
        PlayerName,
        Round
    }
    public class GameMessage
    {
        public GameMessageCode Code { get; set; }
        public string Message { get; set; } = string.Empty;

        public GameMessage() { }
        public GameMessage(GameMessageCode code, string message)
        {
            Code = code;
            Message = message;
        }
    }
}
