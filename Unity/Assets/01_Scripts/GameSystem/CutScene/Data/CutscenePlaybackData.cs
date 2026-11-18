using System.Collections.Generic;
using UnityEngine.Timeline;

namespace Whatever.GameSystems
{
    public class CutscenePlaybackData
    {
        public CutsceneData CutsceneData;
        public Dictionary<string, TrackAsset> TrackByName;
        public Dictionary<int, IEntity> ObjectByActorID;
    }
}
