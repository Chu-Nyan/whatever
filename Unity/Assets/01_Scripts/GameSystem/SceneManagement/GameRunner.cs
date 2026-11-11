using Chunity.Data;
using Whatever.Entities.Items;
using Whatever.Facade;

namespace Whatever.Core
{
    public class GameRunner
    {
        public void RunTestScene(GameStartRequest request)
        {
            RestoreSaveData(request);
            SetPlayer(request.PlayerFacade, 1, request.SaveData.Player);

            request.PlayerFacade.InitHUD();
        }

        private void RestoreSaveData(GameStartRequest request)
        {
            var saveData = request.SaveData;
            var items = ItemFactory.Instance.Restore(saveData.Items);
            saveData.Persistent.Restore(items, request.PersistentContainer);
        }

        private void SetPlayer(PlayerFacade playerFacade, int id, Pose2D pose)
        {
            playerFacade.CreateCharacter(id, pose);
            playerFacade.FollowCamera();
        }
    }
}
