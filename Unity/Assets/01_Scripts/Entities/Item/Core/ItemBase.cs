using Chunity.Core;

namespace Whatever.Entities.Items
{
    public abstract class ItemBase
    {
        public readonly int InstanceID;

        public readonly ItemDefinitionData Def;
        public ItemInstancedata Inst;

        public ItemBase(ItemDefinitionData item)
        {
            Def = item;
            Inst = new();
            InstanceID = IDGenerator.Next();
        }

        public abstract bool CanUse();
        public abstract bool TryUse(UseRequest request);

        public virtual bool CanRemove()
        {
            return Inst.Amount <= 0;
        }
    }
}
