using DG.Tweening;
using UnityEngine;

namespace PlantPlanet.Level
{
    /// <summary>
    /// 關卡星球建築 DOTween 動畫輔助：
    /// 參考 Architecture.OnBuildArchitectureTween，提供建造與升級時的拉高彈性縮放與反白閃光淡出
    /// </summary>
    public static class PlanetBuildingAnimator
    {
        public const float BaseBuildingScale = 0.95f;
        private static Material flashMaterial;

        /// <summary>建立掛載於建築物件下的反白閃光覆蓋層。</summary>
        public static SpriteRenderer CreateFlashOverlay(Transform buildingTransform, int sortingOrder = 5)
        {
            var flashGo = new GameObject("BuildFlash");
            flashGo.transform.SetParent(buildingTransform, false);
            flashGo.transform.localPosition = new Vector3(0f, 0f, -0.01f);
            var flashSr = flashGo.AddComponent<SpriteRenderer>();
            var mat = GetFlashMaterial();
            if (mat != null) flashSr.sharedMaterial = mat;
            flashSr.sortingOrder = sortingOrder;
            flashSr.color = new Color(1f, 1f, 1f, 0f);
            flashSr.enabled = false;
            return flashSr;
        }

        /// <summary>播放建築彈出縮放（0 → (1, 1.4, 1) → OutElastic 1）與可選反白閃光。</summary>
        public static Sequence PlayBuildPop(SpriteRenderer buildingSr, SpriteRenderer flashSr, Sequence previousSeq, bool withFlash)
        {
            Kill(buildingSr, flashSr, previousSeq);
            if (buildingSr == null) return null;

            Transform t = buildingSr.transform;
            Vector3 baseScale = Vector3.one * BaseBuildingScale;
            Vector3 stretchScale = new Vector3(baseScale.x, baseScale.y * 1.4f, 1f);
            t.localScale = Vector3.zero;

            var seq = DOTween.Sequence().SetUpdate(true);
            seq.Append(t.DOScale(stretchScale, 0.4f).SetEase(Ease.OutQuad));
            seq.Append(t.DOScale(baseScale, 0.75f).SetEase(Ease.OutElastic));

            if (withFlash && flashSr != null && buildingSr.sprite != null)
            {
                flashSr.sprite = buildingSr.sprite;
                flashSr.color = new Color(1f, 1f, 1f, 0.85f);
                flashSr.enabled = true;
                flashSr.DOFade(0f, 0.75f).SetEase(Ease.OutQuad).SetUpdate(true).OnComplete(() =>
                {
                    if (flashSr != null) flashSr.enabled = false;
                });
            }

            return seq;
        }

        /// <summary>安全停止建築與閃光上的進行中 Tween。</summary>
        public static void Kill(SpriteRenderer buildingSr, SpriteRenderer flashSr, Sequence seq)
        {
            if (seq != null) seq.Kill();
            if (buildingSr != null) buildingSr.transform.DOKill();
            if (flashSr != null)
            {
                flashSr.DOKill();
                flashSr.enabled = false;
            }
        }

        private static Material GetFlashMaterial()
        {
            if (flashMaterial != null) return flashMaterial;
            Shader shader = Shader.Find("GUI/Text Shader");
            if (shader == null) return null;
            flashMaterial = new Material(shader);
            return flashMaterial;
        }
    }
}
