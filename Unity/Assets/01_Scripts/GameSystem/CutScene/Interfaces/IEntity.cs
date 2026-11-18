using UnityEngine;

namespace Whatever.GameSystems
{
    public interface IEntity
    {
        public Transform transform { get; }
        public void SetActive(bool value);
    }
}
