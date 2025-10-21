using GrabAndBonkV2.Constants;
using GrabAndBonkV2.Helpers;
using GrabAndBonkV2.Models;
using Il2Cpp;
using Il2CppAssets.Scripts.Actors.Player;
using Il2CppAssets.Scripts.Inventory__Items__Pickups.Items;
using MelonLoader;
using System.Linq;
using UnityEngine;

namespace GrabAndBonkV2.Services.CLasses
{
    public class ItemsUIservice<K, V>
    {
        private Il2CppSystem.Collections.Generic.Dictionary<K, V>? _itemData;
        private List<(K Key, V ItemData)> ItemList = new List<(K Key, V ItemData)>();
        private ListViewNumbersModel _itemRecord = new ListViewNumbersModel();

        public ItemsUIservice(Il2CppSystem.Collections.Generic.Dictionary<K, V> itemData)
        {
            _itemData = itemData;
            foreach (var item in _itemData)
            {
                ItemList.Add((item.key, item.value));
            }
        }

        // Use Func<(K,V), TKey> for ordering and Action<(K,V)> for button action
        public void ItemUIInitializer<TKey>(ListViewNumbersModel itemRecord, Func<(K Key, V ItemData), TKey> keySelector, Action<(K, V)> action, int amountOfNumbers)
        {
            ItemList = ItemList.OrderBy(keySelector).ToList();
            var guiStyleActive = UIDesignHelpers.ButtonActive();
            for (int i = 0; i < amountOfNumbers; i++)
            {
                switch (amountOfNumbers)
                {
                    case 1:
                        if (GUI.Button(new Rect(50, 400, 30, 30), "1", UIDesignHelpers.BackGround(ColorsUIModel.Grey, Color.white)))
                        {
                            itemRecord.OnePressed = true; itemRecord.TwoPressed = false;
                            itemRecord.ThreePressed = false; itemRecord.FourPressed = false;
                        }
                        break;
                    case 2:
                        DrawButtons(itemRecord, guiStyleActive, 2);
                        break;
                    case 3:
                        DrawButtons(itemRecord, guiStyleActive, 3);
                        break;
                    case 4:
                        DrawButtons(itemRecord, guiStyleActive, 4);
                        break;
                    default:
                        break;
                }
            }
            PrintButtons(itemRecord, action);
        }

        private static void DrawButtons(ListViewNumbersModel itemRecord, GUIStyle guiStyleActive, int buttonCount)
        {
            // Convert pressed states into an array for iteration
            bool[] states = { itemRecord.OnePressed, itemRecord.TwoPressed, itemRecord.ThreePressed, itemRecord.FourPressed };

            // Layout parameters
            float startX = 50f;
            float y = 400f;
            float width = 30f;
            float height = 30f;
            float spacing = 50f;

            for (int i = 0; i < buttonCount; i++)
            {
                // Determine which style is active
                GUIStyle style = states[i] ? guiStyleActive : UIDesignHelpers.BackGround(ColorsUIModel.Grey, Color.white);

                if (GUI.Button(new Rect(startX + i * spacing, y, width, height), (i + 1).ToString(), style))
                {
                    // Update pressed states
                    for (int j = 0; j < states.Length; j++)
                    {
                        states[j] = (j == i);
                    }
                }
            }

            // Apply updated states back to itemRecord
            itemRecord.OnePressed = states[0];
            itemRecord.TwoPressed = states[1];
            itemRecord.ThreePressed = states[2];
            itemRecord.FourPressed = states[3];
        }

        private void PrintButtons(ListViewNumbersModel itemRecord, Action<(K, V)> action)
        {
            int countPerBatch = 6;
            int[] horizontalPositions = { 10, 150, 290, 430 };
            int baseVertical = 100;
            int verticalSpacing = 50;

            int startSkip = itemRecord.OnePressed ? 0 :
                            itemRecord.TwoPressed ? 24 :
                            itemRecord.ThreePressed ? 48 : 72;

            for (int col = 0; col < horizontalPositions.Length; col++)
            {
                int skip = startSkip + col * countPerBatch;
                PlaceButtons(ItemList, horizontalPositions[col] + 20, baseVertical, skip, countPerBatch, verticalSpacing, action);
            }
        }

        private void PlaceButtons(List<(K, V)> itemList, int horizontal, int startVertical, int skip, int take, int verticalSpacing, Action<(K, V)> action)
        {
            int verticalPosition = startVertical;

            foreach (var item in itemList.Skip(skip).Take(take))
            {
                var propertyName = item.Item2.GetType().GetProperty("name").GetValue(item.Item2)?.ToString();
                propertyName = StringHelpers.RemovePrefix(propertyName);
                if (GUI.Button(new Rect(horizontal, verticalPosition, 135, 30),
                    $"{propertyName}", UIDesignHelpers.BackGround(ColorsUIModel.Grey, Color.white)))
                {
                    action?.Invoke(item);
                }
                verticalPosition += verticalSpacing;
            }
        }
    }
}
