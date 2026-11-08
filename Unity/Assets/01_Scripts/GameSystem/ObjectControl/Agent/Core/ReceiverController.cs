using System.Collections.Generic;
using UnityEngine;

namespace Whatever.ObjectControl
{
    public class ReceiverController : MonoBehaviour
    {
        private AgentFactory _factory;
        private Dictionary<int, Agent> _agentByReceiverId;
        private HashSet<Agent> _agents;
        private Agent _player;

        private void Awake()
        {
            _factory = new();
            _agentByReceiverId = new();
            _agents = new();
            _player = _factory.CreatePlayerAgent();
        }

        private void Update()
        {
            foreach (var item in _agents)
            {
                item.Tick();
            }
        }

        public void ConnectPlayerAgent(IInputReceiver receiver, QuickSlotLoadout loadout)
        {
            ConnectController(_player, receiver);
            var brain = ((PlayerBrain)_player.Brain);
            brain.SetupLoadout(loadout);

            _player.SetActive(true);
        }

        public void DisconnectAgent(IInputReceiver receiver)
        {
            if (_agentByReceiverId.TryGetValue(receiver.ReceiverID, out var agent) == true)
            {
                agent.SetActive(false);
                _agents.Remove(agent);
                _agentByReceiverId.Remove(receiver.ReceiverID);
            }
        }

        private void ConnectController(Agent agent, IInputReceiver receiver)
        {
            if (_agentByReceiverId.ContainsKey(receiver.ReceiverID) == true)
                DisconnectAgent(receiver);

            agent.Connect(receiver);
            _agents.Add(agent);
            _agentByReceiverId.Add(receiver.ReceiverID, agent);
        }

    }
}
