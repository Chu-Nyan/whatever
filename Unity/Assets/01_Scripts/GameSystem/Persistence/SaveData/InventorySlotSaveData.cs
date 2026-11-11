using System;

namespace Whatever.GameSystems.Persistence
{
    [Serializable]
    public struct InventorySlotSaveData
    {
        public int SlotIndex;
        public int ItemSaveID;

        public InventorySlotSaveData(int index, int itemSaveID)
        {
            SlotIndex = index;
            ItemSaveID = itemSaveID;
        }
    }
}
