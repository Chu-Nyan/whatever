using Whatever.Entities.Characters;

namespace Whatever.Core
{
    public class CharacterRepository
    {
        public readonly CharacterDefinitionData[] DefinitionData;

        public CharacterRepository()
        {
            DefinitionData = DataBase.DeserializeToData<CharacterDefinitionDto, CharacterDefinitionData>("CharacterDefinitionData", a => a.ToData());

            var humanAppearance = DataBase.DeserializeToDictionary<CharacterHumanAppearanceDto, HumanAppearanceData>("CharacterHumanAppearanceData", a => a.ToData());
            var singleAppearance = DataBase.DeserializeToDictionary<CharacterSingleAppearanceDto, SingleAppearanceData>("CharacterSingleAppearanceData", a => a.ToData());
            var stats = DataBase.DeserializeToData<CharacterStatsDto, float[]>("CharacterStatsData", a => a.ToData());

            for (int i = 1; i < DefinitionData.Length; i++)
            {
                DefinitionData[i].Stats = stats[i];
                DefinitionData[i].IsHuman = humanAppearance.ContainsKey(i);
                DefinitionData[i].AppearanceData = DefinitionData[i].IsHuman == true ? humanAppearance[i] : singleAppearance[i];
            }
        }
    }
}
