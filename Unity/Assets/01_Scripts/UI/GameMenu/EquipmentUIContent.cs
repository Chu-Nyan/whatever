using Chunity.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using Whatever.Entities.Characters;
using Whatever.Entities.Items;
using Whatever.GameSystems.EntityComponent;

namespace Whatever.UI
{
    public class EquipmentUIContent : MainMenuUIContent
    {
        public enum SubMenu { Default, Detailed }

        private static readonly string[] _subMenuNameKey = new string[] { "Simple", "Detailed" };

        // View
        [SerializeField]
        private GameObject _detailed;
        private Action[] _showSubMenuActions;
        private SubMenu _currentMenu;

        [SerializeField]
        private ImageButtonView[] _equipmentSlots;
        private int _lastSlot = -1;

        [SerializeField]
        private InfiniteHorizontalScroll _itemView;
        private ImageButtonView[] _slots;

        // Model
        private List<Equipment> _scrollBarItem;

        private Character _target;
        private CategoryInventory _inven;

        public override string TitleKey => "Equipment";
        public override string[] SubMenuNameKeys => _subMenuNameKey;

        public void Init()
        {
            _scrollBarItem = new(32);
            _itemView.Init();
            _showSubMenuActions = new Action[2];
            _showSubMenuActions[0] = ShowSimple;
            _showSubMenuActions[1] = ShowDetailed;
            for (int i = 0; i < _equipmentSlots.Length; i++)
            {
                int index = i;
                _equipmentSlots[i].Button.onClick.AddListener(() => ClickEquipmentSlot(index));
            }

            _slots = new ImageButtonView[_itemView.Slots.Length];
            for (int i = 0; i < _slots.Length; i++)
            {
                int index = i;
                _slots[i] = _itemView.Slots[i].GetComponent<ImageButtonView>();
                _slots[i].Button.onClick.AddListener(() => ClickItemViewSlot(index));
            }
            _itemView.SlotBound += ChangeItemList;
        }

        public void SetTarget(Character target)
        {
            _target = target;
        }

        public void SetInven(CategoryInventory inven)
        {
            _inven = inven;
        }

        public override void ShowSubMenu(int menu)
        {
            SubMenu type = (SubMenu)menu;
            if (_currentMenu != type)
            {
                _currentMenu = type;
                _showSubMenuActions[menu].Invoke();
            }
        }

        public void RefreshEquipmetSlot()
        {
            for (int i = 0; i < EquipmentSystem.SlotCount; i++)
            {
                var equipment = _target.EquipmentSys.GetEquipment(i);
                if (equipment == null)
                {
                    continue;
                }
                _equipmentSlots[i].Image.sprite = equipment.Def.Icon;
            }
        }

        private void RefreshItemScrollBar(int equipmentSlot)
        {
            var targetSlot = (EquipmentSlot)equipmentSlot;
            var inven = _inven[CategoryInventory.Tap.Bag];
            _scrollBarItem.Clear();

            for (int i = 0; i < inven.List.Length; i++)
            {
                if (inven[i] == null)
                    continue;
                if (inven[i] is not Equipment item)
                    continue;
                if (item.EquipmentDef.Slot != targetSlot)
                    continue;

                _scrollBarItem.Add(item);
            }
            _itemView.Refresh(_scrollBarItem.Count);
        }

        private void ClickEquipmentSlot(int index)
        {
            bool isNewIndex = _lastSlot != index;
            if (isNewIndex == false)
                _lastSlot = -1;
            else
            {
                _lastSlot = index;
                RefreshItemScrollBar(_lastSlot);
            }
            _itemView.gameObject.SetActive(isNewIndex);
        }

        private void ClickItemViewSlot(int slotIndex)
        {
            var itemIndex = _itemView.GetItemIndex(slotIndex);
            var item = _scrollBarItem[itemIndex];
            var inven = _inven[CategoryInventory.Tap.Bag];
            var invenSlotIndex = inven.GetIndex(item);
            var request = new UseRequest(_target, inven, invenSlotIndex);

            if (_scrollBarItem[itemIndex].TryUse(request) == true)
            {
                RefreshItemScrollBar(_lastSlot);
                RefreshEquipmetSlot();
            }
            else
            {
                // 장비 실패 
            }
        }

        private void ChangeItemList(int slotIndex, int itemIndex)
        {
            _slots[slotIndex].Image.sprite = _scrollBarItem[itemIndex].Def.Icon;
        }

        public override void SetActive(bool value)
        {
            gameObject.SetActive(value);
            if (value == false)
            {
                _itemView.gameObject.SetActive(false);
            }
        }

        private void ShowSimple()
        {
            _detailed.SetActive(false);
        }

        private void ShowDetailed()
        {
            _detailed.SetActive(true);
        }
    }
}
