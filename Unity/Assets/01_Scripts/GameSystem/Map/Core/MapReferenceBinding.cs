using Chunity.Data;
using Chunity.Utility;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using Whatever.Core;
using Whatever.Entities.Characters;

namespace Whatever.GameSystems
{
    public class MapReferenceBinding : DataExporter
    {
        [SerializeField]
        private DefaultAsset _generatorFolder;
        [SerializeField]
        private Transform _collisionTrigger;
        [SerializeField]
        private Transform _characters;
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

            foreach (var actor in _characters.GetComponentsInChildren<CharacterAuthoring>())
            {
                sceneObjectID++;
                var id = actor.CharacterID;
                var brainType = actor.BrainType;
                var spwanData = new CharacterSpawnRequest(id, brainType, actor.transform.position, actor.transform.rotation);
                characters.Add(sceneObjectID, spwanData);
                if (string.IsNullOrEmpty(actor.RuntimeKey) == false)
                    favorites.Add(sceneObjectID, actor.RuntimeKey);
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
                RuntimeKey = favorites,
                Characters = characters
            };
        }

        protected override object GenerateData()
        {
            return GetGeneratorData();
        }
    }
}
