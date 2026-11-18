using UnityEngine;
using UnityEngine.Timeline;

namespace Whatever.GameSystems
{
    [TrackClipType(typeof(InGameClip))]
    [TrackBindingType(typeof(MonoBehaviour))]
    [TrackColor(1f, 1f, 1f)]
    public class InGameTrack : TrackAsset
    {
    }
}
