using GrabAndBonkV2.Factories.UiFactory.Interfaces;
using GrabAndBonkV2.Models;
using GrabAndBonkV2.Services.CLasses;
using Il2Cpp;
using Il2CppAssets.Scripts.Actors.Player;

namespace GrabAndBonkV2.Factories.UiFactory.Classes
{
    public class WeaponFactory : IFactory 
    {
        private readonly ListViewNumbersModel _listViewNumbersModel;

        public WeaponFactory(ListViewNumbersModel listViewNumbersModel)
        {
            _listViewNumbersModel = listViewNumbersModel;
        }

        public void Show()
        {
            var dataManager = UnityEngine.Object.FindObjectOfType<DataManager>();
            var items = new ItemsUIservice<EWeapon, WeaponData>(dataManager.weapons);
            items.ItemUIInitializer(
                _listViewNumbersModel,
                x => x.ItemData.name,
                item =>
                {
                    MyPlayer.Instance.inventory.weaponInventory.AddWeapon(item.Item2, null);
                }, 2
            );
        }
    }
}
