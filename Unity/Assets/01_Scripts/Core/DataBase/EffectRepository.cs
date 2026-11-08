using Whatever.Entities.Effect;

namespace Whatever.Core
{
    public class EffectRepository
    {
        public readonly IEffectData[][] Effects;

        private readonly EffectInstantData[] _instants;
        private readonly EffectDotData[] _dots;
        private readonly EffectAreaData[] _areas;
        private readonly EffectTimerData[] _timers;

        public EffectRepository()
        {
            _timers = DataBase.DeserializeToData<EffectTimerDto, EffectTimerData>("EffectTimerData", a => a.ToData());
            _areas = DataBase.DeserializeToData<EffectAreaDto, EffectAreaData>("EffectAreaData", a => a.ToData());
            _dots = DataBase.DeserializeToData<EffectDotDto, EffectDotData>("EffectDotData", a => a.ToData());
            _instants = DataBase.DeserializeToData<EffectInstantDto, EffectInstantData>("EffectInstantData", a => a.ToData());
            Effects = DataBase.DeserializeToArray<EffectSequenceDto, IEffectData>("EffectSequenceData", a => GetEffectData(a.EffectType, a.EffectID));
        }

        private IEffectData GetEffectData(EffectType type, int id)
        {
            switch (type)
            {
                case EffectType.Instant:
                    return _instants[id];
                case EffectType.Dot:
                    return _dots[id];
                case EffectType.Area:
                    return _areas[id];
                case EffectType.Timer:
                    return _timers[id];
                default:
                    throw new System.Exception();
            }
        }
    }
}
