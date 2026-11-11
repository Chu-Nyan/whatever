using Chunity.Data;
using Chunity.Framework;
using Chunity.Utility;
using UnityEngine;
using Whatever.Entities.Characters;
using Whatever.GameSystems;
using Whatever.GameSystems.Entity;
using Whatever.GameSystems.Persistence;
using Whatever.ObjectControl;
using Whatever.UI;

namespace Whatever.Facade
{
    public class PlayerFacade
    {
        private readonly CharacterFactory _factory;
        private readonly ReceiverController _controller;
        private readonly PersistentContainer _persistentContainer;
        private readonly HudUI _hudUI;
        private readonly GameMenuUI _gameMenuUI;
        private readonly CharacterObserver _observer;
        private readonly VCamFollow _mainCam;

        private readonly PlayerParty _party;
        private QuickSlotLoadout _quickslot;

        public PlayerFacade(CharacterFactory factory, ReceiverController controller, HudUI hudUI, GameMenuUI gameMenuUI, PersistentContainer persistentContainer, CharacterObserver observer, VCamFollow mainCam, PlayerParty party)
        {
            _factory = factory;
            _controller = controller;
            _hudUI = hudUI;
            _gameMenuUI = gameMenuUI;
            _persistentContainer = persistentContainer;
            _observer = observer;
            _mainCam = mainCam;
            _party = party;
        }

        public void InitHUD()
        {
            _hudUI.SetupBtn(HudUI.ButtonType.Setting, () =>
            {
                _gameMenuUI.ShowSetting();
                _gameMenuUI.Show();
            });
            _hudUI.SetupBtn(HudUI.ButtonType.Equipment, () =>
            {
                _gameMenuUI.SetPlayerCharacter(_party.Player);
                _gameMenuUI.ShowEquipment();
                _gameMenuUI.Show();
            });
            _hudUI.SetupBtn(HudUI.ButtonType.Inven, () =>
            {
                _gameMenuUI.SetPlayerCarrier(_party.Storage);
                _gameMenuUI.ShowInventory();
                _gameMenuUI.Show();
            });
            _hudUI.SetupBtn(HudUI.ButtonType.Skill, () =>
            {
                _gameMenuUI.SetPlayerCharacter(_party.Player);
                _gameMenuUI.ShowSkill();
                _gameMenuUI.Show();
            });
            _hudUI.SetupBtn(HudUI.ButtonType.Quest, () =>
            {
                _gameMenuUI.ShowQuest();
                _gameMenuUI.Show();
            });

            _hudUI.Show();
        }

        public void InitObserverCallbacks()
        {
            _observer.SkillCooldownChanged += RefreshQuickSlotCooldown;
            _observer.StatsChanged += RefreshHudUIStats;
        }

        public Character CreateCharacter(int id, Vector3 position, Quaternion quaternion)
        {
            var player = _factory.CreateCharacter(id, position, "player");
            player.SkillBook.AddSkill(1);
            player.SkillBook.AddSkill(2);
            BindPlayer(player);
            _party.Members[(int)PlayerParty.Member.Player] = player;
            return player;
        }

        public Character CreateCharacter(int id, Pose2D pose)
        {
            var pos = pose.Position.ToVector3XZ();
            var quaternion = new Quaternion();
            quaternion.eulerAngles = new Vector3(0, pose.EulerY, 0);
            return CreateCharacter(id, pos, quaternion);
        }

        public void FollowCamera()
        {
            _mainCam.SetThirdPersonTarget(_party.Player.transform);
        }

        public void BindPlayer(Character character)
        {
            _quickslot = _persistentContainer.QuickSlotByKey["player"];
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
                else if (player.QuickSlot.TryGetItem(id, out var item) == false)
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
