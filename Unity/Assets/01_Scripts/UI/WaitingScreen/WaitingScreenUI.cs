using Chunity.Core;
using Chunity.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Whatever.UI
{
    public class WaitingScreenUI : UIController, IInitializable
    {
        [SerializeField]
        private TMP_Text _header;
        [SerializeField]
        private TMP_Text _body;
        [SerializeField]
        private TMP_Text _tail;

        public override UIType UIType => UIType.Background;

        public void Init()
        {
            // TODO : 텍스트 현지화
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
            {
                Hide();
            }
            else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                Hide();
            }
        }
    }
}
