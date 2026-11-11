using System.Collections.Generic;

namespace Whatever.Entities.Items
{
    public class CategoryInventory
    {
        public enum Tap { Bag, Remnant, Material, Misc }

        public const int CategoryCapacity = 4;
        private static readonly Dictionary<ItemCategory, Tap> _tapToCategory = new()
        {
            { ItemCategory.Equipment, Tap.Bag },
            { ItemCategory.Consumable, Tap.Bag },
            { ItemCategory.Material, Tap.Material },
            { ItemCategory.Misc, Tap.Misc },
        };

        private readonly Inventory[] _inventories;

        public Inventory this[Tap category] => _inventories[(int)category];
        public Inventory this[int category] => _inventories[category];

        public CategoryInventory(int capacity)
        {
            _inventories = new Inventory[CategoryCapacity];
            for (int i = 0; i < _inventories.Length; i++)
            {
                _inventories[i] = new(capacity);
            }
        }

        public bool TryAdd(ItemBase item)
        {
            var tap = _tapToCategory[item.Def.Category];
            return _inventories[(int)tap].TryAdd(item);
        }

        public void Force(ItemBase item, int index)
        {
            var tap = _tapToCategory[item.Def.Category];
            _inventories[(int)tap].Force(item, index);
        }

        public void Remove(ItemBase item)
        {
            var tap = _tapToCategory[item.Def.Category];
            _inventories[(int)tap].Remove(item);
        }
    }
}
