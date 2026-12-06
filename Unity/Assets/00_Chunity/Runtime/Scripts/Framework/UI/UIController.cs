using UnityEngine;

namespace Chunity.Framework
{
    public abstract class UIController : MonoBehaviour
    {
        public Canvas Canvas;
        public abstract UIType UIType { get; }
        public abstract void Show();
        public abstract void Hide();
    }
}
