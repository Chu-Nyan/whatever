using Chunity.Core;
using Chunity.Utility;
using System.Collections.Generic;
using UnityEngine.U2D;
using Whatever.Entities.Items;
using Whatever.GameSystems.Entity;

namespace Whatever.Core
{
    public class ItemRepository
    {
        public readonly ItemDefinitionData[] ItemDefinition;
        public readonly Dictionary<int, ConsumableDefinitionData> ConsumableDefinition;
        public readonly Dictionary<int, EquipmentDefinitionData> EquipmentDefinition;
        public readonly Dictionary<int, MaterialDefinitionData> MaterialDefinition;

        public ItemRepository()
        {
            ItemDefinition = LoadItemDef();
            ConsumableDefinition = DataBase.DeserializeToDictionary<ItemConsumableDto, ConsumableDefinitionData>("ItemConsumableData", a => a.ToData());
            EquipmentDefinition = LoadEuipment();
            MaterialDefinition = LoadMaterial();
        }

        private ItemDefinitionData[] LoadItemDef()
        {
            var def = DataBase.DeserializeToData<ItemBaseDto, ItemDefinitionData>("ItemBaseData", a => a.ToData());
            var iconSprite = AssetManager.LoadAssetSync<SpriteAtlas>("ItemIcon");
            for (int i = 1; i < def.Length; i++)
            {
                def[i].Icon = iconSprite.GetSprite($"Item_Icon_{def[i].ID:D3}");
            }

            return def;
        }

        private Dictionary<int, EquipmentDefinitionData> LoadEuipment()
        {
            var def = DataBase.DeserializeToDictionary<ItemEquipmentDto, EquipmentDefinitionData>("ItemEquipmentData", a => a.ToData());

            var weapon = JsonHelper.DeserializeObject<ItemWeaponDto>("ItemWeaponData");
            foreach (var item in weapon)
            {
                def[item.ID].DefaultStats = item.ToModifier();
            }

            var armor = JsonHelper.DeserializeObject<ItemWeaponDto>("ItemArmorData");
            foreach (var item in armor)
            {
                def[item.ID].DefaultStats = item.ToModifier();
            }

            var stats = DataBase.DeserializeToDictionaryArr<ItemEquipmentStatsDto, StatModifier>("ItemEquipmentStatsData", a => a.ToData());
            foreach (var item in def)
            {
                if (stats.TryGetValue(item.Key, out var bonus) == false)
                    bonus = StatModifier.Empty;

                item.Value.BonusStats = bonus;
            }
            foreach (var item in stats)
            {
                def[item.Key].BonusStats = item.Value;
            }

            return def;
        }

        private Dictionary<int, MaterialDefinitionData> LoadMaterial()
        {
            var def = DataBase.DeserializeToDictionary<ItemMaterialDto, MaterialDefinitionData>("ItemMaterialData", a => a.ToData());

            var materialStats = JsonHelper.DeserializeObject<ItemMaterialStatsDto>("ItemMaterialStatsData");
            var tempDic = new Dictionary<EquipmentCategory, List<StatModifier>>()
            {
                { EquipmentCategory.Weapon, new() },
                { EquipmentCategory.Armor, new() }
            };

            var currentId = materialStats[0].ID;

            foreach (var item in materialStats)
            {
                if (item.ID != currentId)
                {
                    currentId = item.ID;
                    SaveEffect(item.ID);
                    foreach (var kv in tempDic)
                        kv.Value.Clear();
                }

                tempDic[item.TargetCategory].Add(item.ToStatModifier());
            }
            SaveEffect(materialStats[^1].ID);

            return def;

            void SaveEffect(int id)
            {
                def[id].Effects = new Dictionary<EquipmentCategory, StatModifier[]>
                {
                    { EquipmentCategory.Weapon, tempDic[EquipmentCategory.Weapon].Count > 0 ? tempDic[EquipmentCategory.Weapon].ToArray() : StatModifier.Empty },
                    { EquipmentCategory.Armor, tempDic[EquipmentCategory.Armor].Count > 0 ? tempDic[EquipmentCategory.Armor].ToArray() : StatModifier.Empty }
                };
            }
        }
    }
}
