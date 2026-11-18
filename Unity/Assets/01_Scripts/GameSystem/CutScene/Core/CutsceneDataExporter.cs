using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using Whatever.Core;

namespace Whatever.GameSystems
{
    public class CutsceneDataExporter : DataExporter
    {
        [SerializeField]
        private DefaultAsset _exportPath;
        [SerializeField]
        private Transform _importRoot;

        private int _idCount;
        private Dictionary<GameObject, int> _idBySceneObject;

        protected override string DataPath
        {
            get => Path.Combine(AssetDatabase.GetAssetPath(_exportPath), string.Format(MapRepository.GeneratedDataPath, SceneManager.GetActiveScene().name));
        }

        protected override object GenerateData()
        {
            List<CutsceneDataDto> cutSceneDatas = new();
            CutscenePreset[] directors = _importRoot.GetComponentsInChildren<CutscenePreset>();
            foreach (var director in directors)
            {
                director.RefreshBindings();
                cutSceneDatas.Add(director.ToDTO());
            }
            return cutSceneDatas.ToArray();
        }

        public int GetOrRegisterID(GameObject obj)
        {
            if (_idBySceneObject.TryGetValue(obj, out int id) == false)
            {
                id = ++_idCount;
                _idBySceneObject[obj] = id;
            }

            return id;
        }
    }
}
