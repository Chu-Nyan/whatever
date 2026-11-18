using Chunity.Data;
using System.Collections.Generic;
using Whatever.Entities.Characters;

namespace Whatever.GameSystems
{
    public class MapGeneratedData
    {
        public Dictionary<string, Pose2D> MapPoint;
        public Dictionary<int, string> RuntimeKey;
        public Dictionary<int, CharacterSpawnRequest> Characters;
    }
}
