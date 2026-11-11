using System.Collections.Generic;
using Whatever.Entities.Characters;

namespace Whatever.Entities.Items
{
    public class Inventory
    {
        public static readonly Inventory Empty = new(0);

        private readonly ItemBase[] _list;
        private readonly Dictionary<ItemBase, int> _indexByItem;
        private int _count;

        public ItemBase[] List => _list;
        public Dictionary<ItemBase, int> IndexByItem => _indexByItem;
        public int Count => _count;
        public bool CanAdd => _count < _list.Length;
        public bool CanAddSlot(int index) => _list[index] == null;

        public int Capacity => _list.Length;

        public ItemBase this[int slotIndex] => _list[slotIndex];

        public Inventory(int capacity)
        {
            _list = new ItemBase[capacity];
            _indexByItem = new(capacity);
        }

        public int GetIndex(ItemBase item)
        {
            return _indexByItem[item];
        }

        public bool TryAdd(ItemBase item)
        {
            if (CanAdd == false)
                return false;

            for (int i = 0; i < _list.Length; i++)
            {
                if (CanAddSlot(i) == true)
                {
                    Force(item, i);
                    break;
                }
            }

            return true;
        }

        public void Force(ItemBase item, int slotIndex)
        {
            _list[slotIndex] = item;
            _indexByItem[item] = slotIndex;
            _count++;
        }

        public bool TryUse(int slotIndex, Character user)
        {
            if (_list[slotIndex] == null)
                return false;

            return _list[slotIndex].TryUse(new(user, this, slotIndex));
        }

        public bool TryGetItem(int itemID, out ItemBase item)
        {
            for (int i = _list.Length - 1; i >= 0; i--)
            {
                if (_list[i] == null)
                    continue;
                if (_list[i].Def.ID != itemID)
                    continue;

                item = _list[i];
                return true;
            }

            item = null;
            return false;
        }

        public void Refresh(ItemBase item)
        {
            if (item.CanRemove() == false)
                return;

            Remove(item);
        }

        public void Remove(ItemBase item)
        {
            if (item == null)
                return;
            if (_indexByItem.ContainsKey(item) == false)
                return;

            int index = _indexByItem[item];
            _list[index] = null;
            _indexByItem.Remove(item);
            _count--;
        }
    }
}
