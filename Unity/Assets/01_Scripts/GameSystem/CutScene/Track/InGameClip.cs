using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Whatever.GameSystems
{
    [System.Serializable]
    public abstract class InGameClip : PlayableAsset, ITimelineClipAsset
    {
        public ClipCaps clipCaps => ClipCaps.None;
    }
}
