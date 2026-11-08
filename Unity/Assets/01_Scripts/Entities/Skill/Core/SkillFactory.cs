using Chunity.Core;
using Chunity.GameSystem.Physics;
using Chunity.Utility;
using System;
using System.Collections.Generic;
using UnityEngine;
using Whatever.Core;
using Whatever.Entities.Effect;
using Whatever.GameSystems;

namespace Whatever.Entities.Skill
{
    public class SkillFactory : Singleton<SkillFactory>
    {
        private static readonly NyanLayerMask _mask = new(NyanLayer.Character);

        private readonly Transform _root;
        private readonly ObjectPooling<Projectile> _objectPool;

        private readonly List<ISkillEffect> _effectBuffer = new();
        private readonly Dictionary<EffectType, Func<IEffectData, EffectRequest, ISkillEffect>> _generateFuncByProcessType;


        public SkillFactory()
        {
            _root = new GameObject("Skill").transform;
            _objectPool = new(() => AssetManager.InstantiateAssetSync<Projectile>("SkillObject", "SkillObject", _root));

            _generateFuncByProcessType = new()
            {
                { EffectType.Instant, CreateStepInstant },
                { EffectType.Dot, CreateStepDot },
                { EffectType.Area, CreateStepArea },
                { EffectType.Timer, CreateStepTimer },
            };
        }


        public SkillCore CreateKernel(int id)
        {
            var kernel = new SkillCore();
            kernel.Setup(DataBase.Instance.SkillRepo.Skills[id]);

            return kernel;
        }

        public Projectile CreateObject(int instigatorID, int skillID, float dmg, FactionType faction, Vector3 start, Vector3 dir)
        {
            var obj = _objectPool.Dequeue();
            obj.Destroyed += _objectPool.Enqueue;

            var skillData = DataBase.Instance.SkillRepo.Skills[skillID];
            var targetFaction = DataBase.Instance.WorldProfile.FactionTable[faction].HostilityMask;
            obj.Setup(instigatorID, skillData, dmg, targetFaction, _mask);
            obj.SetTarget(start, dir);
            obj.SetActive(true);
            return obj;
        }

        public EffectProcess CreateEffects(IEffectData[] effectData, EffectRequest ctx)
        {
            for (int i = 0; i < effectData.Length; i++)
            {
                var type = effectData[i].Type;
                _effectBuffer.Add(_generateFuncByProcessType[type].Invoke(effectData[i], ctx));
            }

            var effects = new EffectProcess();
            effects.Setup(_effectBuffer);
            _effectBuffer.Clear();

            return effects;
        }

        private ISkillEffect CreateStepInstant(IEffectData effectData, EffectRequest ctx)
        {
            var step = new EffectInstant();
            step.Setup((EffectInstantData)effectData, ctx);
            return step;
        }

        private ISkillEffect CreateStepDot(IEffectData effectData, EffectRequest ctx)
        {
            var step = new EffectDot();
            step.Setup((EffectDotData)effectData, ctx);
            return step;
        }

        private ISkillEffect CreateStepArea(IEffectData effectData, EffectRequest ctx)
        {
            var step = new EffectArea();
            step.Setup((EffectAreaData)effectData, ctx);
            return step;
        }

        private ISkillEffect CreateStepTimer(IEffectData effectData, EffectRequest ctx)
        {
            var step = new EffectTimer();
            step.Setup((EffectTimerData)effectData, ctx);
            return step;
        }
    }
}
