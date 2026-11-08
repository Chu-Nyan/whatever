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
        private PartyInventoryView _partyInvenView;
        [SerializeField]
        private ItemInfoView _itemInfo;

        private CategoryInventory _carrier;
        private Inventory _partyInven;
        private Inventory[] _memberInvens;
        private int _infoInvenIndex = -1; // 0 : carrier, 1 : party, 2~4 : members
        private int _infoIndex = -1;

        public override string TitleKey => "Inventory";
        public override string[] SubMenuNameKeys => _subMenuNameKeys;

        public void Init()
        {
            _carrierView.Init();
            _carrierView.Inventory.RegisterHoverEnteredEvent((a, b) => RefreshInfoFromIndex(0, a));
            _partyInvenView.PartyInven.RegisterHoverEnteredEvent((a, b) => RefreshInfoFromIndex(1, a));
            for (int i = 0; i < _partyInvenView.MemberInvens.Length; i++)
            {
                int index = i;
                _partyInvenView.MemberInvens[i].RegisterHoverEnteredEvent((a, b) => RefreshInfoFromIndex(2 + index, a));
            }

            _memberInvens = new Inventory[3];
            _carrierView.TapChanged += a => RefreshCarrier((CategoryInventory.Tap)a);

            void RefreshInfoFromIndex(int invenIndex, int itemIndex)
            {
                _infoInvenIndex = invenIndex;
                _infoIndex = itemIndex;
                RefreshInfo();
            }
        }

        public void SetCarrier(CategoryInventory inventory)
        {
            _carrier = inventory;
        }

        public void SetPartyInventory(Inventory inventory)
        {
            _partyInven = inventory;
        }

        public void SetCharacterInventory(int index, string name, Inventory inven)
        {
            _memberInvens[index] = inven;
            _partyInvenView.MemberNames[index].text = name;
        }

        public void RefreshCarrier(CategoryInventory.Tap tap)
        {
            if (_carrier == null)
                return;

            _carrierView.Inventory.Refresh(_carrier[tap].List);
        }


        public void RefreshQuickSlot()
        {
            for (int i = 0; i < 3; i++)
            {
                if (_memberInvens[i] == null)
                {
                    _partyInvenView.SetActiveMemberInven(false, i);
                }
                else
                {
                    _partyInvenView.SetActiveMemberInven(true, i);
                    var inven = _memberInvens[i];
                    _partyInvenView.MemberInvens[i].Refresh(inven.List);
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

            var item = GetItem(_infoInvenIndex, _infoIndex);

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

        private ItemBase GetItem(int invenIndex, int itemIndex)
        {
            Inventory inven;
            if (invenIndex == 0)
            {
                inven = _carrier[(CategoryInventory.Tap)_carrierView.CurrentTap];
            }
            else if (invenIndex == 1)
            {
                inven = _partyInven;
            }
            else
            {
                inven = _memberInvens[invenIndex - 2];
            }

            if (inven == null)
            {
                return null;
            }
            else
            {
                return inven[itemIndex];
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
