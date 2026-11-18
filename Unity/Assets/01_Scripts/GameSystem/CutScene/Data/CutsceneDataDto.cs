using Chunity.Framework;
using System.Collections.Generic;
using Whatever.Entities.Characters;

namespace Whatever.GameSystems
{
    public class CutsceneDataDto
    {
        public string Name;
        public string TriggerKey;
        public bool LockPlayer;

        public Dictionary<string, int> BindingIDByTrack;
        public Dictionary<int, UseType> UseTypeById;
        public Dictionary<int, string> FavoritesById;
        public int[] PersistentObjects;

        public Dictionary<int, VCamStaticData> StaticData;
        public Dictionary<int, VCamFollowData> FollowData;
        public Dictionary<int, int> TrackingByVCam;
        public Dictionary<int, int> LookAtByVCam;
        public Dictionary<int, CharacterSpawnRequest> CharacterData;

        public CutsceneData ToData()
        {
            var data = new CutsceneData
            {
                Name = Name,
                LockPlayer = LockPlayer,

                BindingIDByTrack = BindingIDByTrack,
                UseTypeByID = UseTypeById,
                FavoritesByID = FavoritesById,
                StaticData = StaticData,
                FollowData = FollowData,
                CharacterData = CharacterData,
                PersistentObjects = PersistentObjects
            };

            return data;
        }
    }
}
