using System;
using Whatever.Entities.Items;

namespace Whatever.GameSystems.Persistence
{
    [Serializable]
    public struct ItemSaveData
    {
        public int SaveID;
        public int ItemID;
        public int Amount;

        public ItemSaveData(int saveID, ItemBase item)
        {
            SaveID = saveID;
            ItemID = item.Def.ID;
            Amount = item.Inst.Amount;
        }
    }
}
