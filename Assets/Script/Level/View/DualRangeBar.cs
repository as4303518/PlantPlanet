using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PlantPlanet.Level
{
    /// <summary>
    /// 雙端拉條（Range Bar）：左端設定「開始進食門檻」、右端設定「吃飽目標」，並強制左端不高於右端
    /// </summary>
    public class DualRangeBar : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        private enum ActiveHandle
        {
            None,
            Left,
            Right,
        }

        private RectTransform trackRect;
        private RectTransform fillRect;
        private RectTransform leftHandleRect;
        private RectTransform rightHandleRect;

        private float minLimit;
        private float maxLimit = 100f;
        private float step = 1f;
        private float leftValue = 25f;
        private float rightValue = 75f;
        private ActiveHandle activeHandle = ActiveHandle.None;

        /// <summary>目前左端數值（開始進食門檻）。</summary>
        public float LeftValue => leftValue;
        /// <summary>目前右端數值（吃飽目標）。</summary>
        public float RightValue => rightValue;

        /// <summary>當使用者拖曳或點擊改變區間時觸發，參數依序為（左端值、右端值）。</summary>
        public event Action<float, float> OnRangeChanged;

        /// <summary>在指定父容器下建立一個雙端拉條。</summary>
        public static DualRangeBar Create(
            string name,
            Transform parent,
            LevelUISkin skin,
            float minLimit = 0f,
            float maxLimit = 100f,
            float step = 1f,
            float height = 38f)
        {
            var rt = LevelUIHelper.CreateRect(name, parent);
            var hitImg = rt.gameObject.AddComponent<Image>();
            hitImg.color = new Color(0f, 0f, 0f, 0f);
            hitImg.raycastTarget = true;

            var le = rt.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.flexibleHeight = 0f;
            le.flexibleWidth = 1f;

            // 背景軌道
            var trackRt = LevelUIHelper.CreateRect("Track", rt);
            trackRt.anchorMin = new Vector2(0f, 0.5f);
            trackRt.anchorMax = new Vector2(1f, 0.5f);
            trackRt.pivot = new Vector2(0.5f, 0.5f);
            trackRt.offsetMin = new Vector2(14f, -6f);
            trackRt.offsetMax = new Vector2(-14f, 6f);
            var trackImg = trackRt.gameObject.AddComponent<Image>();
            trackImg.raycastTarget = false;
            if (skin != null && skin.barBackground != null)
            {
                trackImg.sprite = skin.barBackground;
                trackImg.type = Image.Type.Sliced;
                trackImg.pixelsPerUnitMultiplier = Mathf.Max(0.5f, skin.slicedPixelsPerUnit);
                trackImg.color = new Color(0.82f, 0.78f, 0.70f, 1f);
            }
            else
            {
                trackImg.color = new Color(0.75f, 0.72f, 0.65f, 1f);
            }

            // 中間區間填色條
            var fillRt = LevelUIHelper.CreateRect("RangeFill", trackRt);
            fillRt.anchorMin = new Vector2(0.25f, 0f);
            fillRt.anchorMax = new Vector2(0.75f, 1f);
            fillRt.offsetMin = Vector2.zero;
            fillRt.offsetMax = Vector2.zero;
            var fillImg = fillRt.gameObject.AddComponent<Image>();
            fillImg.raycastTarget = false;
            if (skin != null && skin.barFill != null)
            {
                fillImg.sprite = skin.barFill;
                fillImg.type = Image.Type.Sliced;
                fillImg.pixelsPerUnitMultiplier = Mathf.Max(0.5f, skin.slicedPixelsPerUnit);
            }
            fillImg.color = skin != null ? skin.positive : new Color(0.25f, 0.65f, 0.30f, 1f);

            // 左端拉條（開始進食）
            var leftRt = CreateHandle("LeftHandle", trackRt, skin, new Color(0.92f, 0.54f, 0.16f, 1f));
            // 右端拉條（吃飽目標）
            var rightRt = CreateHandle("RightHandle", trackRt, skin, skin != null ? skin.positive : new Color(0.23f, 0.62f, 0.28f, 1f));

            var bar = rt.gameObject.AddComponent<DualRangeBar>();
            bar.trackRect = trackRt;
            bar.fillRect = fillRt;
            bar.leftHandleRect = leftRt;
            bar.rightHandleRect = rightRt;
            bar.minLimit = minLimit;
            bar.maxLimit = Mathf.Max(minLimit + 1f, maxLimit);
            bar.step = Mathf.Max(0.01f, step);
            bar.SetValuesWithoutNotify(minLimit + (maxLimit - minLimit) * 0.25f, minLimit + (maxLimit - minLimit) * 0.75f);
            return bar;
        }

        private static RectTransform CreateHandle(string name, Transform parent, LevelUISkin skin, Color color)
        {
            var rt = LevelUIHelper.CreateRect(name, parent);
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(22f, 28f);

            var img = rt.gameObject.AddComponent<Image>();
            img.raycastTarget = false;
            if (skin != null && skin.buttonNeutral != null)
            {
                img.sprite = skin.buttonNeutral;
                img.type = Image.Type.Sliced;
                img.pixelsPerUnitMultiplier = Mathf.Max(0.5f, skin.slicedPixelsPerUnit);
            }
            img.color = color;
            return rt;
        }

        /// <summary>設定左右門檻值並更新視覺，不觸發事件。</summary>
        public void SetValuesWithoutNotify(float left, float right)
        {
            leftValue = Mathf.Clamp(left, minLimit, maxLimit);
            rightValue = Mathf.Clamp(right, leftValue, maxLimit);
            UpdateVisuals();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (trackRect == null) return;
            float value = PointerToValue(eventData);

            // 若左右重疊，往左點拉左端、往右點拉右端；否則選距離較近的一端
            if (Mathf.Approximately(leftValue, rightValue))
            {
                activeHandle = value < leftValue ? ActiveHandle.Left : ActiveHandle.Right;
            }
            else
            {
                float distLeft = Mathf.Abs(value - leftValue);
                float distRight = Mathf.Abs(value - rightValue);
                activeHandle = distLeft <= distRight ? ActiveHandle.Left : ActiveHandle.Right;
            }

            ApplyPointerValue(value);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (activeHandle == ActiveHandle.None || trackRect == null) return;
            ApplyPointerValue(PointerToValue(eventData));
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            activeHandle = ActiveHandle.None;
        }

        private float PointerToValue(PointerEventData eventData)
        {
            Vector2 localPoint;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                trackRect, eventData.position, eventData.pressEventCamera, out localPoint);
            float t = Mathf.InverseLerp(trackRect.rect.xMin, trackRect.rect.xMax, localPoint.x);
            float raw = Mathf.Lerp(minLimit, maxLimit, Mathf.Clamp01(t));
            return Mathf.Round(raw / step) * step;
        }

        private void ApplyPointerValue(float value)
        {
            float nextLeft = leftValue;
            float nextRight = rightValue;

            if (activeHandle == ActiveHandle.Left)
            {
                nextLeft = Mathf.Clamp(value, minLimit, rightValue);
            }
            else if (activeHandle == ActiveHandle.Right)
            {
                nextRight = Mathf.Clamp(value, leftValue, maxLimit);
            }

            if (Mathf.Approximately(nextLeft, leftValue) && Mathf.Approximately(nextRight, rightValue))
                return;

            leftValue = nextLeft;
            rightValue = nextRight;
            UpdateVisuals();

            if (OnRangeChanged != null)
                OnRangeChanged(leftValue, rightValue);
        }

        private void UpdateVisuals()
        {
            if (fillRect == null || leftHandleRect == null || rightHandleRect == null) return;

            float span = Mathf.Max(0.0001f, maxLimit - minLimit);
            float leftNorm = Mathf.Clamp01((leftValue - minLimit) / span);
            float rightNorm = Mathf.Clamp01((rightValue - minLimit) / span);

            fillRect.anchorMin = new Vector2(leftNorm, 0f);
            fillRect.anchorMax = new Vector2(rightNorm, 1f);
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;

            leftHandleRect.anchorMin = new Vector2(leftNorm, 0.5f);
            leftHandleRect.anchorMax = new Vector2(leftNorm, 0.5f);
            leftHandleRect.anchoredPosition = Vector2.zero;

            rightHandleRect.anchorMin = new Vector2(rightNorm, 0.5f);
            rightHandleRect.anchorMax = new Vector2(rightNorm, 0.5f);
            rightHandleRect.anchoredPosition = Vector2.zero;
        }
    }
}
