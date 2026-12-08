using Chunity.Core;
using Chunity.Framework;
using System;
using TMPro;
using UnityEngine;

namespace Whatever.UI
{
    public class ModalUI : UIController, IInitializable
    {
        public enum Style { Normal, Notice }

        private const string _defaultConfirmKey = "Yes";
        private const string _defaultCancelKey = "No";

        [SerializeField]
        private TMP_Text _body;
        [SerializeField]
        private TextButtonView _confirmBtn;
        [SerializeField]
        private TextButtonView _cancel;
        private Style _style = Style.Normal;

        public event Action Confirmed;
        public event Action Canceled;

        public override UIType UIType => UIType.System;

        public void Init()
        {
            _confirmBtn.Button.onClick.AddListener(Confirm);
            _cancel.Button.onClick.AddListener(Cancel);
        }

        public void SetText(Style style, string bodyKey, string yesKey, string noKey)
        {
            ChangeStyle(style);
            _body.text = bodyKey;
            _confirmBtn.Text.text = yesKey;
            _cancel.Text.text = noKey;
            _cancel.gameObject.SetActive(true);
        }

        public void SetText(Style style, string bodyKey)
        {
            SetText(style, bodyKey, _defaultConfirmKey, _defaultCancelKey);
        }

        private void ChangeStyle(Style style)
        {
            if (_style == style)
                return;

            switch (_style)
            {
                case Style.Normal:
                    _cancel.gameObject.SetActive(true);
                    break;
                case Style.Notice:
                    _cancel.gameObject.SetActive(false);
                    break;
            }
        }

        public void Confirm()
        {
            Confirmed?.Invoke();
            Hide();
        }

        public void Cancel()
        {
            Canceled?.Invoke();
            Hide();
        }
    }
}
