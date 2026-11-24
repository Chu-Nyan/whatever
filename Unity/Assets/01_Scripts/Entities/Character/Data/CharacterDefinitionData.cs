using Whatever.GameSystems;

namespace Whatever.Entities.Characters
{
    public class CharacterDefinitionData
    {
        public int ID;
        public string NameKey;
        public string DescKey;
        public FactionType Faction;
        public bool IsHuman;
        public float[] Stats;

        public int SkillSetID;
        public IAppearanceData AppearanceData;
    }
}
