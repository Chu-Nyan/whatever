using Chunity.Framework;
using System.Collections.Generic;
using Whatever.Entities.Characters;

namespace Whatever.GameSystems
{
    public class CutsceneData
    {
        public string Name;
        public bool LockPlayer;

        public Dictionary<string, int> BindingIDByTrack;
        public Dictionary<int, UseType> UseTypeByID;
        public Dictionary<int, string> FavoritesByID;
        public Dictionary<int, VCamStaticData> StaticData;
        public Dictionary<int, VCamFollowData> FollowData;
        public Dictionary<int, CharacterSpawnRequest> CharacterData;
        public int[] PersistentObjects;
    }
}
