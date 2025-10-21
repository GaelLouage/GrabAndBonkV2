using GrabAndBonkV2.Constants;
using GrabAndBonkV2.Models;
using Il2CppSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using static Il2CppSystem.Guid;

namespace GrabAndBonkV2.Helpers
{
    public class UIDesignHelpers
    {
        public static GUIStyle BackGround(Color backgroundColor, Color foreGroundColor)
        {
            GUIStyle style = new GUIStyle(GUI.skin.box);

            // Create a solid texture for the background
            Texture2D texture = new Texture2D(1, 1);
            texture.SetPixel(0, 0, backgroundColor);
            texture.Apply();

            style.normal.background = texture;
            // Center the text
            style.normal.textColor = foreGroundColor;
            style.alignment = TextAnchor.MiddleCenter;

            return style;
        }

        public static GUIStyle ButtonActive()
        {
            return UIDesignHelpers.BackGround(ColorsUIModel.Grey, Color.yellow);
        }
    }
}
