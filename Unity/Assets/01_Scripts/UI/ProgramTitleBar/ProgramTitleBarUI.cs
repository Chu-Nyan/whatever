using Chunity.Core;
using Chunity.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace Whatever.UI
{
    public class ProgramTitleBarUI : UIController, IInitializable
    {
        [SerializeField] private Button _logo;
        [SerializeField] private Button _close;
        [SerializeField] private TextButtonView _setting;
        [SerializeField] private TextButtonView _help;
        [SerializeField] private TextButtonView _quit;

        public override UIType UIType => UIType.Popup;

        public void Init()
        {
            _close.onClick.AddListener(Quit);
            _quit.Button.onClick.AddListener(Quit);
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
