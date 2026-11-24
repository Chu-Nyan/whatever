using UnityEngine;

namespace Whatever.Entities.Characters
{
    public class HumanAppearance : CharacterAppearance
    {
        public enum HumanPart { Hair, Eye, Mouth, BodyColor }

        public MeshRenderer[] MeshPart;

        public override void SetMesh(IAppearanceData data)
        {
            Debug.Log("Human appearance changed");
        }
    }
}
