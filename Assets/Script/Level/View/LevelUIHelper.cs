using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PlantPlanet.Level
{
    /// <summary>
    /// uGUI 建立輔助工具，統一字型、九宮格與排版設定
    /// </summary>
    public static class LevelUIHelper
    {
        /// <summary>建立具有 RectTransform 的介面物件並設為指定物件的子物件。</summary>
        /// <param name="name">要建立的物件或資料顯示名稱。</param>
        /// <param name="parent">新物件的父容器，或要清除子物件的容器。</param>
        public static RectTransform CreateRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go.GetComponent<RectTransform>();
        }

        /// <summary>將矩形填滿父容器並套用四邊內距。</summary>
        /// <param name="rt">要調整錨點與內距的矩形。</param>
        /// <param name="left">矩形左邊的內距。</param>
        /// <param name="bottom">矩形底邊的內距。</param>
        /// <param name="right">矩形右邊的內距。</param>
        /// <param name="top">矩形頂邊的內距。</param>
        public static RectTransform Stretch(RectTransform rt, float left = 0, float bottom = 0, float right = 0, float top = 0)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
            return rt;
        }

        /// <summary>建立套用關卡皮膚圖片與配色的面板。</summary>
        /// <param name="name">要建立的物件或資料顯示名稱。</param>
        /// <param name="parent">新物件的父容器，或要清除子物件的容器。</param>
        /// <param name="skin">關卡介面使用的圖片、字型與配色。</param>
        /// <param name="tint">圖形的染色，未指定時使用預設值。</param>
        /// <param name="sliced">是否使用九宮格切片顯示圖片。</param>
        public static Image CreatePanel(string name, Transform parent, LevelUISkin skin, Color? tint = null, bool sliced = true)
        {
            var rt = CreateRect(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            if (skin != null && skin.panel != null)
            {
                img.sprite = skin.panel;
                if (sliced)
                {
                    img.type = Image.Type.Sliced;
                    img.pixelsPerUnitMultiplier = Mathf.Max(0.5f, skin.slicedPixelsPerUnit);
                }
            }
            img.color = tint ?? (skin != null ? skin.panelTint : new Color(0.96f, 0.93f, 0.85f, 1f));
            return img;
        }

        /// <summary>建立可指定顏色與九宮格圖片的圖形物件。</summary>
        /// <param name="name">要建立的物件或資料顯示名稱。</param>
        /// <param name="parent">新物件的父容器，或要清除子物件的容器。</param>
        /// <param name="color">圖形或文字使用的顏色。</param>
        /// <param name="sprite">要顯示的圖片，未指定時使用預設圖片。</param>
        /// <param name="ppu">九宮格圖片的像素縮放倍率。</param>
        public static Image CreateBox(string name, Transform parent, Color color, Sprite sprite = null, float ppu = 4f)
        {
            var rt = CreateRect(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            if (sprite != null)
            {
                img.sprite = sprite;
                img.type = Image.Type.Sliced;
                img.pixelsPerUnitMultiplier = ppu;
            }
            return img;
        }

        /// <summary>建立套用字型、對齊與換行設定的文字物件。</summary>
        /// <param name="name">要建立的物件或資料顯示名稱。</param>
        /// <param name="parent">新物件的父容器，或要清除子物件的容器。</param>
        /// <param name="skin">關卡介面使用的圖片、字型與配色。</param>
        /// <param name="text">要顯示的文字內容。</param>
        /// <param name="fontSize">文字的字型大小。</param>
        /// <param name="align">文字對齊方式。</param>
        /// <param name="color">圖形或文字使用的顏色。</param>
        /// <param name="wrap">是否允許文字自動換行。</param>
        public static TextMeshProUGUI CreateText(
            string name,
            Transform parent,
            LevelUISkin skin,
            string text,
            float fontSize = 22f,
            TextAlignmentOptions align = TextAlignmentOptions.MidlineLeft,
            Color? color = null,
            bool wrap = true)
        {
            var rt = CreateRect(name, parent);
            var tmp = rt.gameObject.AddComponent<TextMeshProUGUI>();
            if (skin != null && skin.font != null) tmp.font = skin.font;
            tmp.text = text ?? "";
            tmp.fontSize = fontSize;
            tmp.alignment = align;
            tmp.color = color ?? (skin != null ? skin.textDark : Color.black);
            tmp.textWrappingMode = wrap ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
            tmp.raycastTarget = false;
            return tmp;
        }

        /// <summary>建立含文字與點擊回呼的按鈕。</summary>
        /// <param name="name">要建立的物件或資料顯示名稱。</param>
        /// <param name="parent">新物件的父容器，或要清除子物件的容器。</param>
        /// <param name="skin">關卡介面使用的圖片、字型與配色。</param>
        /// <param name="label">按鈕上顯示的文字。</param>
        /// <param name="onClick">按鈕點擊時執行的動作。</param>
        /// <param name="sprite">要顯示的圖片，未指定時使用預設圖片。</param>
        /// <param name="tint">圖形的染色，未指定時使用預設值。</param>
        /// <param name="textColor">按鈕文字的顏色。</param>
        /// <param name="fontSize">文字的字型大小。</param>
        /// <param name="width">介面物件的偏好寬度。</param>
        /// <param name="height">介面物件的偏好高度。</param>
        public static Button CreateButton(
            string name,
            Transform parent,
            LevelUISkin skin,
            string label,
            Action onClick,
            Sprite sprite = null,
            Color? tint = null,
            Color? textColor = null,
            float fontSize = 20f,
            float width = 0f,
            float height = 44f)
        {
            var rt = CreateRect(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            var useSprite = sprite ?? (skin != null ? skin.buttonPrimary : null);
            if (useSprite != null)
            {
                img.sprite = useSprite;
                img.type = Image.Type.Sliced;
                img.pixelsPerUnitMultiplier = skin != null ? Mathf.Max(0.5f, skin.slicedPixelsPerUnit) : 4f;
            }
            img.color = tint ?? Color.white;

            var btn = rt.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            if (onClick != null) btn.onClick.AddListener(() => onClick());

            var le = rt.gameObject.AddComponent<LayoutElement>();
            if (width > 0f) le.preferredWidth = width;
            if (height > 0f) le.preferredHeight = height;

            var txt = CreateText("Label", rt, skin, label, fontSize, TextAlignmentOptions.Center, textColor ?? (skin != null ? skin.textLight : Color.white), false);
            Stretch(txt.rectTransform, 8, 4, 8, 4);
            return btn;
        }

        /// <summary>建立水平或垂直捲動區與對應的內容容器。</summary>
        /// <param name="name">要建立的物件或資料顯示名稱。</param>
        /// <param name="parent">新物件的父容器，或要清除子物件的容器。</param>
        /// <param name="vertical">是否使用垂直捲動，否則使用水平捲動。</param>
        public static (ScrollRect scroll, RectTransform content) CreateScrollView(string name, Transform parent, bool vertical = true)
        {
            var rt = CreateRect(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = new Color(0f, 0f, 0f, 0.04f);

            var scroll = rt.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal = !vertical;
            scroll.vertical = vertical;
            scroll.scrollSensitivity = 30f;

            var viewport = CreateRect("Viewport", rt);
            Stretch(viewport);
            var vpImg = viewport.gameObject.AddComponent<Image>();
            vpImg.color = Color.white;
            var mask = viewport.gameObject.AddComponent<Mask>();
            mask.showMaskGraphic = false;

            var content = CreateRect("Content", viewport);
            if (vertical)
            {
                content.anchorMin = new Vector2(0f, 1f);
                content.anchorMax = new Vector2(1f, 1f);
                content.pivot = new Vector2(0.5f, 1f);
                content.anchoredPosition = Vector2.zero;
                content.sizeDelta = Vector2.zero;
                var vlg = content.gameObject.AddComponent<VerticalLayoutGroup>();
                vlg.spacing = 10f;
                vlg.padding = new RectOffset(8, 8, 8, 8);
                vlg.childControlWidth = true;
                vlg.childControlHeight = true;
                vlg.childForceExpandWidth = true;
                vlg.childForceExpandHeight = false;
                var csf = content.gameObject.AddComponent<ContentSizeFitter>();
                csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            }
            else
            {
                content.anchorMin = new Vector2(0f, 0f);
                content.anchorMax = new Vector2(0f, 1f);
                content.pivot = new Vector2(0f, 0.5f);
                content.anchoredPosition = Vector2.zero;
                var hlg = content.gameObject.AddComponent<HorizontalLayoutGroup>();
                hlg.spacing = 10f;
                hlg.padding = new RectOffset(8, 8, 8, 8);
                hlg.childControlWidth = true;
                hlg.childControlHeight = true;
                hlg.childForceExpandWidth = false;
                hlg.childForceExpandHeight = true;
                var csf = content.gameObject.AddComponent<ContentSizeFitter>();
                csf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            }

            scroll.viewport = viewport;
            scroll.content = content;
            return (scroll, content);
        }

        /// <summary>銷毀指定容器下的所有子物件。</summary>
        /// <param name="parent">新物件的父容器，或要清除子物件的容器。</param>
        public static void ClearChildren(Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
                UnityEngine.Object.Destroy(parent.GetChild(i).gameObject);
        }

        /// <summary>將秒數格式化為分與秒的顯示文字。</summary>
        /// <param name="seconds">時間長度，單位為秒。</param>
        public static string FormatTime(float seconds)
        {
            int s = Mathf.Max(0, Mathf.FloorToInt(seconds));
            return string.Format("{0:00}:{1:00}", s / 60, s % 60);
        }
    }
}
