using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SteamProfileExplorer.Cli
{
   /// <summary>
   /// The "response" part from Steam's reply:  a list of players
   /// </summary>
    public class PlayerList
    {
        /// <summary>
        /// The list of players returned from the Steam API.  Usually only one player is returned,
        /// but the API allows multiple players to be requested at once.
        /// </summary>
        public List<PlayerSummary> Players {get; }

        /// <summary>
        /// Creates a new PlayerList with the given list of players.  The JSON deserializer calls this for you.
        /// </summary>
        /// <param name="players">Player list from Steam API reply</param>
        public PlayerList(List<PlayerSummary> players)
        {
            Players = players;
        }

        /// <summary>
        /// String representation of the PlayerList, showing the number of players in the list.
        /// </summary>
        /// <returns> return the string representation </returns>
        public override string ToString()
        {
            return $"Players: {Players.Count}";
        }


    }
    
}