using Chunity.Data;
using Chunity.GameSystem.Physics;
using Chunity.Utility;
using System;
using System.Collections.Generic;

namespace Whatever.GameSystems
{
    public class CutsceneMapTrigger
    {
        private readonly ObjectPooling<CollisionTrigger> _triggerPooling;
        private readonly List<CollisionTrigger> _triggers;
        private readonly Dictionary<int, CutsceneTriggerData> _dataByTriggerID;

        private Action<string> _triggerEnterAction;

        public CutsceneMapTrigger()
        {
            _triggerPooling = new(() =>
            {
                var trigger = new CollisionTrigger("CutsceneTrigger");
                trigger.RegisterOnEntered(PlayEnterAction);
                return trigger;
            });
            _triggers = new List<CollisionTrigger>(16);
            _dataByTriggerID = new();
        }

        public void RegisterTriggerEnterAction(Action<string> triggerEnterAction)
        {
            _triggerEnterAction += triggerEnterAction;
        }

        public void SetupMap(CutsceneTriggerData[] datas)
        {
            ClearTrigger();

            foreach (var item in datas)
            {
                CollisionTrigger trigger = _triggerPooling.Dequeue();
                IShape shape = ShapeParam.ConvertShape(item.TriggerZones);
                trigger.Setup(shape, new Pose2D(item.Center, 0), true);
                _triggers.Add(trigger);
                _dataByTriggerID.Add(trigger.ID, item);
            }
        }

        private void ClearTrigger()
        {
            foreach (var trigger in _triggers)
            {
                trigger.SetActive(false);
                _triggerPooling.Enqueue(trigger);
            }
            _triggers.Clear();
            _dataByTriggerID.Clear();
        }

        private void PlayEnterAction(int id)
        {
            _triggerEnterAction?.Invoke(_dataByTriggerID[id].Name);
        }
    }
}
