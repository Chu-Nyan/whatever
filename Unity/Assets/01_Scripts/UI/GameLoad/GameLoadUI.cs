using Chunity.Core;
using Chunity.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Whatever.GameSystems;

namespace Whatever.UI
{
    public class GameLoadUI : UIController, IInitializable
    {
        private enum SlotMenu { Continue, Load, Remove, NewTravel }

        [SerializeField]
        private RawImage _backGround;
        [SerializeField]
        private Button _previousStepper;
        [SerializeField]
        private Button _nextStepper;
        [SerializeField]
        private TextButtonView[] _menus;

        private int _currentIndex;
        private List<SaveSlotData> _saveSlots;

        public override UIType UIType => UIType.Popup;

        public void Init()
        {
            _previousStepper.onClick.AddListener(ClickPreviousStepper);
            _nextStepper.onClick.AddListener(ClickNextStepper);
        }

        public override void Show()
        {
            base.Show();
            ChangeIndex(0);
        }

        public void SetSaveData(List<SaveSlotData> data)
        {
            _saveSlots = data;
        }

        private void ClickPreviousStepper()
        {
            ChangeIndex(_currentIndex - 1);
        }

        private void ClickNextStepper()
        {
            ChangeIndex(_currentIndex + 1);
        }

        private void ChangeIndex(int index)
        {
            _currentIndex = Math.Clamp(index, 0, _saveSlots.Count);
            _previousStepper.gameObject.SetActive(_currentIndex > 0);
            _nextStepper.gameObject.SetActive(_currentIndex < _saveSlots.Count);
            Debug.Log(_currentIndex);
            _menus[(int)SlotMenu.Continue].gameObject.SetActive(_currentIndex < _saveSlots.Count);
            _menus[(int)SlotMenu.Load].gameObject.SetActive(_currentIndex < _saveSlots.Count);
            _menus[(int)SlotMenu.Remove].gameObject.SetActive(_currentIndex < _saveSlots.Count);
            _menus[(int)SlotMenu.NewTravel].gameObject.SetActive(_currentIndex >= _saveSlots.Count);
        }
    }
}
