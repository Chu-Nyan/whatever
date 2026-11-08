using UnityEngine;
using Whatever.Core;
using Whatever.Entities.Skill;
using Whatever.GameSystems.Entity;

namespace Whatever.Entities.Items
{
    public class Consumable : ItemBase
    {
        public readonly ConsumableDefinitionData ConsumableDef;
        public ConsumableInstanceData ConsumableInst;

        public Consumable(ItemDefinitionData item, ConsumableDefinitionData consumable) : base(item)
        {
            ConsumableDef = consumable;
            ConsumableInst = new();
        }

        public override bool CanUse()
        {
            return Inst.Amount - ConsumableDef.ConsumeStack >= 0;
        }

        public override bool TryUse(UseRequest request)
        {
            if (CanUse() == false)
                return false;
            if (request.User.CooldownSys.ContainItems(Def.ID) == true)
                return false;

            var effectData = DataBase.Instance.SkillRepo.EffectData[ConsumableDef.EffectID];
            var ctx = new EffectContext(1);
            request.User.CombatSystem.AddEffect(effectData, ctx);
            request.User.CooldownSys.Set(CooldownSystem.Category.Item, Def.ID, ConsumableDef.Cooldown);
            Inst.Amount -= ConsumableDef.ConsumeStack;
            Debug.Log($"Inst.Amount = " + Inst.Amount);
            return true;
        }
    }
}
