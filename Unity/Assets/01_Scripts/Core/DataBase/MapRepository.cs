using Chunity.Utility;
using System.Collections.Generic;
using Whatever.GameSystems;

namespace Whatever.Core
{
    public class MapRepository
    {
        public const string GeneratedDataPath = "Map{0}Data";
        public const string DefinitioPath = "MapDefinitionData";

        public readonly Dictionary<string, MapDefinition> Def;

        public MapRepository()
        {
            Def = new();
            var dtos = JsonHelper.DeserializeObject<MapDefinitionDto>(DefinitioPath);
            for (int i = 0; i < dtos.Length; i++)
            {
                var def = dtos[i].ToData();
                def.GenerateData = JsonHelper.Deserialize<MapGeneratedData>(string.Format(GeneratedDataPath, "Test"));
                // TODO : 데이터 추가시 하드코딩 제거 후 def.ID 사용
                Def.Add(def.ID, def);
            }
        }
    }
}
