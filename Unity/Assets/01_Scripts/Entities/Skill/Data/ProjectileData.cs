using Chunity.GameSystem.Physics;

namespace Whatever.Entities.Skill
{
    public class ProjectileData
    {
        public SkillBaseData SkillData;
        public int TargetFactionMask;
        public NyanLayerMask Mask;

        public EffectContext EffectContext;

        public void Setup(SkillBaseData data, EffectContext ctx, int targetFactionMask, NyanLayerMask mask)
        {
            SkillData = data;
            EffectContext = ctx;
            TargetFactionMask = targetFactionMask;
            Mask = mask;
        }
    }

    public struct EffectContext
    {
        public float Damage;

        public EffectContext(float damage)
        {
            Damage = damage;
        }
    }
}
