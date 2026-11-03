namespace Whatever.Entities.Items
{
    public class Equipment : ItemBase
    {
        public readonly EquipmentDefinitionData EquipmentDef;
        public EquipmentInstanceData EquipmentInst;

        public Equipment(ItemDefinitionData item, EquipmentDefinitionData equipment) : base(item)
        {
            EquipmentDef = equipment;
            EquipmentInst = new();
        }

        public override bool CanUse()
        {
            return true;
        }

        public override bool TryUse(UseRequest request)
        {
            request.User.EquipmentSys.Equip(this, request.User, out var previous);
            request.Source.Remove(this);

            if (previous != null)
            {
                request.Source.Force(previous, request.SlotIndex);
            }
            return true;
        }
    }
}
