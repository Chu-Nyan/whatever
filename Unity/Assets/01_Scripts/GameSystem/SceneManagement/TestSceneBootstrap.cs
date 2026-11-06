using Chunity.Core;
using Chunity.Framework;
using Unity.VisualScripting;
using UnityEngine;
using Whatever.Entities.Characters;
using Whatever.Entities.Items;
using Whatever.Entities.Skill;
using Whatever.Facade;
using Whatever.GameSystems;
using Whatever.ObjectControl;
using Whatever.UI;

namespace Whatever.Core
{
    [DefaultExecutionOrder(1)]
    public class TestSceneBootstrap : MonoBehaviour
    {
        [SerializeField]
        private EngineSetting _engineSetting;

        private ObjectController _controller;
        private PersistentDataContainer _persistentContainer;
        private PlayerCharacterObserver _characterObserver;
        private VCamFollow _topviewCam;
        private PlayerFacade _playerFacade;
        private PlayerParty _party;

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
            new SkillFactory();
            new CharacterFactory();
            new ItemFactory();
        }

        private void CreateInstance()
        {
            _controller = transform.AddComponent<ObjectController>();
            _persistentContainer = new();
            _characterObserver = transform.AddComponent<PlayerCharacterObserver>();
            _topviewCam = CameraFactory.Instance.CreateFollow(new(Quaternion.Euler(25f, 0f, 0f), 50, new(0, 12, -8f), new(0, 0, 0), transform, transform));
            _party = new();
        }

        private void InitStatic()
        {
            CharacterFactory.Instance.Init(_persistentContainer);
        }

        private void InitInstance()
        {
        }

        private void CreateFacade()
        {
            var hud = UIManager.Instance.GetUI<HudUI>();
            var gameMenu = UIManager.Instance.GetUI<GameMenuUI>();
            _playerFacade = new(CharacterFactory.Instance, _controller, hud, gameMenu, _persistentContainer, _characterObserver, _topviewCam, _party);
        }

        private void InitFacade()
        {
            _playerFacade.InitObserverCallbacks();
        }

        private void GameStart()
        {
            var inven = new QuickSlotInventory(2, 8);
            inven.Inventory.TryAdd(ItemFactory.Instance.Create(1, 1));
            inven.Inventory.TryAdd(ItemFactory.Instance.Create(2, 1));
            inven.QuickSlot.TryAdd(ItemFactory.Instance.Create(3, 10));
            inven.QuickSlot.TryAdd(ItemFactory.Instance.Create(4, 10));

            _party.Storage.TryAdd(ItemFactory.Instance.Create(1, 1));
            _party.Storage.TryAdd(ItemFactory.Instance.Create(2, 1));
            _party.Storage.TryAdd(ItemFactory.Instance.Create(3, 1));
            _party.Storage.TryAdd(ItemFactory.Instance.Create(4, 1));
            _party.Storage.TryAdd(ItemFactory.Instance.Create(5, 1));
            _party.Storage.TryAdd(ItemFactory.Instance.Create(6, 1));
            _party.Storage.TryAdd(ItemFactory.Instance.Create(7, 1));
            _party.Storage.TryAdd(ItemFactory.Instance.Create(8, 1));
            var loadout = new QuickSlotLoadout();
            loadout.CopySlot(new int[] { 0, 0, 1, 2, 0, 0, 0, 0, 0, 0, 0, 0, 3, 4 });
            _persistentContainer.SaveQuickSlotInventory("player", inven);
            _persistentContainer.SaveQuickSlotLoadout("player", loadout);


            var request = new GameStartRequest
            {
                PlayerFacade = _playerFacade
            };

            new GameRunner().RunTestScene(request);
        }
    }
}
