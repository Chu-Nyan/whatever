namespace Whatever.Entities.Characters
{
    public class HumanAppearanceData : IAppearanceData
    {
        public int[] Parts;

        public HumanAppearanceData()
        {
            Parts = new int[HumanAppearance.PartCount];
        }

        public void Copy(HumanAppearanceData data)
        {
            for (int i = 0; i < data.Parts.Length; i++)
            {
                Parts[i] = data.Parts[i];
            }
        }

        public void Copy(IAppearanceData data)
        {
            if (data is HumanAppearanceData humanData == false)
                return;

            Copy(humanData);
        }
    }
}
