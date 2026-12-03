using Chunity.Framework;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace Whatever.UI
{
    public class HudUI : UIController
    {
        public enum ButtonType { Setting, Equipment, Inven, Skill, Quest }
        public StatsViewer Stats;
        public QuickSlotUIContent QuickSlot;

        [SerializeField]
        [Header("Order : Setting, Equipment, Inven, Skill, Quest")]
        private Button[] _gameMenuBtns;

        public override UIType UIType => UIType.Hud;

        public void SetupBtn(ButtonType type, Action callback)
        {
            _gameMenuBtns[(int)type].onClick.AddListener(() => callback.Invoke());
        }

        public override void Show()
        {
            gameObject.SetActive(true);
        }

        public override void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
