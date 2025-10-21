using GrabAndBonkV2.Constants;
using GrabAndBonkV2.Data;
using GrabAndBonkV2.Helpers;
using GrabAndBonkV2.Models;
using GrabAndBonkV2.Services.CLasses;
using Il2Cpp;
using Il2CppAssets.Scripts._Data.Tomes;
using Il2CppAssets.Scripts.Actors.Player;
using Il2CppAssets.Scripts.Inventory__Items__Pickups.Items;
using Il2CppAssets.Scripts.Inventory__Items__Pickups.Stats;
using MelonLoader;
using MelonLoader.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace GrabAndBonkV2.Factories.UiFactory.Classes
{
    public class UIBaseFactory
    {
        public bool ShowUI;
        // items
        private ListViewNumbersModel _itemRecord = new ListViewNumbersModel();
        private ListViewNumbersModel _weaponRecord = new ListViewNumbersModel();
        private ListViewNumbersModel _tomeRecord = new ListViewNumbersModel();
        private ListViewNumbersModel _miscRecord = new ListViewNumbersModel();
        private int _tabCounter = 1;
        public void MainUI()
        {
            try
            {
                if (ShowUI)
                {
                    //main Box
                    GUI.Box(new Rect(10, 10, 600,450),
                     "",
                    UIDesignHelpers.BackGround(ColorsUIModel.DarkestGreen, ColorsUIModel.DarkGreen));
                    // nav
                    Navigation();
                    var dataManager = UnityEngine.Object.FindObjectOfType<DataManager>();
                    // items 
                    UIFactoryHandler.Initialzize(_tabCounter,new [] {  _weaponRecord, _itemRecord, _tomeRecord,_miscRecord }).Show();
                }
            }
            catch { }
        }


        private void Navigation()
        {
            switch (_tabCounter)
            {
                case 1:
                    ChageNavColorsOnActive(
                        ColorsUIModel.DarkestGreen,
                        ColorsUIModel.LightGreen,
                        ColorsUIModel.LightGreen,
                        ColorsUIModel.LightGreen,
                        Color.yellow,
                        Color.white,
                        Color.white,
                        Color.white);
                    break;
                case 2:
                    ChageNavColorsOnActive(
                        ColorsUIModel.LightGreen,
                        ColorsUIModel.DarkestGreen,
                        ColorsUIModel.LightGreen,
                        ColorsUIModel.LightGreen,
                        Color.white,
                        Color.yellow,
                        Color.white,
                        Color.white);
                    break;
                case 3:
                    ChageNavColorsOnActive(
                        ColorsUIModel.LightGreen,
                        ColorsUIModel.LightGreen,
                        ColorsUIModel.DarkestGreen,
                        ColorsUIModel.LightGreen,
                        Color.white,
                        Color.white,
                        Color.yellow,
                        Color.white);
                    break;
                case 4:
                    ChageNavColorsOnActive(
                        ColorsUIModel.LightGreen,
                        ColorsUIModel.LightGreen,
                        ColorsUIModel.LightGreen,
                        ColorsUIModel.DarkestGreen,
                        Color.white,
                        Color.white,
                        Color.white,
                        Color.yellow);

                    break;
                default:
                    throw new NotImplementedException();
            }
        }

        private void ChageNavColorsOnActive(
            Color oneBackColor,
            Color twoBackColor,
            Color threeBackColor,
            Color fourBackColor,
            Color oneForeGround,
            Color twoForeGround,
            Color threeForeGround,
            Color fourForeGround)
        {
            if (GUI.Button(new Rect(10, 10, 150, 60), $"WEAPONS", UIDesignHelpers.BackGround(oneBackColor, oneForeGround)))
            {
                _tabCounter = 1;
            }
            if (GUI.Button(new Rect(160, 10, 150, 60), $"ITEMS", UIDesignHelpers.BackGround(twoBackColor, twoForeGround)))
            {
                _tabCounter = 2;
            }
            if (GUI.Button(new Rect(310, 10, 150, 60), $"TOMES", UIDesignHelpers.BackGround(threeBackColor, threeForeGround)))
            {
                _tabCounter = 3;
            }
            if (GUI.Button(new Rect(460, 10, 150, 60), $"MISC", UIDesignHelpers.BackGround(fourBackColor, fourForeGround)))
            {
                _tabCounter = 4;
            }
        }
    }
}
