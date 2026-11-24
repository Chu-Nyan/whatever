namespace Whatever.Entities.Characters
{
    public class SingleAppearanceData : IAppearanceData
    {
        public string ModelPath;

        public void Copy(SingleAppearanceData data)
        {
            ModelPath = data.ModelPath;
        }

        public void Copy(IAppearanceData data)
        {
            if (data is SingleAppearanceData singleMeshData == false)
                return;

            Copy(singleMeshData);
        }
    }
}
