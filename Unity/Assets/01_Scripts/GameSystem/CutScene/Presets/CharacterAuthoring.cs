using UnityEngine;
using Whatever.Entities.Characters;
using Whatever.ObjectControl;

namespace Whatever.GameSystems
{
    public class CharacterAuthoring : MapAuthoring
    {
        [Header("Character")]
        public Character Character;
        public int CharacterID;
        public BrainType BrainType;

        [ContextMenu("Apply")]
        public void Apply()
        {
            Debug.Log($"{Character.name} applied");
        }

        public override object GetSetupData()
        {
            return new CharacterSpawnRequest(CharacterID, BrainType, transform.position, transform.rotation);
        }
    }
}
