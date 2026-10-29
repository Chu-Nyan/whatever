using Whatever.Entities.Characters;

namespace Whatever.Entities.Items
{
    public struct UseRequest
    {
        public Character User;
        public Inventory Source;
        public int SlotIndex;

        public UseRequest(Character user, Inventory source, int slotIndex)
        {
            User = user;
            Source = source;
            SlotIndex = slotIndex;
        }
    }
}
