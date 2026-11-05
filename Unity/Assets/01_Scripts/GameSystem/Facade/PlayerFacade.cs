using Chunity.Framework;
using UnityEngine;
using Whatever.Entities.Characters;
using Whatever.Entities.Items;
using Whatever.GameSystems;
using Whatever.GameSystems.Stat;
using Whatever.ObjectControl;
using Whatever.UI;

namespace Whatever.Facade
{
    public class PlayerFacade
    {
        private readonly CharacterFactory _factory;
        private readonly ObjectController _controller;
        private readonly PersistentDataContainer _persistentContainer;
        private readonly HudUI _hudUI;
        private readonly GameMenuUI _gameMenuUI;
        private readonly PlayerCharacterObserver _observer;
        private readonly VCamFollow _mainCam;

        private Character _player;
        private CategoryInventory _inven;
        private QuickSlotLoadout _quickslot;

        public PlayerFacade(CharacterFactory factory, ObjectController controller, HudUI hudUI, GameMenuUI gameMenuUI, PersistentDataContainer persistentContainer, PlayerCharacterObserver observer, VCamFollow mainCam)
        {
            _factory = factory;
            _controller = controller;
            _hudUI = hudUI;
            _gameMenuUI = gameMenuUI;
            _persistentContainer = persistentContainer;
            _observer = observer;
            _mainCam = mainCam;

            _inven = new(80);
            _inven.TryAdd(ItemFactory.Instance.Create(1, 1));
            _inven.TryAdd(ItemFactory.Instance.Create(1, 1));
            _inven.TryAdd(ItemFactory.Instance.Create(1, 1));
            _inven.TryAdd(ItemFactory.Instance.Create(1, 1));
            _inven.TryAdd(ItemFactory.Instance.Create(2, 1));
            _inven.TryAdd(ItemFactory.Instance.Create(2, 1));
            _inven.TryAdd(ItemFactory.Instance.Create(2, 1));
            _inven.TryAdd(ItemFactory.Instance.Create(5, 1));
            _inven.TryAdd(ItemFactory.Instance.Create(5, 1));
            _inven.TryAdd(ItemFactory.Instance.Create(6, 1));
            _inven.TryAdd(ItemFactory.Instance.Create(7, 1));
            _inven.TryAdd(ItemFactory.Instance.Create(8, 1));

            InitHUD(_hudUI, _gameMenuUI);
            _gameMenuUI.SetPlayerCarrier(_inven);
        }

        private void InitHUD(HudUI hud, GameMenuUI gameMenu)
        {
            hud.SetupBtn(HudUI.ButtonType.Setting, () =>
            {
                gameMenu.ShowSetting();
                gameMenu.Show();
            });
            hud.SetupBtn(HudUI.ButtonType.Equipment, () =>
            {
                gameMenu.SetPlayerCharacter(_player);
                gameMenu.ShowEquipment();
                gameMenu.Show();
            });
            hud.SetupBtn(HudUI.ButtonType.Inven, () =>
            {
                gameMenu.SetPlayerCarrier(_inven);
                gameMenu.ShowInventory();
                gameMenu.Show();
            });
            hud.SetupBtn(HudUI.ButtonType.Skill, () =>
            {
                gameMenu.SetPlayerCharacter(_player);
                gameMenu.ShowSkill();
                gameMenu.Show();
            });
            hud.SetupBtn(HudUI.ButtonType.Quest, () =>
            {
                gameMenu.ShowQuest();
                gameMenu.Show();
            });
        }

        public void InitObserverCallbacks()
        {
            _observer.SkillCooldownChanged += RefreshQuickSlotCooldown;
            _observer.StatsChanged += RefreshHudUIStats;
        }

        public Character CreateCharacter(int id, Vector3 position)
        {
            var player = _factory.CreateCharacter(id, position, "player");
            player.SkillBook.AddSkill(1);
            player.SkillBook.AddSkill(2);
            BindPlayer(player);
            _player = player;
            return player;
        }

        public void FollowCamera()
        {
            _mainCam.SetThirdPersonTarget(_player.transform);
        }

        public void BindPlayer(Character character)
        {
            _quickslot = _persistentContainer.GetQuickSlot("player");
            _controller.ConnectPlayerAgent(character, _quickslot);
            _observer.SetCharacter(character);
            SetupHudUI(character);
            _gameMenuUI.SetPlayerCharacter(character);
        }

        private void RefreshHudUIStats(Stats stat)
        {
            _hudUI.Stats.SetHP(stat[ResourceType.Health] / stat[StatType.Health]);
            _hudUI.Stats.SetMP(stat[ResourceType.Mana] / stat[StatType.Mana]);
            _hudUI.Stats.SetStamina(stat[ResourceType.Stamina] / stat[StatType.Stamina]);
        }

        private void SetupHudUI(Character player)
        {
            for (int i = 0; i < 10; i++)
            {
                var id = _quickslot[i + 2];
                if (id == 0)
                    _hudUI.QuickSlot.SetupEmpty(i);
                else if (player.SkillBook.Contains(id) == false)
                    _hudUI.QuickSlot.SetupFalse(i);
                else
                    _hudUI.QuickSlot.SetupSlot(i, null, player.CooldownSys.GetRemainTime(CooldownSystem.Category.Skill, id));
            }

            for (int i = 10; i < 12; i++)
            {
                var id = _quickslot[i + 2];
                if (id == 0)
                    _hudUI.QuickSlot.SetupEmpty(i);
                else if (player.Inventory.QuickSlot.TryGetItem(id, out var item) == false)
                    _hudUI.QuickSlot.SetupFalse(i);
                else
                    _hudUI.QuickSlot.SetupSlot(i, null, player.CooldownSys.GetRemainTime(CooldownSystem.Category.Item, id));
            }
        }

        private void RefreshQuickSlotCooldown(CooldownSystem cooldownSys)
        {
            for (int i = 0; i < 10; i++)
            {
                var id = _quickslot[i + 2];
                if (cooldownSys.ContainSkills(id) == false)
                    continue;

                _hudUI.QuickSlot.RefreshCooldown(i, cooldownSys.GetRemainTime(CooldownSystem.Category.Skill, id));
            }

            for (int i = 10; i < 12; i++)
            {
                var id = _quickslot[i + 2];
                if (cooldownSys.ContainItems(id) == false)
                    continue;
                _hudUI.QuickSlot.RefreshCooldown(i, cooldownSys.GetRemainTime(CooldownSystem.Category.Item, id));
            }
        }
    }
}
