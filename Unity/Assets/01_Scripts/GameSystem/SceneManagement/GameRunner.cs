using Chunity.Framework;
using UnityEngine;
using Whatever.Entities.Characters;
using Whatever.Facade;
using Whatever.UI;

namespace Whatever.Core
{
    public class GameRunner
    {
        public void RunTestScene(GameStartRequest request)
        {
            SetPlayer(request.PlayerFacade, 1, new(5, 0, 5));
            UIManager.Instance.GetUI<HudUI>().Show();

            for (int i = 0; i < 4; i++)
            {
                CharacterFactory.Instance.CreateCharacter(2, new Vector3(3 + (i * 2), 0, 8));
                CharacterFactory.Instance.CreateCharacter(3, new Vector3(3 + (i * 2), 0, 2));
            }
        }

        private void SetPlayer(PlayerFacade playerFacade, int id, Vector3 pos)
        {
            playerFacade.CreateCharacter(id, pos);
            playerFacade.FollowCamera();
        }
    }
}
