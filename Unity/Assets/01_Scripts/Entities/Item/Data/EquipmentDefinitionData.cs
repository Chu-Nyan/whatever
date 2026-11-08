using System.Collections.Generic;
using Whatever.GameSystems.Entity;

namespace Whatever.Entities.Items
{
    public class EquipmentDefinitionData
    {
        public int ID;
        public EquipmentSlot Slot;
        public StatModifier[] DefaultStats;
        public StatModifier[] StatModifiers;
        public int SocketCount;

        public KeyValuePair<MaterialType, int>[] CraftingMaterials;
    }
}
