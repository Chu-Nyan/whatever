using Chunity.DataPipeline;

namespace Whatever.GameSystems
{
    public static class SaveLoadSystem
    {
        public const string UserDataFileName = "UserData";

        private static void SaveExternalFolder<T>(string folder, string fileName, T data)
        {
            ExternalFile.SaveJson(folder, fileName, data);
        }

        public static void SaveUserData(UserSaveData saveData)
        {
            SaveExternalFolder(ExternalFile.SavesFolder, UserDataFileName, saveData);
        }

        public static UserSaveData LoadOrCreateUserData()
        {
            if (ExternalFile.TryLoadJson<UserSaveData>(ExternalFile.SavesFolder, UserDataFileName, out var data) == false)
            {
                data = new();
                SaveUserData(data);
            }

            return data;
        }
    }
}
