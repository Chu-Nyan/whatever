using UnityEngine;

namespace Chunity.Framework
{
    public abstract class UIController : MonoBehaviour
    {
        public abstract UIType UIType { get; }

        public abstract void Show();
        public abstract void Hide();
    }
}
