using System;
using UnityEngine;
using Whatever.Entities.Items;

namespace Whatever.UI
{
    public class InventoryView : MonoBehaviour
    {
        [SerializeField]
        private ImageButtonView[] _slots;
        [HideInInspector]
        public UIHovering[] UIHoverings;

        public event Action<int> SlotClicked;

        public void Init()
        {
            for (int i = 0; i < _slots.Length; i++)
            {
                var index = i;
                _slots[i].Button.onClick.AddListener(() => SlotClicked.Invoke(index));
            }
        }

        private void OnValidate()
        {
            UIHoverings = new UIHovering[_slots.Length];
            for (int i = 0; i < _slots.Length; i++)
            {
                UIHoverings[i] = _slots[i].GetComponent<UIHovering>();
            }
        }

        public void Refresh(ItemBase[] inven)
        {
            for (int i = 0; i < inven.Length; i++)
            {
                if (inven[i] == null)
                    _slots[i].Image.sprite = null;
                else
                    _slots[i].Image.sprite = inven[i].Def.Icon;
            }
        }
    }
}
