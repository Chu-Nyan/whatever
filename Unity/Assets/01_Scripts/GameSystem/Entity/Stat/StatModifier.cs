namespace Whatever.GameSystems.Entity
{
    public struct StatModifier
    {
        public static readonly StatModifier[] Empty = new StatModifier[0];

        public StatType Stat;
        public ModifierType Modifier;
        public float Value;

        public StatModifier(StatType stat, ModifierType modifier, float value)
        {
            Stat = stat;
            Modifier = modifier;
            Value = value;
        }
    }
}
