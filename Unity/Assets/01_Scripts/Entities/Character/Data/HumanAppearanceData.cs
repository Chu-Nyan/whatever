namespace Whatever.Entities.Characters
{
    public class HumanAppearanceData : IAppearanceData
    {
        public int Hair;
        public int Eye;
        public int Mouth;
        public int BodyColor;

        public void Copy(HumanAppearanceData data)
        {
            Hair = data.Hair;
            Eye = data.Eye;
            Mouth = data.Mouth;
            BodyColor = data.BodyColor;
        }

        public void Copy(IAppearanceData data)
        {
            if (data is HumanAppearanceData humanData == false)
                return;

            Copy(humanData);
        }
    }
}
