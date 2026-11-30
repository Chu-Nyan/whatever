using UnityEngine;

namespace Whatever.Entities.Characters
{
    public class HumanAppearance : CharacterAppearance
    {
        public const int PartCount = 4;
        public enum Part { Hair, Eye, Mouth, BodyColor }

        public MeshRenderer[] MeshPart;

        public override void SetMesh(IAppearanceData data)
        {
            Debug.Log("Human appearance changed");
        }

        public void SetMesh(HumanAppearanceData data)
        {

        }

        public void SetMesh(Part part, int id)
        {

        }
    }
}
