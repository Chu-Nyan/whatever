using System;
using System.Collections.Generic;
using UnityEngine;
using Whatever.Entities.Items;
using Whatever.ObjectControl;

namespace Whatever.GameSystems.Persistence
{
    [Serializable]
    public class PersistentContainerSaveData
    {
        [SerializeField]
        public Dictionary<string, int> InventoryCapacity;
        [SerializeField]
        public Dictionary<string, InventorySlotSaveData[][]> CategoryInventories;
        [SerializeField]
        public Dictionary<string, InventorySlotSaveData[]> Inventories;
        [SerializeField]
        public Dictionary<string, int[]> QuickSlotLoadouts;

        public PersistentContainerSaveData()
        {
            InventoryCapacity = new();
            CategoryInventories = new();
            Inventories = new();
            QuickSlotLoadouts = new();
        }

        public void Restore(Dictionary<int, ItemBase> items, PersistentContainer container)
        {
            foreach (var categoryInven in CategoryInventories)
            {
                if (container.CategoryInvenByKey.TryGetValue(categoryInven.Key, out var inven) == false)
                {
                    inven = new(InventoryCapacity[categoryInven.Key]);
                    container.CategoryInvenByKey[categoryInven.Key] = inven;
                }

                for (int i = 0; i < categoryInven.Value.Length; i++)
                {
                    var tapInven = categoryInven.Value[i];
                    foreach (var item in tapInven)
                    {
                        inven[i].Force(items[item.ItemSaveID], item.SlotIndex);
                    }
                }
            }

            foreach (var invenByKey in Inventories)
            {
                if (container.InventoryByKey.TryGetValue(invenByKey.Key, out var inven) == false)
                {
                    inven = new(InventoryCapacity[invenByKey.Key]);
                    container.InventoryByKey[invenByKey.Key] = inven;
                }

                for (int i = 0; i < invenByKey.Value.Length; i++)
                {
                    foreach (var item in invenByKey.Value)
                    {
                        inven.Force(items[item.ItemSaveID], item.SlotIndex);
                    }
                }
            }

            foreach (var item in QuickSlotLoadouts)
            {
                var loadout = new QuickSlotLoadout();
                loadout.CopySlot(item.Value);
                container.QuickSlotByKey[item.Key] = loadout;
            }
        }
    }
}
