using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SteamProfileExplorer.Cli
{
    /// <summary>
    /// A data strucutre of what data the player persona holds
    /// </summary>
    public class PlayerSummary
    {
        public string SteamId {get; }
        public string PersonaName {get; }
        public string ProfileUrl {get; }
        public string AvatarFull {get; }
    

        /// <summary>
        /// Creates a player constructor summury, The JASON reader calls this for you.
        /// </summary>
        /// <param name="steamId"></param>
        /// <param name="personaName"></param>
        /// <param name="profileUrl"></param>
        /// <param name="avatarFull"></param>
        public PlayerSummary(string steamId, string personaName, string profileUrl, string avatarFull)
        {
           SteamId = steamId;
           PersonaName = personaName;
           ProfileUrl = profileUrl;
           AvatarFull = avatarFull;
        }

        /// <summary>
        /// Return the player as a readable line
        /// </summary>
        /// <returns>Returns the player's name and SteamID in string format</returns>
        public override string ToString()
        {
            return $"{PersonaName} ({SteamId})";
        }
    }
}