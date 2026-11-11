using Whatever.Entities.Characters;
using Whatever.Entities.Items;

namespace Whatever.Facade
{
    public class PlayerParty
    {
        public enum Member { Player, Second, Third }

        public const string StorageKey = "PlayerStorage";
        public const string BagKey = "PlayerPartyBag";
        public const int StorageCapacity = 70;
        public const int BagCapacity = 30;

        public CategoryInventory Storage;
        public Inventory Party;
        public readonly Character[] Members;

        public Character Player => Members[0];

        public PlayerParty()
        {
            Members = new Character[3];
            Storage = new(StorageCapacity);
            Party = new(BagCapacity);
        }
    }
}
