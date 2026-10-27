using System.Collections.Generic;
using Whatever.GameSystems.Stat;

namespace Whatever.Entities.Items
{
    public class MaterialDefinitionData
    {
        public int ID;
        public MaterialType MaterialType;
        public int Cost;

        public Dictionary<EquipmentCategory, StatModifier[]> Effects;
    }
}
