using UnityEngine;

namespace Chunity.Framework
{
    public struct VCamFollowData
    {
        // VCam
        public Quaternion Rotation;
        public float FieldOfView;

        // Follow
        public Vector3 FollowOffset;
        public Vector3 PositionDamping;

        public VCamFollowData(Quaternion rotation, float fov, Vector3 followOffset, Vector3 damping)
        {
            Rotation = rotation;
            FieldOfView = fov;
            FollowOffset = followOffset;
            PositionDamping = damping;
        }

        public static VCamFollowData GetData(VCamFollow vCam)
        {
            return new VCamFollowData
            {
                Rotation = vCam.transform.rotation,
                FieldOfView = vCam.CinemachineCamera.Lens.FieldOfView,

                FollowOffset = vCam.CinemachineFollow.FollowOffset,
                PositionDamping = vCam.CinemachineFollow.TrackerSettings.PositionDamping
            };
        }
    }
}
