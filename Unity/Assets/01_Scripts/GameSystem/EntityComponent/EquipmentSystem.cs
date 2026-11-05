using System;
using Whatever.Entities.Characters;
using Whatever.Entities.Items;

namespace Whatever.GameSystems.EntityComponent
{
    public class EquipmentSystem
    {
        public static readonly int SlotCount = Enum.GetValues(typeof(EquipmentSlot)).Length;

        private readonly Equipment[] _slots;

        public EquipmentSystem()
        {
            _slots = new Equipment[SlotCount];
        }

        public Equipment GetEquipment(int index)
        {
            return _slots[index];
        }

        public void Equip(Equipment newItem, Character user, out Equipment previous)
        {
            var slotIndex = (int)newItem.EquipmentDef.Slot;
            previous = _slots[slotIndex];
            if (previous != null)
                RemoveStats(previous, user);

            _slots[slotIndex] = newItem;
            ApplyStats(newItem, user);
        }

        public Equipment Unequip(EquipmentSlot slot, Character user)
        {
            var temp = _slots[(int)slot];
            _slots[(int)slot] = null;
            RemoveStats(temp, user);

            return temp;
        }

        private void ApplyStats(Equipment item, Character user)
        {
            var stats = user.Data.StatIns;

            stats.ApplyModifier(item.EquipmentDef.DefaultStats);
            stats.ApplyModifier(item.EquipmentDef.StatModifiers);
        }

        private void RemoveStats(Equipment item, Character user)
        {
            var stats = user.Data.StatIns;

            stats.RemoveModifier(item.EquipmentDef.DefaultStats);
            stats.RemoveModifier(item.EquipmentDef.StatModifiers);
        }
    }
}
