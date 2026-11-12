using UnityEngine;
using Whatever.ObjectControl;

namespace Whatever.Entities.Characters
{
    public struct CharacterSpawnRequest
    {
        public int CharacterID;
        public BrainType BrainType;
        public Vector3 Position;
        public Quaternion Rotation;

        public CharacterSpawnRequest(int CharacterID, BrainType brainType, Vector3 position, Quaternion rotation)
        {
            this.CharacterID = CharacterID;
            BrainType = brainType;
            Position = position;
            Rotation = rotation;
        }
    }
}
