using UnityEngine;

namespace Whatever.GameSystems
{
    public abstract class MapAuthoring : MonoBehaviour
    {
        [SerializeField]
        private string _runtimeKey;
        [SerializeField]
        private UseType _useType;

        public string RuntimeKey => _runtimeKey;
        public UseType UseType => _useType;

        public abstract object GetSetupData();
    }
}
