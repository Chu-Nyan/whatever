using Chunity.Framework;
using System;
using UnityEngine;

namespace Whatever.GameSystems
{
    public class VCamAuthoring : MapAuthoring
    {
        public MonoBehaviour VCam;

        public override object GetSetupData()
        {
            if (VCam is VCamFollow follow)
            {
                return VCamFollowData.GetData(follow);
            }
            else if (VCam is VCamStatic staticCam)
            {
                return VCamStaticData.GetData(staticCam);
            }

            throw new Exception();
        }
    }
}
