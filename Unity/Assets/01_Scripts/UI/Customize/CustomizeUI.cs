using Chunity.Core;
using Chunity.Framework;
using Chunity.Utility;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Whatever.Entities.Characters;

namespace Whatever.UI
{
    public class CustomizeUI : UIController, IInitializable
    {
        private ObjectPooling<NameItemsView> _nameitemsPool;
        [SerializeField]
        private ImageButtonView[] _taps;
        [SerializeField]
        private Button _exit;
        [SerializeField]
        private TextButtonView _reset;
        [SerializeField]
        private TextButtonView _confirm;
        [SerializeField]
        private RectTransform _optionContent;

        private HumanAppearanceData _originalData;
        private HumanAppearanceData _previewData;
        [SerializeField]
        private TMP_Text _previewHumanTemp;

        private List<NameItemsView> _activeItems;

        public event Action<HumanAppearanceData> Confirmed;

        public override UIType UIType => UIType.Popup;

        public void Init()
        {
            _nameitemsPool = new
                (
                    () => AssetManager.InstantiateAssetSync<NameItemsView>("NameItems", "Items", _optionContent),
                    a => a.gameObject.SetActive(true)
                );

            _originalData = new();
            _previewData = new();
            _activeItems = new();
            _taps[0].Button.onClick.AddListener(ShowBodyList);
            _taps[1].Button.onClick.AddListener(ShowHairList);
            _taps[2].Button.onClick.AddListener(ShowEyeList);
            _taps[3].Button.onClick.AddListener(ShowMouthList);

            _exit.onClick.AddListener(Hide);
            _confirm.Button.onClick.AddListener(OnConfirmed);
            _reset.Button.onClick.AddListener(ResetPreviewData);
        }

        public void Setup(HumanAppearanceData data)
        {
            _originalData.Copy(data);
            _previewData.Copy(data);
        }

        private void ChangePart(HumanAppearance.Part part, int number)
        {
            _previewData.Parts[(int)part] = number;
            var text = "";
            for (int i = 0; i < _previewData.Parts.Length; i++)
            {
                text += $"{(HumanAppearance.Part)i} {_previewData.Parts[i]}\n";
            }
            _previewHumanTemp.text = text;
            // TODO : UI용 HumanAppearance 추가해서 적용
        }

        private void ShowHairList()
        {
            ResetPanel();
            var item = _nameitemsPool.Dequeue();
            _activeItems.Add(item);
            item.Name.text = "Hair";
            item.Setup(15);
            item.Clicked += (a) => ChangePart(HumanAppearance.Part.Hair, a);
        }

        private void ShowEyeList()
        {
            ResetPanel();
            var item = _nameitemsPool.Dequeue();
            _activeItems.Add(item);
            item.Name.text = "Eye";
            item.Setup(10);
            item.Clicked += (a) => ChangePart(HumanAppearance.Part.Eye, a);
        }

        private void ShowMouthList()
        {
            ResetPanel();
            var item = _nameitemsPool.Dequeue();
            _activeItems.Add(item);
            item.Name.text = "Mouth";
            item.Setup(4);
            item.Clicked += (a) => ChangePart(HumanAppearance.Part.Mouth, a);
        }

        private void ShowBodyList()
        {
            ResetPanel();
            var item = _nameitemsPool.Dequeue();
            _activeItems.Add(item);
            item.Name.text = "BodyColor";
            item.Setup(2);
            item.Clicked += (a) => ChangePart(HumanAppearance.Part.BodyColor, a);
        }

        private void ResetPanel()
        {
            for (int i = 0; i < _activeItems.Count; i++)
            {
                _activeItems[i].gameObject.SetActive(false);
                _nameitemsPool.Enqueue(_activeItems[i]);
            }
            _activeItems.Clear();
        }

        private void ResetPreviewData()
        {
            for (int i = 0; i < _originalData.Parts.Length; i++)
            {
                ChangePart((HumanAppearance.Part)i, _originalData.Parts[i]);
            }
        }

        private void OnConfirmed()
        {
            Confirmed?.Invoke(_previewData);
            Hide();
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
