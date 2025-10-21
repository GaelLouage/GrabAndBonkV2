using GrabAndBonkV2.Constants;
using GrabAndBonkV2.Factories.UiFactory.Interfaces;
using GrabAndBonkV2.Helpers;
using GrabAndBonkV2.Models;
using Il2Cpp;
using Il2CppAssets.Scripts.Actors.Enemies;
using Il2CppAssets.Scripts.Actors.Player;
using UnityEngine;

namespace GrabAndBonkV2.Factories.UiFactory.Classes
{
    public class MiscFactory  : IFactory
    {
        private readonly ListViewNumbersModel _miscRecord;
        private static bool _isInstaKill;
        public MiscFactory(ListViewNumbersModel miscRecord)
        {
            _miscRecord = miscRecord;
        }

        public void Show()
        {
            var spawnInteractables = UnityEngine.Object.FindObjectOfType<SpawnInteractables>();
            if (GUI.Button(new Rect(30, 100, 135, 30), "InstaKill", UIDesignHelpers.BackGround(ColorsUIModel.Grey, Color.white)))
            {
                _isInstaKill = !_isInstaKill;
            }
            if (_isInstaKill)
            {
                InstaKill();
            }

            if (GUI.Button(new Rect(30, 150, 135, 30),
                   "Add 100 Silver", UIDesignHelpers.BackGround(ColorsUIModel.Grey, Color.white)))
            {
                MyPlayer.Instance.inventory.AddSilver(100);
            }

            if (GUI.Button(new Rect(30, 200, 135, 30),
                    "Add 1000 Gold", UIDesignHelpers.BackGround(ColorsUIModel.Grey, Color.white)))
            {
                MyPlayer.Instance.inventory.ChangeGold(9999);
            }

            if (GUI.Button(new Rect(30, 250, 135, 30),
                  "Spawn Chests", UIDesignHelpers.BackGround(ColorsUIModel.Grey, Color.white)))
            {
                spawnInteractables.SpawnChests();
            }
            if (GUI.Button(new Rect(30, 300, 135, 30),
                           "Spawn Chests", UIDesignHelpers.BackGround(ColorsUIModel.Grey, Color.white)))
            {
                spawnInteractables.SpawnChests();
            }
            // column 2
            if (GUI.Button(new Rect(170, 100, 135, 30), "Shrine Spawn", UIDesignHelpers.BackGround(ColorsUIModel.Grey, Color.white)))
            {
                spawnInteractables.SpawnShrines();
            }
            // banishes/ skipes/ refreshes
            if (GUI.Button(new Rect(170, 150, 135, 30), "Banishes 9999", UIDesignHelpers.BackGround(ColorsUIModel.Grey, Color.white)))
            {
                MyPlayer.Instance.inventory.banishes = 9999;
            }
            if (GUI.Button(new Rect(170, 200, 135, 30), "Skips 9999", UIDesignHelpers.BackGround(ColorsUIModel.Grey, Color.white)))
            {
                MyPlayer.Instance.inventory.skips = 9999;
            }
            if (GUI.Button(new Rect(170, 250, 135, 30), "Refreshes 9999", UIDesignHelpers.BackGround(ColorsUIModel.Grey, Color.white)))
            {
                MyPlayer.Instance.inventory.refreshes = 9999;
            }
            if (GUI.Button(new Rect(170, 300, 135, 30), "Unlock All", UIDesignHelpers.BackGround(ColorsUIModel.Grey, Color.white)))
            {
                UnlockAllSteamQuests();
            }
        }

        private static void InstaKill()
        {
            var enemies = GameObject.FindObjectsOfType<Enemy>();
            if (enemies is not null)
            {
                foreach (var enemy in enemies)
                {
                    enemy.Kill();
                }
            }
        }

        private static void UnlockAllSteamQuests()
        {
            var achiements = DataManager.Instance.achievementsData;
            foreach (var item in achiements)
            {

                //SaveManager.Instance.progression.achievements.Clear();
                SaveManager.Instance.progression.CompleteAchievement(item.value);
                SaveManager.Instance.progression.ClaimAchievement(item.value);
            }
        }
    }
}
