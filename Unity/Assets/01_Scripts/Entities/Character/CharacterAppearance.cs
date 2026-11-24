using UnityEngine;

namespace Whatever.Entities.Characters
{
    public abstract class CharacterAppearance : MonoBehaviour
    {
        public abstract void SetMesh(IAppearanceData data);
    }
}
