using Chunity.Core;
using Chunity.Framework;
using Chunity.Utility;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using Whatever.Entities.Characters;
using Whatever.Entities.Items;
using Whatever.Entities.Skill;
using Whatever.Facade;
using Whatever.GameSystems;
using Whatever.GameSystems.Persistence;
using Whatever.ObjectControl;
using Whatever.UI;

namespace Whatever.Core
{
    [DefaultExecutionOrder(1)]
    public class TestSceneBootstrap : MonoBehaviour
    {
        [SerializeField]
        private EngineSetting _engineSetting;
        [SerializeField]
        private CinemachineBrain _camearaBrain;

        private ReceiverController _controller;
        private CharacterObserver _characterObserver;
        private VCamFollow _topviewCam;
        private PlayerFacade _playerFacade;
        private PersistentContainer _container;
        private PlayerParty _party;
        private MapFacade _mapFacade;
        private CutscenePlayer _cutscenePlayer;

        [SerializeField]
        private GameSaveData _saveData;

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
            _controller = transform.AddComponent<ReceiverController>();
            _characterObserver = transform.AddComponent<CharacterObserver>();
            _topviewCam = CameraFactory.Instance.CreateFollow(new(Quaternion.Euler(25f, 0f, 0f), 50, new(0, 12, -8f), new(0, 0, 0)));
            _container = new();
            _party = new();
            _cutscenePlayer = new();
        }

        private void InitStatic()
        {
            CharacterFactory.Instance.Init(_container);
            var mapDef = new MapDefinition();
            mapDef.NameKey = "map.test";
            mapDef.ID = "Test";
            mapDef.GenerateData = JsonHelper.Deserialize<MapGeneratedData>(string.Format(MapRepository.GeneratedDataPath, "Test"));
            DataBase.Instance.MapRepo.Def.Add(mapDef.ID, mapDef);
        }

        private void InitInstance()
        {
            _container.CategoryInvenByKey[PlayerParty.StorageKey] = _party.Storage;
            _container.InventoryByKey[PlayerParty.BagKey] = _party.Party;
            _cutscenePlayer.Init(_camearaBrain, UIManager.Instance.GetUI<SpeechBubbleUI>());
        }

        private void CreateFacade()
        {
            var hud = UIManager.Instance.GetUI<HudUI>();
            var gameMenu = UIManager.Instance.GetUI<GameMenuUI>();
            _playerFacade = new(CharacterFactory.Instance, _controller, hud, gameMenu, _container, _characterObserver, _topviewCam, _party);
            _mapFacade = new(CharacterFactory.Instance, DataBase.Instance.MapRepo);
        }

        private void InitFacade()
        {
            _playerFacade.InitObserverCallbacks();
        }

        private void GameStart()
        {
            SetTestSaveData();
            var request = new GameStartRequest
            {
                SaveData = _saveData,
                Party = _party,
                PlayerFacade = _playerFacade,
                PersistentContainer = _container,
                MapFacade = _mapFacade
            };

            new GameRunner().RunTestScene(request);
        }

        private void SetTestSaveData()
        {
            var container = new PersistentContainer();
            var playerStorage = new CategoryInventory(PlayerParty.StorageCapacity);
            playerStorage.TryAdd(ItemFactory.Instance.Create(1, 1));
            playerStorage.TryAdd(ItemFactory.Instance.Create(2, 1));
            playerStorage.TryAdd(ItemFactory.Instance.Create(3, 1));
            playerStorage.TryAdd(ItemFactory.Instance.Create(4, 1));
            playerStorage.TryAdd(ItemFactory.Instance.Create(5, 1));
            playerStorage.TryAdd(ItemFactory.Instance.Create(6, 1));
            playerStorage.TryAdd(ItemFactory.Instance.Create(7, 1));
            playerStorage.TryAdd(ItemFactory.Instance.Create(8, 1));
            container.CategoryInvenByKey.Add(PlayerParty.StorageKey, playerStorage);

            var playerPartyBag = new Inventory(PlayerParty.BagCapacity);
            container.InventoryByKey.Add(PlayerParty.BagKey, playerPartyBag);

            var playerCharacterInven = new Inventory(2);
            playerCharacterInven.TryAdd(ItemFactory.Instance.Create(3, 10));
            playerCharacterInven.TryAdd(ItemFactory.Instance.Create(4, 10));
            container.InventoryByKey.Add("player", playerCharacterInven);


            var loadout = new QuickSlotLoadout();
            loadout.CopySlot(new int[] { 0, 0, 1, 2, 0, 0, 0, 0, 0, 0, 0, 0, 3, 4 });
            container.QuickSlotByKey["player"] = loadout;
            _saveData.Save(_saveData.MapName, _saveData.Player, container);
        }
    }
}
