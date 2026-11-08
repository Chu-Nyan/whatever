using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Whatever.UI
{
    public class UIHovering : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [HideInInspector]
        public int ContentID;
        public event Action<int, PointerEventData> Entered;
        public event Action<int, PointerEventData> Exited;

        public void OnPointerEnter(PointerEventData eventData)
        {
            Entered?.Invoke(ContentID, eventData);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            Entered?.Invoke(ContentID, eventData);
        }
    }
}
