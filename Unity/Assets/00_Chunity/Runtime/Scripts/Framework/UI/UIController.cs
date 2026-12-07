using System;
using UnityEngine;

namespace Chunity.Framework
{
    public abstract class UIController : MonoBehaviour
    {
        public Canvas Canvas;
        public event Action<UIController> Hidden;

        public abstract UIType UIType { get; }

        public virtual void Show()
        {
            gameObject.SetActive(true);
        }

        public virtual void Hide()
        {
            Hidden?.Invoke(this);
            Hidden = null;
            gameObject.SetActive(false);
        }
    }
}
