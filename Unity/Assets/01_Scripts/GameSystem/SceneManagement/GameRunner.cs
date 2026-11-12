using Chunity.Data;
using System.Threading.Tasks;
using Whatever.Entities.Items;
using Whatever.Facade;

namespace Whatever.Core
{
    public class GameRunner
    {
        public async void RunTestScene(GameStartRequest request)
        {
            RestoreSaveData(request);
            await LoadMap(request);
            SetPlayer(request.PlayerFacade, 1, request.SaveData.Player);

            request.PlayerFacade.InitHUD();
        }

        private void RestoreSaveData(GameStartRequest request)
        {
            var saveData = request.SaveData;
            var items = ItemFactory.Instance.Restore(saveData.Items);
            saveData.Persistent.Restore(items, request.PersistentContainer);
        }

        private async Task LoadMap(GameStartRequest request)
        {
            var mapFacade = request.MapFacade;
            await mapFacade.LoadMap(request.SaveData.MapName);
        }

        private void SetPlayer(PlayerFacade playerFacade, int id, Pose2D pose)
        {
            playerFacade.CreateCharacter(id, pose);
            playerFacade.FollowCamera();
        }
    }
}
