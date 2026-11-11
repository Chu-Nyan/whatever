using Whatever.Facade;
using Whatever.GameSystems;
using Whatever.GameSystems.Persistence;

namespace Whatever.Core
{
    public class GameStartRequest
    {
        public GameSaveData SaveData;
        public PersistentContainer PersistentContainer;
        public PlayerParty Party;
        public PlayerFacade PlayerFacade;
    }
}
