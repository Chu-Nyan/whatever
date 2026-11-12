using Chunity.Core;
using Chunity.Utility;
using System;
using System.Collections.Generic;
using Whatever.GameSystems;

namespace Whatever.Core
{
    public class DataBase : Singleton<DataBase>
    {
        public readonly WorldProfile WorldProfile;
        public readonly SkillRepository SkillRepo;
        public readonly CharacterRepository CharacterRepo;
        public readonly ItemRepository ItemRepo;
        public readonly EffectRepository EffectRepo;
        public readonly MapRepository MapRepo;

        public DataBase()
        {
            WorldProfile = AssetManager.LoadAssetSync<WorldProfile>("WorldProfile");
            SkillRepo = new();
            CharacterRepo = new();
            ItemRepo = new();
            EffectRepo = new();
            MapRepo = new();

            SkillRepo.Link(EffectRepo.Effects);
        }

        public static K[] ConvertToData<T, K>(T[] dtos, Func<T, K> toData) where T : IHasKey
        {
            K[] result = new K[dtos[dtos.Length - 1].Key + 1];

            for (int i = 0; i < dtos.Length; i++)
            {
                result[dtos[i].Key] = toData(dtos[i]);
            }

            return result;
        }

        public static K[] DeserializeToData<T, K>(string path, Func<T, K> toData) where T : IHasKey
        {
            var dtos = JsonHelper.DeserializeObject<T>(path);
            return ConvertToData(dtos, toData);
        }

        public static K[][] ConvertToArray<T, K>(T[] dtos, Func<T, K> converter) where T : IHasKey
        {
            var result = new K[dtos[dtos.Length - 1].Key + 1][];

            int i = 0;
            while (i < dtos.Length)
            {
                int start = i;
                int currentKey = dtos[start].Key;

                while (i < dtos.Length && dtos[i].Key == currentKey)
                {
                    i++;
                }

                int size = i - start;
                var array = new K[size];

                for (int j = 0; j < size; j++)
                {
                    array[j] = converter(dtos[start + j]);
                }

                result[currentKey] = array;
            }

            return result;
        }
        public static K[][] DeserializeToArray<T, K>(string path, Func<T, K> converter) where T : IHasKey
        {
            var dtos = JsonHelper.DeserializeObject<T>(path);
            return ConvertToArray(dtos, converter);
        }

        public static Dictionary<int, K[]> ConvertToDictionaryArr<T, K>(T[] dtos, Func<T, K> converter) where T : IHasKey
        {
            var result = new Dictionary<int, K[]>();

            int i = 0;
            while (i < dtos.Length)
            {
                int start = i;
                int currentKey = dtos[start].Key;

                while (i < dtos.Length && dtos[i].Key == currentKey)
                {
                    i++;
                }

                int size = i - start;
                var array = new K[size];

                for (int j = 0; j < size; j++)
                {
                    array[j] = converter(dtos[start + j]);
                }

                result[currentKey] = array;
            }

            return result;
        }

        public static Dictionary<int, K[]> DeserializeToDictionaryArr<T, K>(string path, Func<T, K> converter) where T : IHasKey
        {
            var dtos = JsonHelper.DeserializeObject<T>(path);
            return ConvertToDictionaryArr(dtos, converter);
        }

        public static Dictionary<int, K> DeserializeToDictionary<T, K>(string path, Func<T, K> converter) where T : IHasKey
        {
            var dtos = JsonHelper.DeserializeObject<T>(path);
            var dic = new Dictionary<int, K>(dtos.Length);
            for (int i = 0; i < dtos.Length; i++)
            {
                dic[dtos[i].Key] = converter(dtos[i]);
            }

            return dic;
        }
    }
}
