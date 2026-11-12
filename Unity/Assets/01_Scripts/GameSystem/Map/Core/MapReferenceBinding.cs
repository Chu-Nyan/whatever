using Chunity.Data;
using Chunity.Utility;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using Whatever.Core;
using Whatever.Entities.Characters;
using Whatever.ObjectControl;

namespace Whatever.GameSystems
{
    public class MapReferenceBinding : DataExporter
    {
        [SerializeField]
        private DefaultAsset _generatorFolder;
        [SerializeField]
        private Transform _cutsceneTriggerRoot;
        [SerializeField]
        private Transform _mapPointRoot;

        protected override string DataPath
        {
            get => Path.Combine(AssetDatabase.GetAssetPath(_generatorFolder), string.Format(MapRepository.GeneratedDataPath, SceneManager.GetActiveScene().name));
        }

        private MapGeneratedData GetGeneratorData()
        {
            var sceneObjectID = 0;
            var mapPoint = new Dictionary<string, Pose2D>(_mapPointRoot.childCount);
            var favorites = new Dictionary<int, string>();
            var characters = new Dictionary<int, CharacterSpawnRequest>();

            foreach (var actor in transform.GetComponentsInChildren<Character>())
            {
                if (actor.TryGetComponent<ObjectMarker>(out var marker) == false)
                    throw new System.Exception($"ObjectMarker can't found, name : {actor.name}");

                sceneObjectID++;

                var id = marker.Params.GetValue("ID").IntValue;
                var brainType = marker.Params.GetValue("BrainType").ConvertEnum<BrainType>();
                var spwanData = new CharacterSpawnRequest(id, brainType, actor.transform.position, actor.transform.rotation);
                characters.Add(sceneObjectID, spwanData);
                if (string.IsNullOrEmpty(marker.GameObjectKey) == false)
                    favorites.Add(sceneObjectID, marker.GameObjectKey);
            }

            for (int i = 0; i < _mapPointRoot.childCount; i++)
            {
                var point = _mapPointRoot.GetChild(i);
                if (mapPoint.TryAdd(point.name, point.ToPose2D()) == false)
                    throw new System.ArgumentException($"original : {mapPoint[point.name].Position}, new : {point.name}");
            }

            return new MapGeneratedData
            {
                MapPoint = mapPoint,
                Favorites = favorites,
                Characters = characters
            };
        }

        protected override object GenerateData()
        {
            return GetGeneratorData();
        }
    }
}
