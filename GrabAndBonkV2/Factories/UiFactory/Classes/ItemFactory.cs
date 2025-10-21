using GrabAndBonkV2.Factories.UiFactory.Interfaces;
using GrabAndBonkV2.Models;
using GrabAndBonkV2.Services.CLasses;
using Il2Cpp;
using Il2CppAssets.Scripts.Actors.Player;
using Il2CppAssets.Scripts.Inventory__Items__Pickups.Items;

namespace GrabAndBonkV2.Factories.UiFactory.Classes
{
    public class ItemFactory : IFactory
    {
        private readonly ListViewNumbersModel _listViewNumbersModel;
        public ItemFactory(ListViewNumbersModel listViewNumbersModel)
        {
            _listViewNumbersModel = listViewNumbersModel;
        }
        public void Show()
        {
            var dataManager = UnityEngine.Object.FindObjectOfType<DataManager>();
            var itemsData = new ItemsUIservice<EItem, ItemData>(dataManager.itemData);
            itemsData.ItemUIInitializer(
                _listViewNumbersModel,
                x => x.ItemData.name,
                item =>
                {
                    MyPlayer.Instance.inventory.itemInventory.AddItem(item.Item2.eItem);
                }, 4
            );
        }
    }
}
