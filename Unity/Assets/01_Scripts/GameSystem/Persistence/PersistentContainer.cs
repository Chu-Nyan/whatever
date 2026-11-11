using System;
using System.Collections.Generic;
using Whatever.Entities.Items;
using Whatever.ObjectControl;

namespace Whatever.GameSystems.Persistence
{
    [Serializable]
    public class PersistentContainer
    {
        public readonly Dictionary<string, CategoryInventory> CategoryInvenByKey;
        public readonly Dictionary<string, Inventory> InventoryByKey;
        public readonly Dictionary<string, QuickSlotLoadout> QuickSlotByKey;

        public PersistentContainer()
        {
            CategoryInvenByKey = new();
            InventoryByKey = new();
            QuickSlotByKey = new();
        }
    }
}
