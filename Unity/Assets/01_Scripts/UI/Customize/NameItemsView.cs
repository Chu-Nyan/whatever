using Chunity.Core;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Whatever.UI
{
    public class NameItemsView : MonoBehaviour
    {
        public TMP_Text Name;
        [SerializeField]
        private GridLayoutGroup _grid;
        public List<ImageButtonView> Items;

        public event Action<int> Clicked;

        public void Init(float width, float height)
        {
            _grid.cellSize = new Vector2(width, height);
        }

        public void Setup(int count)
        {
            Clicked = null;
            var addItem = count - Items.Count;
            for (int i = 0; i < addItem; i++)
            {
                InstantiateItem(Items.Count);
            }
            for (int i = 0; i < Items.Count; i++)
            {
                Items[i].gameObject.SetActive(i < count);
            }

            SetSize(count);
        }

        private void SetSize(int itemCount)
        {
            int columnCount = _grid.constraintCount;
            if (columnCount <= 0)
                columnCount = 1;

            int rowCount = Mathf.CeilToInt((float)itemCount / columnCount);
            float paddingHeight = _grid.padding.top + _grid.padding.bottom;
            float cellsHeight = rowCount * _grid.cellSize.y;
            float spacingHeight = Mathf.Max(0, rowCount - 1) * _grid.spacing.y;
            float totalHeight = paddingHeight + cellsHeight + spacingHeight;

            var rect = (RectTransform)transform;
            rect.sizeDelta = new(rect.sizeDelta.x, totalHeight + Mathf.Abs(((RectTransform)_grid.transform).offsetMax.y));
        }

        private void OnClicked(int index)
        {
            Clicked?.Invoke(index);
        }

        private void InstantiateItem(int id)
        {
            var item = AssetManager.InstantiateAssetSync<ImageButtonView>("ImageButton", $"ItemSlot {id}", _grid.transform);
            item.Button.onClick.AddListener(() => OnClicked(id));
            Items.Add(item);
        }
    }
}
