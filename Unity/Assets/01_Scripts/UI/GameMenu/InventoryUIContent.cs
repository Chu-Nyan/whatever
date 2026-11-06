using UnityEngine;
using Whatever.Entities.Items;

namespace Whatever.UI
{
    public class InventoryUIContent : MainMenuUIContent
    {
        private static readonly string[] _subMenuNameKeys = new string[] { "Inventory" };

        [SerializeField]
        private CarrierView _carrierView;
        [SerializeField]
        private BagPresetView _bagPresetView;
        [SerializeField]
        private ItemInfoView _itemInfo;

        private CategoryInventory _carrier;
        private QuickSlotInventory[] _characterInven;
        private int _infoIndex = -1;

        public override string TitleKey => "Inventory";
        public override string[] SubMenuNameKeys => _subMenuNameKeys;

        public void Init()
        {
            _carrierView.Init();
            for (int i = 0; i < _carrierView.SlotHovering.Length; i++)
            {
                _carrierView.SlotHovering[i].Entered += (a, b) => RefreshInfoFromIndex(a);
                _carrierView.SlotHovering[i].Exited += (a, b) => RefreshInfoFromIndex(a);
            }

            _characterInven = new QuickSlotInventory[3];
            _carrierView.TapChanged += a => RefreshCarrier((CategoryInventory.Tap)a);

            void RefreshInfoFromIndex(int index)
            {
                _infoIndex = index;
                RefreshInfo();
            }
        }

        public void SetCarrier(CategoryInventory inventory)
        {
            _carrier = inventory;
        }

        public void SetCharacterInventory(int index, string name, QuickSlotInventory inven)
        {
            _characterInven[index] = inven;
            _bagPresetView.Bags[index].Name.text = name;
        }

        public void RefreshCarrier(CategoryInventory.Tap tap)
        {
            if (_carrier == null)
                return;

            _carrierView.RefreshCarrier(_carrier[tap].List);
        }


        public void RefreshQuickSlot()
        {
            for (int i = 0; i < 3; i++)
            {
                if (_characterInven[i] == null)
                {
                    _bagPresetView.Bags[i].gameObject.SetActive(false);
                }
                else
                {
                    _bagPresetView.Bags[i].gameObject.SetActive(true);
                    var inven = _characterInven[i];
                    _bagPresetView.Bags[i].RefreshBag(inven.QuickSlot.List, inven.Inventory.List);
                }
            }
        }

        public void RefreshInfo()
        {
            if (_infoIndex == -1)
            {
                _itemInfo.SetEmpty();
                return;
            }

            var tap = (CategoryInventory.Tap)_carrierView.CurrentTap;
            var item = _carrier[tap][_infoIndex];
            if (item == null)
            {
                _itemInfo.SetEmpty();
            }
            else
            {
                // TODO : 아이템 모델 추가
                _itemInfo.Set(null, item.Def.NameKey, item.Def.ToString(), item.Def.DescKey);
            }
        }

        public void Refresh()
        {
            RefreshCarrier((CategoryInventory.Tap)_carrierView.CurrentTap);
            RefreshQuickSlot();
            RefreshInfo();
        }

        public override void SetActive(bool value)
        {
            gameObject.SetActive(value);
            if (value == true)
            {
                _infoIndex = -1;
            }
        }

        public override void ShowSubMenu(int index)
        {

        }
    }
}
