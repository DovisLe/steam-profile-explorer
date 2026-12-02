using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SteamProfileExplorer.Cli
{
    /// <summary>
    /// The whole JSON reply from GetPlayerSummaries
    /// </summary>
    /// <param name="Response"></param>
    public class PlayerSummariesResponse
    {
        /// <summary>
        /// The "response" part of the JSON reply, which contains a list of players.
        /// </summary>
        public PlayerList Response {get; }

        /// <summary>
        /// Creates a new PlayerSummariesResponse with the given PlayerList.  The JSON deserializer calls this for you.
        /// </summary>
        /// <param name="response"></param>
        public PlayerSummariesResponse(PlayerList response)
        {
            Response = response;
        }

        public override string ToString()
        {
            return $"PlayerSummariesResponse: {Response}";
        }
    }
}