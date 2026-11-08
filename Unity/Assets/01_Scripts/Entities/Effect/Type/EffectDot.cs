using UnityEngine;
using Whatever.GameSystems.Entity;

namespace Whatever.Entities.Effect
{
    public class EffectDot : ISkillEffect
    {
        private EffectDotData _data;
        private EffectRequest _context;
        private bool _isDone;
        private float _remainInterval;
        private float _remainTick;

        public bool IsDone
        {
            get => _isDone;
        }

        public void Setup(EffectDotData data, EffectRequest context)
        {
            _data = data;
            _context = context;
            _isDone = false;
            _remainInterval = EffectDotData.DamageInterval;
            _remainTick = Mathf.CeilToInt(_data.Duration / EffectDotData.DamageInterval);
        }

        public void Tick(Stats stats)
        {
            _remainInterval -= Time.deltaTime;
            if (_remainInterval <= 0)
            {
                _remainTick--;
                _remainInterval += EffectDotData.DamageInterval;
                // TODO 

                if (_remainTick <= 0)
                    _isDone = true;
            }
        }
    }
}
