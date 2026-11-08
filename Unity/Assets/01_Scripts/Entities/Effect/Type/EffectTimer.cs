using UnityEngine;
using Whatever.GameSystems.Entity;

namespace Whatever.Entities.Effect
{
    public class EffectTimer : ISkillEffect
    {
        private EffectTimerData _data;
        private float _remainTime;
        private bool _isDone;

        public bool IsDone
        {
            get => _isDone;
        }

        public void Setup(EffectTimerData data, EffectRequest request)
        {
            _data = data;
            _remainTime = _data.Duration;
            _isDone = false;
        }

        public void Tick(Stats stats)
        {
            _remainTime -= Time.deltaTime;

            if (_remainTime <= 0f)
                _isDone = true;
        }
    }
}
