using Chunity.Data;
using System;
using System.Collections.Generic;
using Whatever.Entities.Items;
using Whatever.Facade;

namespace Whatever.GameSystems.Persistence
{
    [Serializable]
    public class GameSaveData
    {
        public string MapName;
        public Pose2D Player;

        public ItemSaveData[] Items;
        public PersistentContainerSaveData Persistent;

        public void Save(string mapName, Pose2D player, PersistentContainer persistent)
        {
            MapName = mapName;
            Player = player;
            Persistent = new();
            var inventoryCapacity = new Dictionary<string, int>();
            var saveID = 0;
            var itemList = new List<ItemSaveData>();
            var slotDatas = new List<InventorySlotSaveData>();

            foreach (var invenByKey in persistent.CategoryInvenByKey)
            {
                var inventoryData = new InventorySlotSaveData[4][];
                for (int i = 0; i < CategoryInventory.CategoryCapacity; i++)
                {
                    var items = invenByKey.Value[i].IndexByItem;
                    slotDatas.Clear();
                    foreach (var itemByIndex in items)
                    {
                        saveID++;
                        itemList.Add(new(saveID, itemByIndex.Key));
                        slotDatas.Add(new(itemByIndex.Value, saveID));
                    }

                    inventoryData[i] = slotDatas.ToArray();
                }

                Persistent.CategoryInventories[invenByKey.Key] = inventoryData;
                Persistent.InventoryCapacity[invenByKey.Key] = PlayerParty.StorageCapacity;
            }

            foreach (var invenByKey in persistent.InventoryByKey)
            {
                slotDatas.Clear();

                foreach (var itemByIndex in invenByKey.Value.IndexByItem)
                {
                    saveID++;
                    itemList.Add(new(saveID, itemByIndex.Key));
                    slotDatas.Add(new(itemByIndex.Value, saveID));
                }

                Persistent.Inventories[invenByKey.Key] = slotDatas.ToArray();
                Persistent.InventoryCapacity[invenByKey.Key] = invenByKey.Value.Capacity;
            }

            Items = itemList.ToArray();

            foreach (var item in persistent.QuickSlotByKey)
            {
                Persistent.QuickSlotLoadouts.Add(item.Key, item.Value.IdByType);
            }
        }
    }
}
