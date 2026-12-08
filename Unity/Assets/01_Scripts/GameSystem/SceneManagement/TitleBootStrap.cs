using Chunity.Core;
using UnityEngine;
using Whatever.GameSystems;

namespace Whatever.Core
{
    public class TitleBootStrap : MonoBehaviour
    {
        [SerializeField]
        private EngineSetting _engineSetting;

        private UserSaveData _userSetting;

        private void Awake()
        {
            ChuEngine.Run(_engineSetting, transform.parent);

            CreateStatic();
            CreateInstance();

            InitStatic();
            InitInstance();

            CreateFacade();
            InitFacade();

            GameStart();
        }

        private void CreateStatic()
        {
            new DataBase();
        }

        private void CreateInstance()
        {
            _userSetting = SaveLoadSystem.LoadOrCreateUserData();
        }

        private void InitStatic()
        {
        }

        private void InitInstance()
        {
        }

        private void CreateFacade()
        {
        }

        private void InitFacade()
        {
        }

        private void GameStart()
        {
            var runner = new TitleRunner();
            runner.Run(_userSetting);
        }

    }
}
