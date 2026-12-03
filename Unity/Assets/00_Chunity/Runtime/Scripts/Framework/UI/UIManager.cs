using Chunity.Core;
using Chunity.Utility;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Chunity.Framework
{
    public class UIManager : Singleton<UIManager>
    {
        public const string UIRootObjectPath = "UIRoot";
        private readonly Transform[] _root;
        private readonly string _pathFormat;
        private readonly Dictionary<Type, UIController> _uiByID;

        public UIManager(string pathFormat) : base()
        {
            _uiByID = new();
            _pathFormat = pathFormat;
            var root = AssetManager.InstantiateAssetSync<Transform>(UIRootObjectPath, "[UI]");

            _root = new Transform[root.childCount];
            for (int i = 0; i < _root.Length; i++)
            {
                _root[i] = root.GetChild(i);
            }
        }

        public T GetUI<T>() where T : UIController
        {
            Type type = typeof(T);
            if (_uiByID.TryGetValue(type, out var ui) == false)
            {
                ui = AssetManager.InstantiateAssetSync<T>(string.Format(_pathFormat, type.Name));
                if (ui is IInitializable item)
                    item.Init();

            ui.transform.SetParent(_root[(int)ui.UIType]);

                _uiByID[type] = ui;
                ui.Hide();
            }

            return (T)ui;
        }
    }
}
