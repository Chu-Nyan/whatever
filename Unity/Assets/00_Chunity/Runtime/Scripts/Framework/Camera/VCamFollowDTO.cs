using System;
using UnityEngine;

namespace Chunity.Framework
{
    [Serializable]
    public struct VCamFollowDTO
    {
        // VCam
        public Quaternion Rotation;
        public float FieldOfView;

        // Follow
        public Vector3 FollowOffset;
        public Vector3 PositionDamping;
        public string TargetObj;
        public string LookAtObj;

        public VCamFollowDTO(Quaternion rotation, float fov, Vector3 followOffset, Vector3 damping, string target, string lookAt)
        {
            Rotation = rotation;
            FieldOfView = fov;
            FollowOffset = followOffset;
            PositionDamping = damping;
            TargetObj = target;
            LookAtObj = lookAt;
        }
    }
}
