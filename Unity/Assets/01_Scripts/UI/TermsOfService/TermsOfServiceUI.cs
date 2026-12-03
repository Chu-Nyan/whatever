using Chunity.Core;
using Chunity.Framework;
using System;
using UnityEngine;
using Whatever.GameSystems;

namespace Whatever.UI
{
    public class TermsOfServiceUI : UIController, IInitializable
    {
        [SerializeField]
        private TextButtonView _submitBtn;
        [SerializeField]
        private TextButtonView _declineBtn;
        [SerializeField]
        private TextButtonView _clearBtn;
        [SerializeField]
        private SignaturePad _signaturePad;

        public event Action<SignatureData> Submitted;

        public override UIType UIType => UIType.Popup;

        public void Init()
        {
            _declineBtn.Button.onClick.AddListener(Quit);
            _clearBtn.Button.onClick.AddListener(_signaturePad.Clear);
            _submitBtn.Button.onClick.AddListener(Submit);
        }

        public override void Show()
        {
            gameObject.SetActive(true);
        }

        public override void Hide()
        {
            gameObject.SetActive(false);
        }

        private void Submit()
        {
            if (_signaturePad.Data.Strokes.Count <= 0)
                return; // TODO : 실패 사유 UI 출력

            Hide();
            Submitted?.Invoke(_signaturePad.Data);
        }

        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
Application.Quit();
#endif
        }
    }
}
