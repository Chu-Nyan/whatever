using Whatever.GameSystems.Entity;

namespace Whatever.Entities.Characters
{
    public class CharacterData
    {
        public CharacterDefinitionData Def;
        public Stats StatIns;
        public IAppearanceData Customize;

        public CharacterData(bool isHuman)
        {
            StatIns = new();
            if (isHuman == true)
                Customize = new HumanAppearanceData();
            else
                Customize = new SingleAppearanceData();
        }

        public void Setup(CharacterDefinitionData def, IAppearanceData customizeData)
        {
            Def = def;
            StatIns.SetupBase(def.Stats);
            Customize.Copy(customizeData);
        }
    }
}
