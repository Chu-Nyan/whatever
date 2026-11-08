using System;
using System.Collections.Generic;

namespace Whatever.GameSystems.Entity
{
    public class Stats
    {
        public const int StatCount = (int)StatType.WaterRes + 1;

        private float[] _bases;
        private readonly float[] _add;
        private readonly float[] _multiply;
        private readonly float[] _current;

        private readonly Resource[] _resources;
        private readonly HashSet<int> _dirty;

        public event Action<float> HpChanged;

        public float this[StatType type]
        {
            get => _bases[(int)type];
        }

        public float this[ResourceType type]
        {
            get => _resources[(int)type].Value;
        }

        public Stats()
        {
            _add = new float[StatCount];
            _multiply = new float[StatCount];
            _current = new float[StatCount];
            _dirty = new(StatCount);
            _resources = new Resource[((int)ResourceType.Stamina) + 1];
            for (int i = 0; i < _resources.Length; i++)
            {
                _resources[i] = new();
            }
        }

        public void SetupBase(float[] baseStats)
        {
            if (baseStats.Length != StatCount)
                throw new Exception();

            _bases = baseStats;
            ResetModifier();
            ResetResource();
        }

        public void ApplyModifier(StatModifier modifier)
        {
            ApplyStat(modifier, +1);
            Refresh();
        }

        public void ApplyModifier(StatModifier[] modifiers)
        {
            foreach (var item in modifiers)
                ApplyStat(item, +1);

            Refresh();
        }

        public void RemoveModifier(StatModifier modifier)
        {
            ApplyStat(modifier, -1);
            Refresh();
        }

        public void RemoveModifier(StatModifier[] modifiers)
        {
            foreach (var item in modifiers)
                ApplyStat(item, -1);

            Refresh();
        }

        private void ApplyStat(StatModifier modifier, int sign)
        {
            int statIndex = (int)modifier.Stat;

            if (modifier.Modifier == ModifierType.Add)
            {
                _add[statIndex] += modifier.Value * sign;
            }
            else // modifier.Modifier == ModifierType.Multiply
            {
                _multiply[statIndex] += modifier.Value * sign;
            }

            _dirty.Add(statIndex);
        }

        private void Refresh()
        {
            foreach (var index in _dirty)
            {
                _current[index] = Calculate(index);
            }
        }

        public void AddResource(ResourceType type, float value)
        {
            switch (type)
            {
                case ResourceType.Health:
                    _resources[(int)type].Add(value, _current[(int)StatType.Health]);
                    HpChanged?.Invoke(_resources[(int)type].Value);
                    break;
                case ResourceType.Mana:
                    _resources[(int)type].Add(value, _current[(int)StatType.Mana]);
                    break;
                case ResourceType.Stamina:
                    _resources[(int)type].Add(value, _current[(int)StatType.Stamina]);
                    break;
            }
        }

        public void ResetModifier()
        {
            for (int i = 0; i < _bases.Length; i++)
            {
                _add[i] = 0;
                _multiply[i] = 0;
                _current[i] = _bases[i];
            }
        }

        public void ResetResource()
        {
            _resources[(int)ResourceType.Health].Set(_current[(int)StatType.Health]);
            _resources[(int)ResourceType.Mana].Set(_current[(int)StatType.Mana]);
            _resources[(int)ResourceType.Stamina].Set(_current[(int)StatType.Stamina]);
        }

        private float Calculate(int index)
        {
            return (_bases[index] + _add[index]) * _multiply[index];
        }
    }
}
