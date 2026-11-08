using Chunity.GameSystem.Physics;
using Whatever.Entities.Effect;

namespace Whatever.Entities.Skill
{
    public class ProjectileData
    {
        public SkillBaseData SkillData;
        public int TargetFactionMask;
        public NyanLayerMask Mask;

        public EffectRequest EffectContext;

        public void Setup(SkillBaseData data, EffectRequest ctx, int targetFactionMask, NyanLayerMask mask)
        {
            SkillData = data;
            EffectContext = ctx;
            TargetFactionMask = targetFactionMask;
            Mask = mask;
        }
    }
}
