using UnityEngine;
using UnityEngine.Playables;
using Whatever.Entities.Characters;

namespace Whatever.GameSystems
{
    public class AnimationClipBehaviour : PlayableBehaviour
    {
        public AnimationClip Clip;

        private bool _started;

        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
            if (_started)
                return;

            if (playerData is Character receiver)
            {
                _started = true;
                //receiver.PlayEmote(Clip);
            }
        }

        public override void OnGraphStop(Playable playable)
        {
            _started = false;
        }
    }
}
