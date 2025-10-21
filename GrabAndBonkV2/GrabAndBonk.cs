using GrabAndBonkV2.Factories.UiFactory.Classes;
using GrabAndBonkV2.Helpers;
using Il2Cpp;
using Il2CppAssets.Scripts._Data.Tomes;
using Il2CppAssets.Scripts.Actors.Player;
using Il2CppAssets.Scripts.Inventory__Items__Pickups.Items;
using Il2CppInterop.Runtime;
using Il2CppTMPro;
using MelonLoader;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

[assembly: MelonInfo(typeof(GrabAndBonkV2.GrabAndBonk), "GrabAndBonkV2", "2.0.0", "Loganner")]
[assembly: MelonGame("Ved", "Megabonk")]
namespace GrabAndBonkV2
{
    public class GrabAndBonk : MelonMod
    {
        private UIBaseFactory _uIService;

        public override void OnInitializeMelon()
        {

            _uIService = new UIBaseFactory();
        }
        public override void OnUpdate()
        {
            try
            {
                if (Input.GetKeyDown(KeyCode.Insert))
                {
                    _uIService.ShowUI = !_uIService.ShowUI;
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Msg(ex.Message);
            }
        }
        public override void OnGUI()
        {
            try
            {
                if (_uIService.ShowUI) 
                {
                    _uIService.MainUI();
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Msg(ex.Message);
            }
        }
    }
}
