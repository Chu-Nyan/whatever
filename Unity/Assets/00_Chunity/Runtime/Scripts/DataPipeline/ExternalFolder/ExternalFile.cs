using Newtonsoft.Json;
using System.IO;
using UnityEngine;

namespace Chunity.DataPipeline
{
    public static class ExternalFile
    {
#if UNITY_EDITOR
        public static readonly string RootFolder = Path.Combine(Application.dataPath, "00_Chunity/Runtime/Settings", ExternalFolderName);
#elif UNITY_IOS || UNITY_ANDROID
    public static readonly string RootFolder = Application.persistentDataPath;
#else
    public static readonly string RootFolder = Path.Combine(Directory.GetParent(Application.dataPath)?.FullName, ExternalFolderName);
#endif
        public const string ExternalFolderName = "External_Data";
        public const string LanguagesFolder = "Languages";
        public const string SavesFolder = "Saves";

        private static string LoadJson(string folderPath, string fileName)
        {
            var path = Path.Combine(RootFolder, folderPath, $"{fileName}.json");
            if (File.Exists(path) == false)
                return string.Empty;

            return File.ReadAllText(path);
        }

        public static bool TryLoadJson<T>(string folderpath, string name, out T item)
        {
            item = default;
            var text = LoadJson(folderpath, name);
            if (string.IsNullOrEmpty(text) == true)
                return false;

            item = JsonConvert.DeserializeObject<T>(text);
            return true;
        }

        public static void SaveJson<T>(string folderPath, string fileName, T item)
        {
            var directoryPath = Path.Combine(RootFolder, folderPath);
            Directory.CreateDirectory(directoryPath);
            var path = Path.Combine(directoryPath, $"{fileName}.json");
            var json = JsonConvert.SerializeObject(item, Formatting.Indented);
            File.WriteAllText(path, json);
        }
    }
}
