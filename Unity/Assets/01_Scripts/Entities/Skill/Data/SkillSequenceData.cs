using Chunity.GameSystem.Physics;
using UnityEngine;
using Whatever.Entities.Effect;

namespace Whatever.Entities.Skill
{
    public class SkillSequenceData
    {
        public int ID;
        public int EffectID;
        public int Order;
        public float ActiveTime;
        public float Speed;
        public ShapeParam[] Hitboxes;
        public IEffectData[] EffectDatas;

        public Mesh HitBoxMesh;
    }
}
