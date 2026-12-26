using System.Collections.Generic;
using PlantPlanet.Game;
using TMPro;
using UnityEngine;

namespace PlantPlanet.Level
{
    /// <summary>
    /// 關卡畫面使用的圖片、字型與配色
    /// </summary>
    [CreateAssetMenu(menuName = "PlantPlanet/Level/Level UI Skin", fileName = "LevelUISkin")]
    public class LevelUISkin : ScriptableObject
    {
        /// <summary>關卡介面使用的 TextMesh Pro 字型。</summary>
        [Header("字型")]
        public TMP_FontAsset font;

        /// <summary>一般面板的圖片。</summary>
        [Header("UI 圖片（九宮格）")]
        public Sprite panel;
        /// <summary>主要操作按鈕的圖片。</summary>
        public Sprite buttonPrimary;
        /// <summary>次要操作按鈕的圖片。</summary>
        public Sprite buttonSecondary;
        /// <summary>危險或破壞性操作按鈕的圖片。</summary>
        public Sprite buttonDanger;
        /// <summary>一般操作按鈕的圖片。</summary>
        public Sprite buttonNeutral;
        /// <summary>此顯示物件對應的土地。</summary>
        public Sprite slot;
        /// <summary>進度條背景圖片。</summary>
        public Sprite barBackground;
        /// <summary>進度條填滿部分的圖片。</summary>
        public Sprite barFill;
        /// <summary>九宮格圖片的像素縮放倍率。</summary>
        [Tooltip("九宮格圓角縮放（圖片邊框很大時調高）")]
        public float slicedPixelsPerUnit = 4f;

        /// <summary>依地形與土地角度配置的圖片清單。</summary>
        [Header("世界物件")]
        public List<TerrainSpriteEntry> terrainSprites = new List<TerrainSpriteEntry>();
        /// <summary>星球外框圖片。</summary>
        public Sprite planetOutline;
        /// <summary>工人本體使用的圖片。</summary>
        public Sprite workerSprite;
        /// <summary>施工期間使用的建築圖片。</summary>
        public Sprite constructionSprite;

        /// <summary>關卡畫面的背景顏色。</summary>
        [Header("配色")]
        public Color backgroundColor = new Color(0.47f, 0.76f, 0.73f);
        /// <summary>淺色背景上使用的文字顏色。</summary>
        public Color textDark = new Color(0.25f, 0.17f, 0.10f);
        /// <summary>深色背景上使用的文字顏色。</summary>
        public Color textLight = Color.white;
        /// <summary>成功或正向狀態使用的顏色。</summary>
        public Color positive = new Color(0.23f, 0.62f, 0.28f);
        /// <summary>失敗或負向狀態使用的顏色。</summary>
        public Color negative = new Color(0.85f, 0.25f, 0.2f);
        /// <summary>面板圖片的預設染色。</summary>
        public Color panelTint = Color.white;

        /// <summary>依地形與土地角度查找圖片，找不到相同角度時使用該地形的備用圖片。</summary>
        /// <param name="terrain">要判斷或顯示的地形種類。</param>
        /// <param name="radian">單塊土地的角度，單位為度。</param>
        public Sprite GetTerrainSprite(TerrainKind terrain, int radian)
        {
            Sprite fallback = null;
            foreach (var e in terrainSprites)
            {
                if (e.terrain != terrain) continue;
                if (e.radian == radian) return e.sprite;
                if (fallback == null) fallback = e.sprite;
            }
            return fallback;
        }
    }
}
