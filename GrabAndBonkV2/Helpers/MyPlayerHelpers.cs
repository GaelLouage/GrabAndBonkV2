using Il2CppAssets.Scripts.Actors.Player;
using Il2CppAssets.Scripts.Inventory__Items__Pickups.Stats;

namespace GrabAndBonkV2.Helpers
{
    public class MyPlayerHelpers
    {
        public static void ChangeStat(Il2CppAssets.Scripts.Menu.Shop.EStat stat)
        {
            MyPlayer.Instance.inventory.statInventory.ChangeStat(
                             new Il2CppAssets.Scripts.Inventory__Items__Pickups.Stats.StatModifier()
                             {
                                 modification = 1,
                                 modifyType = EStatModifyType.Addition,
                                 stat = stat,
                             }, true, 0, false);
        }
    }
}
