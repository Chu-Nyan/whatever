using System.Collections.Generic;

namespace Whatever.GameSystems
{
    public class UserSaveData
    {
        public SignatureData Signature;
        public List<SaveSlotData> Slots;

        public bool HasAcceptedTerms => Signature.Strokes.Count > 0;

        public UserSaveData()
        {
            Signature = new();
            Slots = new();
        }
    }
}
