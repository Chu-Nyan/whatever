using Whatever.Entities.Characters;
using Whatever.Entities.Items;

namespace Whatever.Facade
{
    public class PlayerParty
    {
        public enum Member { Player, Second, Third }
        public readonly CategoryInventory Storage;
        public readonly Inventory Party;
        public readonly Character[] Members;

        public Character Player => Members[0];

        public PlayerParty()
        {
            Storage = new(70);
            Party = new(30);
            Members = new Character[3];
        }
    }
}
