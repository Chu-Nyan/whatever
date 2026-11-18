using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using Whatever.Core;
using Whatever.Entities.Characters;

namespace Whatever.Facade
{
    public class MapFacade
    {
        private CharacterFactory _characterFactory;
        private MapRepository _repo;

        public MapFacade(CharacterFactory characterFactory, MapRepository repo)
        {
            _characterFactory = characterFactory;
            _repo = repo;
        }

        public async Task LoadMap(string name)
        {
            try
            {
                await LoadMapAsync(name);
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"Map Change Failed, Map type : {name} \n{ex.Message}\n{ex.StackTrace}");
            }

        }

        private async Task LoadMapAsync(string name)
        {
            var op = SceneManager.LoadSceneAsync($"{name}", LoadSceneMode.Additive);
            while (op.isDone == false)
            {
                await Task.Yield();
            }

            await Task.Yield();

            var generateData = _repo.Def[name].GenerateData;
            foreach (var item in generateData.Characters)
            {
                var request = item.Value;
                generateData.RuntimeKey.TryGetValue(item.Key, out var favoritesID);
                _characterFactory.CreateCharacter(request.CharacterID, request.Position, favoritesID);
            }
        }
    }
}
