using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Whatever.UI
{
    public class CarrierView : MonoBehaviour
    {
        [SerializeField]
        private Button[] _categoryTaps;
        [SerializeField]
        private Button _setting;
        [SerializeField]
        private TMP_Text _silver;
        public InventoryView Inventory;

        public int CurrentTap;

        public event Action<int> TapChanged;

        public void Init()
        {
            for (int i = 0; i < _categoryTaps.Length; i++)
            {
                var index = i;
                _categoryTaps[i].onClick.AddListener(() => OnTapChanged(index));
            }
            _setting.onClick.AddListener(() => ShowSetting());
        }

        private void ShowSetting()
        {
            Debug.Log("Carrier setting clicked.");
        }

        private void OnTapChanged(int index)
        {
            CurrentTap = index;
            TapChanged?.Invoke(index);
        }
    }
}
