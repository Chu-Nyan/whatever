using Chunity.Framework;
using System;
using System.Collections.Generic;
using Whatever.GameSystems;
using Whatever.UI;

namespace Whatever.Core
{
    public class TitleRunner
    {
        private enum State { None, ToS, Waiting, Title }

        private Dictionary<State, Action> _stateAction;
        private State _currentState;

        private UserSaveData _userData;

        public TitleRunner()
        {
            _stateAction = new();
            _stateAction[State.ToS] = EnterTermsOfService;
            _stateAction[State.Waiting] = EnterWaitingScreen;
            _stateAction[State.Title] = EnterTitle;
            _currentState = State.None;
        }

        public void Run(UserSaveData userSetting)
        {
            _userData = userSetting;

            if (userSetting.HasAcceptedTerms == false)
            {
                EnterState(State.ToS);
            }
            else
            {
                EnterState(State.Waiting);
            }
        }

        private void EnterState(State state)
        {
            if (_currentState == state)
                return;

            _currentState = state;
            _stateAction[state].Invoke();
        }


        private void EnterTermsOfService()
        {
            var ui = UIManager.Instance.ShowUI<TermsOfServiceUI>();
            ui.Submitted += a =>
            {
                _userData.Signature = a;
                SaveLoadSystem.SaveUserData(_userData);
            };

            ui.Hidden += a => EnterState(State.Waiting);
        }

        private void EnterWaitingScreen()
        {
            var waitingScreen = UIManager.Instance.ShowUI<WaitingScreenUI>();
            waitingScreen.Hidden += a => EnterState(State.Title);
        }

        private void EnterTitle()
        {
            var loadUI = UIManager.Instance.GetUI<GameLoadUI>();
            loadUI.SetSaveData(_userData.Slots);
            UIManager.Instance.ShowUI<GameLoadUI>();
            UIManager.Instance.ShowUI<ProgramTitleBarUI>();
        }
    }
}
