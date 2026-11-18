using Chunity.GameSystem.Physics;
using Newtonsoft.Json;
using UnityEngine;

namespace Whatever.GameSystems
{
    public class CutsceneTriggerData
    {
        public string Name;
        public float CenterX;
        public float CenterY;
        public ShapeParam[] TriggerZones;

        [JsonIgnore]
        public Vector2 Center
        {
            get => new(CenterX, CenterY);
        }
    }
}
