using System.Collections.Generic;
using UnityEngine;
using Whatever.Entities.Items;
using Whatever.ObjectControl;

namespace Whatever.GameSystems
{
    public class PersistentDataContainer
    {
        private readonly Dictionary<string, CategoryInventory> _categoryInvenByKey;
        private readonly Dictionary<string, Inventory> _quickSlotInvenByKey;
        private readonly Dictionary<string, QuickSlotLoadout> _quickSlotByKey;

        public PersistentDataContainer()
        {
            _categoryInvenByKey = new();
            _quickSlotInvenByKey = new();
            _quickSlotByKey = new();
        }

        public void SaveCategoryInventory(string key, CategoryInventory inven)
        {
            _categoryInvenByKey[key] = inven;
        }

        public void SaveQuickSlotInventory(string key, Inventory quickSlot)
        {
            _quickSlotInvenByKey[key] = quickSlot;
        }

        public void SaveQuickSlotLoadout(string key, QuickSlotLoadout loadout)
        {
            _quickSlotByKey[key] = loadout;
        }

        public bool TryGetQuickSlot(string key, out Inventory quickSlot)
        {
            if (_quickSlotInvenByKey.TryGetValue(key, out quickSlot) == false)
            {
                Debug.Log($"Key is null.\nKey : {key}");
                return false;
            }

            return true;
        }

        public QuickSlotLoadout GetQuickSlot(string key)
        {
            return _quickSlotByKey[key];
        }
    }
}
