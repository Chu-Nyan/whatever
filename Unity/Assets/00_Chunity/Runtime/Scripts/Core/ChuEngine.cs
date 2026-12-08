using Chunity.Data;
using Chunity.DataPipeline;
using Chunity.Framework;
using Chunity.GameSystem.Physics;
using Chunity.Utility;
using System.Collections.Generic;
using UnityEngine;

namespace Chunity.Core
{
    public class ChuEngine : Singleton<ChuEngine>
    {
        private readonly GameObject _root;
        private readonly TextTable<string> _textResource;
        private readonly NyanCollisonSystem _collisionSys;

        public TextTable<string> TextResource
        {
            get => _textResource;
        }

        public ChuEngine(EngineSetting setting, Transform parent) : base()
        {
            if (parent == null)
                _root = new GameObject("ChuEngine");
            else
                _root = parent.gameObject;

            new UIManager(setting.UIFilePathFormat);

            _textResource = new();
            if (ExternalFile.TryLoadJson<Dictionary<string, string>>(ExternalFile.LanguagesFolder, setting.Language, out var lang) == false)
                lang = new Dictionary<string, string>();

            _textResource.LoadTexts(lang);

            new InputSystem();
            InputSystem.Instance.SetActive(true);

            new CameraFactory();

            if (setting.UseCollision == true)
                _collisionSys = RunCollisionSystem(setting.CollisionBound, setting.Capacity);
        }


        public static void Run(EngineSetting setting, Transform parent = null)
        {
            new ChuEngine(setting, parent);
        }

        private NyanCollisonSystem RunCollisionSystem(RectBound bound, int capacity)
        {
            var collisionSys = _root.AddComponent<NyanCollisonSystem>();
            collisionSys.InitArray(capacity);
            collisionSys.InitBound(bound);

            var nyanColliderGenerator = new NyanColliderFactory();
            nyanColliderGenerator.Init(collisionSys);
            return collisionSys;
        }
    }
}
