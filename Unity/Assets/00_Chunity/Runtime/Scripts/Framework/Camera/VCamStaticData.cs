using UnityEngine;

namespace Chunity.Framework
{
    public struct VCamStaticData
    {
        public Vector3 Position;
        public Quaternion Rotation;
        public float FieldOfView;

        public VCamStaticData(Vector3 pos, Quaternion rot, float pov)
        {
            Position = pos;
            Rotation = rot;
            FieldOfView = pov;
        }

        public static VCamStaticData GetData(VCamStatic cam)
        {
            return new()
            {
                Position = cam.transform.position,
                Rotation = cam.transform.rotation,
                FieldOfView = cam.CinemachineCamera.Lens.FieldOfView
            };
        }
    }
}
