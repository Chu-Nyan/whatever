using Chunity.Framework;
using System;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using Whatever.Entities.Characters;

namespace Whatever.GameSystems
{
    [RequireComponent(typeof(PlayableDirector))]
    public class CutscenePreset : MonoBehaviour
    {
        public PlayableDirector PlayableDirector;
        public string TriggerKey;
        public bool LockPlayer;

        public List<MapAuthoring> Bindings;
        [SerializeField]
        public Dictionary<string, MapAuthoring> TrackBindings;

        [ContextMenu("Refresh")]
        public void RefreshBindings()
        {
            Bindings = new();

            foreach (var track in ((TimelineAsset)PlayableDirector.playableAsset).GetOutputTracks())
            {
                if (track is MarkerTrack)
                    continue;

                if (track is CinemachineTrack camTrack)
                    ExtractCameraTrackData(camTrack);
                else
                {
                    var bindingTrack = PlayableDirector.GetGenericBinding(track);
                    if (bindingTrack == null)
                        continue;

                    AddMapObject(track.name, (GameObject)bindingTrack);
                }
            }
        }

        private void ExtractCameraTrackData(CinemachineTrack track)
        {
            foreach (var clip in track.GetClips())
            {
                if (clip.asset is not CinemachineShot shot)
                    continue;

                var virtualCamera = shot.VirtualCamera.Resolve(PlayableDirector);
                if (virtualCamera == null)
                    throw new System.Exception($"Camera binding null, Cutscene : {PlayableDirector.name}, clip : {clip.displayName}");

                AddMapObject(track.name, virtualCamera.gameObject);
            }
        }

        private void AddMapObject(string trackName, GameObject obj)
        {
            var authoring = obj.GetComponent<MapAuthoring>();
            TrackBindings[trackName] = authoring;

            if (Bindings.Contains(authoring) == false)
            {
                Bindings.Add(authoring);
            }
        }

        public CutsceneDataDto ToDTO()
        {
            var dto = new CutsceneDataDto()
            {
                Name = name,
                TriggerKey = TriggerKey,
                LockPlayer = LockPlayer,
                BindingIDByTrack = new(),
                TrackingByVCam = new(),
                FollowData = new(),
                StaticData = new(),
                LookAtByVCam = new(),
                CharacterData = new(),
                FavoritesById = new()
            };

            foreach (var item in TrackBindings)
            {
                dto.BindingIDByTrack[item.Key] = Bindings.IndexOf(item.Value);
            }

            for (int i = 0; i < Bindings.Count; i++)
            {
                if (Bindings[i].UseType == UseType.Persistent)
                {
                    if (String.IsNullOrEmpty(Bindings[i].RuntimeKey) == true)
                        throw new Exception($"RuntimeKey is missing for Persistent binding. Name: {Bindings[i].gameObject.name}");

                    dto.FavoritesById[i] = Bindings[i].RuntimeKey;
                }
                else if (Bindings[i] is CharacterAuthoring character)
                {
                    dto.CharacterData[i] = (CharacterSpawnRequest)character.GetSetupData();
                }
                else if (Bindings[i] is VCamAuthoring vcam)
                {
                    AddVcam(i, vcam, dto);
                }
            }

            return dto;
        }

        private void AddVcam(int id, VCamAuthoring authoring, CutsceneDataDto dto)
        {
            var vcam = authoring.VCam;

            if (vcam is VCamFollow follow)
            {
                dto.FollowData[id] = VCamFollowData.GetData(follow);

                var target = follow.CinemachineCamera.Target;

                if (target.TrackingTarget != null &&
                    target.TrackingTarget.TryGetComponent<MapAuthoring>(out var tracking))
                    dto.TrackingByVCam[id] = Bindings.IndexOf(tracking);

                if (target.LookAtTarget != null &&
                    target.LookAtTarget.TryGetComponent<MapAuthoring>(out var lookAt))
                    dto.LookAtByVCam[id] = Bindings.IndexOf(lookAt);
            }
            else if (vcam is VCamStatic staticCam)
            {
                dto.StaticData[id] = VCamStaticData.GetData(staticCam);
            }
        }
    }
}
