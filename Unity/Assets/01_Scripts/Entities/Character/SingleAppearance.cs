using UnityEngine;

namespace Whatever.Entities.Characters
{
    public class SingleAppearance : CharacterAppearance
    {
        public MeshRenderer MeshPart;

        public override void SetMesh(IAppearanceData data)
        {
            Debug.Log("Single appearance changed");
        }
    }
}
