namespace Whatever.GameSystems
{
    public class UserSetting
    {
        public SignatureData Signature;

        public bool HasAcceptedTerms => Signature.Strokes.Count > 0;

        public UserSetting()
        {
            Signature = new();
        }
    }
}
