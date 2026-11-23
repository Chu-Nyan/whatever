using Chunity.Core;
using Chunity.Framework;
using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using Whatever.UI;

namespace Whatever.GameSystems
{
    public class CutscenePlayer : MonoBehaviour
    {
        [SerializeField]
        private PlayableDirector _mainDirector;
        [SerializeField]
        private MarkerReceiver _markerReceiver;
        [SerializeField]
        private CinemachineBrain _cameraBrain;
        private SpeechBubbleUI _bubbleUI;

        // Cutscene in progress
        private CutscenePlaybackData _playData;
        private bool _isPlaying;

        public event Action<CutscenePlaybackData> CutsceneStopped;

        public bool IsPlaying
        {
            get => _isPlaying;
        }

        private void Awake()
        {
            if (_cameraBrain == null && Camera.main.TryGetComponent<CinemachineBrain>(out var brain) == true)
                _cameraBrain = brain;

            _mainDirector.stopped += OnTimelineStopped;
            _markerReceiver.Init(ShowDialog);
        }

        public void Init(CinemachineBrain brain, SpeechBubbleUI bubbleUI)
        {
            _cameraBrain = brain;
            _bubbleUI = bubbleUI;
        }

        public void Play(CutscenePlaybackData playData)
        {
            var playableAsset = AssetManager.LoadAssetSync<PlayableAsset>(playData.CutsceneData.Name);

            _playData = playData;
            _mainDirector.playableAsset = playableAsset;
            CacheCutscene(playData, playableAsset);
            BindingTrack(playData);

            _mainDirector.time = 0;
            _mainDirector.Evaluate();
            _mainDirector.Play();
            _isPlaying = true;
        }

        private void CacheCutscene(CutscenePlaybackData playData, PlayableAsset playable)
        {
            foreach (var output in playable.outputs)
            {
                var track = output.sourceObject as TrackAsset;
                if (track == null)
                    continue;

                if (playData.TrackByName.TryAdd(track.name, track) == false)
                    Debug.LogError($"Cutscene : {playable.name} track : {track.name}, Duplicate name detected");
            }
        }

        private void BindingTrack(CutscenePlaybackData playData)
        {
            foreach (var item in playData.TrackByName)
            {
                var track = item.Value;

                if (track is MarkerTrack)
                {
                    _mainDirector.SetGenericBinding(track, this);
                }
                else if (track is CinemachineTrack)
                {
                    _mainDirector.SetGenericBinding(track, _cameraBrain);

                    foreach (var clip in track.GetClips())
                    {
                        var id = playData.CutsceneData.BindingIDByTrack[clip.displayName];

                        var shot = clip.asset as CinemachineShot;
                        IVCam vcam = (IVCam)playData.ObjectByActorID[id];
                        _mainDirector.SetReferenceValue(shot.VirtualCamera.exposedName, vcam.CinemachineCamera);

                    }
                }
                else if (track is AnimationTrack)
                {
                    var id = playData.CutsceneData.BindingIDByTrack[track.name];
                    _mainDirector.SetGenericBinding(track, (playData.ObjectByActorID[id].transform.GetComponent<Animator>()));
                }
                else if (track is ActivationTrack)
                {
                    var id = playData.CutsceneData.BindingIDByTrack[track.name];
                    _mainDirector.SetGenericBinding(track, playData.ObjectByActorID[id].transform.gameObject);
                }
                else if (track is InGameTrack)
                {
                    var id = playData.CutsceneData.BindingIDByTrack[track.name];
                    _mainDirector.SetGenericBinding(track, (MonoBehaviour)playData.ObjectByActorID[id]);
                }
            }
        }

        private void ShowDialog(EventMarker marker)
        {
            var id = _playData.CutsceneData.BindingIDByTrack[marker.Target];
            Transform anchor;
            if (_playData.ObjectByActorID[id] is ISpeakable able)
                anchor = able.BubbleAnchor;
            else
                anchor = _playData.ObjectByActorID[id].transform;

            UIManager.Instance.GetUI<SpeechBubbleUI>().ShowDialogue(anchor, new(0, marker.Action, marker.Time), true);
        }

        private void OnTimelineStopped(PlayableDirector director)
        {
            _isPlaying = false;
            CutsceneStopped?.Invoke(_playData);
        }
    }
}
