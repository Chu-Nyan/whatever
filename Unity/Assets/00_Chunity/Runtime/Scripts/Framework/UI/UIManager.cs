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
        private const int _baseOrderStep = 1000;
        private const int _typeOrderStep = 1000;
        private const int _orderStep = 10;

        private readonly Transform[] _root;
        private readonly string _pathFormat;
        private readonly Dictionary<Type, UIController> _uiByID;

        private List<UIController>[] _sortingOrder;

        public UIManager(string pathFormat) : base()
        {
            _uiByID = new();
            _pathFormat = pathFormat;
            _sortingOrder = new List<UIController>[(int)UIType.System + 1];
            for (int i = 0; i < _sortingOrder.Length; i++)
            {
                _sortingOrder[i] = new();
            }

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
                ui = InstantiateUI<T>();
                ui.Hide();
            }

            ui.transform.SetParent(_root[(int)ui.UIType]);
            return (T)ui;
        }

        public T ShowUI<T>() where T : UIController
        {
            var ui = GetUI<T>();
            if (ui.gameObject.activeSelf == true)
                _sortingOrder[(int)ui.UIType].Remove(ui);

            ui.Canvas.sortingOrder = GetSortingOrder(ui.UIType);
            _sortingOrder[(int)ui.UIType].Add(ui);
            ui.Show();
            return ui;
        }

        public T HideUI<T>() where T : UIController
        {
            var ui = GetUI<T>();
            _sortingOrder[(int)ui.UIType].Remove(ui);
            ui.Hide();
            return ui;
        }

        public int GetSortingOrder(UIType type)
        {
            var number = (int)type;
            var typeOrder = _sortingOrder[number].Count <= 0 ? _baseOrderStep + number * _typeOrderStep : _sortingOrder[number][^1].Canvas.sortingOrder + _orderStep;

            return typeOrder;
        }

        private T InstantiateUI<T>() where T : UIController
        {
            Type type = typeof(T);
            var ui = AssetManager.InstantiateAssetSync<T>(string.Format(_pathFormat, type.Name));
            if (ui is IInitializable item)
                item.Init();

            ui.transform.SetParent(_root[(int)ui.UIType]);
            _uiByID[type] = ui;

            return ui;
        }
    }
}
