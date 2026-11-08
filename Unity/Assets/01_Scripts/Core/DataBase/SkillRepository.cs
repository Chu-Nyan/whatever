using Chunity.GameSystem.Physics;
using Whatever.Entities.Effect;
using Whatever.Entities.Skill;

namespace Whatever.Core
{
    public class SkillRepository
    {
        public readonly SkillBaseData[] Skills;
        public readonly int[][] SkillSet;

        private readonly SkillSequenceData[][] _sequences;
        private readonly ShapeParam[][] _hitboxes;

        public SkillRepository()
        {
            _hitboxes = DataBase.DeserializeToArray<SkillHitboxDto, ShapeParam>("SkillHitboxData", a => a.ToData());
            _sequences = DataBase.DeserializeToArray<SkillSequenceDto, SkillSequenceData>("SkillSequenceData", a => a.ToData(_hitboxes[a.HitboxID]));
            Skills = DataBase.DeserializeToData<SkillBaseDto, SkillBaseData>("SkillBaseData", a => a.ToData(_sequences[a.CollisionSequenceID]));
            SkillSet = DataBase.DeserializeToArray<SkillSetDto, int>("SkillSetData", a => a.SkillID);
        }

        public void Link(IEffectData[][] effectDatas)
        {
            for (int i = 1; i < _sequences.Length; i++)
            {
                foreach (var step in _sequences[i])
                {
                    step.EffectDatas = effectDatas[step.EffectID];
                }
            }
        }
    }
}
