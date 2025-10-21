using GrabAndBonkV2.Data;
using GrabAndBonkV2.Factories.UiFactory.Interfaces;
using GrabAndBonkV2.Models;
using GrabAndBonkV2.Services.CLasses;
using Il2Cpp;
using Il2CppAssets.Scripts._Data.Tomes;
using Il2CppAssets.Scripts.Actors.Player;
using Il2CppAssets.Scripts.Inventory__Items__Pickups.Stats;

namespace GrabAndBonkV2.Factories.UiFactory.Classes
{
    public class TomeFactory : IFactory
    {
        private readonly ListViewNumbersModel _listViewNumbersModel;

        public TomeFactory(ListViewNumbersModel listViewNumbersModel)
        {
            _listViewNumbersModel = listViewNumbersModel;
        }

        public void Show()
        {
            var dataManager = UnityEngine.Object.FindObjectOfType<DataManager>();
            var tomesData = new ItemsUIservice<ETome, TomeData>(dataManager.tomeData);
            tomesData.ItemUIInitializer(
                _listViewNumbersModel,
                x => x.ItemData.name,
                item =>
                {
                    MyPlayer.Instance.inventory.tomeInventory.AddTome(
                         item.Item2,
                         new Il2CppSystem.Collections.Generic.List<StatModifier>(),
                         Il2CppAssets.Scripts.Inventory__Items__Pickups.ERarity.Legendary
                     );
                    TomeDataModel.GetAllTomesToMap()[item.Item2.eTome]?.Invoke();
                }, 0
            );
        }
    }
}
