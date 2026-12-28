using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace PlantPlanet.Level
{
    /// <summary>
    /// 關卡彈窗與底部面板共用的 DOTween 顯示／隱藏與外部點擊關閉輔助工具
    /// </summary>
    public static class LevelModalTween
    {
        private const float ModalShowDuration = 0.24f;
        private const float ModalHideDuration = 0.16f;
        private const float SheetShowDuration = 0.24f;
        private const float SheetHideDuration = 0.18f;

        /// <summary>為全螢幕遮罩掛上無視覺過渡的點擊偵測，點擊彈窗外部時執行回呼。</summary>
        public static void AttachOutsideClick(GameObject backdrop, Func<bool> canClose, Action onDismiss)
        {
            if (backdrop == null) return;
            var btn = backdrop.GetComponent<Button>();
            if (btn == null) btn = backdrop.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
            btn.onClick.AddListener(() =>
            {
                if (canClose == null || canClose())
                {
                    if (onDismiss != null) onDismiss();
                }
            });
        }

        /// <summary>使用 DOTween 彈出顯示中央彈窗。</summary>
        public static void ShowModal(GameObject overlay, CanvasGroup cg, RectTransform card)
        {
            if (overlay == null) return;
            Kill(cg, card);

            overlay.SetActive(true);
            if (cg != null)
            {
                cg.alpha = 0f;
                cg.interactable = true;
                cg.blocksRaycasts = true;
                cg.DOFade(1f, 0.2f).SetEase(Ease.OutQuad).SetUpdate(true);
            }
            if (card != null)
            {
                card.localScale = Vector3.one * 0.86f;
                card.DOScale(Vector3.one, ModalShowDuration).SetEase(Ease.OutBack).SetUpdate(true);
            }
        }

        /// <summary>使用 DOTween 縮小並淡出關閉中央彈窗。</summary>
        public static void HideModal(GameObject overlay, CanvasGroup cg, RectTransform card, bool immediate = false)
        {
            if (overlay == null) return;
            Kill(cg, card);

            if (immediate || !overlay.activeSelf)
            {
                if (cg != null)
                {
                    cg.alpha = 1f;
                    cg.interactable = true;
                    cg.blocksRaycasts = true;
                }
                if (card != null) card.localScale = Vector3.one;
                overlay.SetActive(false);
                return;
            }

            if (cg != null)
            {
                cg.interactable = false;
                cg.blocksRaycasts = false;
                cg.DOFade(0f, ModalHideDuration).SetEase(Ease.InQuad).SetUpdate(true).OnComplete(() =>
                {
                    if (overlay != null) overlay.SetActive(false);
                });
            }
            else
            {
                overlay.SetActive(false);
            }

            if (card != null)
            {
                card.DOScale(Vector3.one * 0.88f, ModalHideDuration).SetEase(Ease.InBack).SetUpdate(true);
            }
        }

        /// <summary>使用 DOTween 由底部滑入顯示面板。</summary>
        public static void ShowBottomSheet(GameObject panel, RectTransform rect, CanvasGroup cg, bool wasVisible, float shownY = 10f, float hiddenY = -380f)
        {
            if (panel == null || rect == null) return;
            Kill(cg, rect);

            panel.SetActive(true);
            if (cg != null)
            {
                cg.interactable = true;
                cg.blocksRaycasts = true;
            }

            if (!wasVisible)
            {
                rect.anchoredPosition = new Vector2(0f, hiddenY);
                if (cg != null) cg.alpha = 0f;
            }

            rect.DOAnchorPosY(shownY, SheetShowDuration).SetEase(Ease.OutCubic).SetUpdate(true);
            if (cg != null)
                cg.DOFade(1f, 0.2f).SetEase(Ease.OutQuad).SetUpdate(true);
        }

        /// <summary>使用 DOTween 向下滑出並淡出隱藏面板。</summary>
        public static void HideBottomSheet(GameObject panel, RectTransform rect, CanvasGroup cg, Func<bool> isStillHidden, bool immediate = false, float shownY = 10f, float hiddenY = -380f)
        {
            if (panel == null) return;
            Kill(cg, rect);

            if (immediate || !panel.activeSelf)
            {
                if (rect != null) rect.anchoredPosition = new Vector2(0f, shownY);
                if (cg != null)
                {
                    cg.alpha = 1f;
                    cg.interactable = true;
                    cg.blocksRaycasts = true;
                }
                panel.SetActive(false);
                return;
            }

            if (cg != null)
            {
                cg.interactable = false;
                cg.blocksRaycasts = false;
                cg.DOFade(0f, SheetHideDuration).SetEase(Ease.InQuad).SetUpdate(true);
            }

            if (rect != null)
            {
                rect.DOAnchorPosY(hiddenY, SheetHideDuration).SetEase(Ease.InCubic).SetUpdate(true).OnComplete(() =>
                {
                    if ((isStillHidden == null || isStillHidden()) && panel != null)
                        panel.SetActive(false);
                });
            }
            else
            {
                panel.SetActive(false);
            }
        }

        /// <summary>安全清除目標上的進行中 Tween。</summary>
        public static void Kill(CanvasGroup cg, RectTransform rect)
        {
            if (cg != null) cg.DOKill();
            if (rect != null) rect.DOKill();
        }
    }
}
