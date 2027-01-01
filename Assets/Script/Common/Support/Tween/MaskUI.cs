 using Common.Support;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;


namespace Common.Support {

    public class MaskUI : PoolObject
    {

        /// <summary>
        /// 輪廓圖片
        /// </summary>
        [SerializeField]
        private Image contourImg;

        /// <summary>
        /// 遮罩圖片(通常全白)
        /// </summary>
        [SerializeField]
        private Image maskImg;

        private MaskUIFunc mFunc;
        private CancellationTokenSource fadeToken;

        public void Init(MaskUIFunc _func)
        {
            mFunc = _func;
            transform.SetParentAndInit(mFunc.img.transform);
            UpdateUI();
        }

        private void UpdateUI()
        {

            contourImg.sprite = mFunc.img.sprite;
            contourImg.preserveAspect = mFunc.img.preserveAspect;
            var tarRect=mFunc.img.GetComponent<RectTransform>();
            contourImg.GetComponent<RectTransform>().sizeDelta=tarRect.sizeDelta;
            maskImg.GetComponent<RectTransform>().sizeDelta = tarRect.sizeDelta;
            contourImg.raycastTarget = mFunc.switchRaycast;
            maskImg.raycastTarget=mFunc.switchRaycast;
            gameObject.SetActive(true);

            uint fadeVal = 0;//淡入淡出決定值
            if(mFunc.fadeOut)fadeVal = 1;

            CancelFadeToken();
            fadeToken = new CancellationTokenSource();
            maskImg.gameObject.SetUICanvasGroup(fadeVal);
            RunFadeAsync(1 - fadeVal, fadeToken.Token).Forget();
        }

        private async UniTaskVoid RunFadeAsync(float targetAlpha, CancellationToken token)
        {
            bool canceled = await maskImg.gameObject
                .eSetUICanvasGroup(targetAlpha, duration: mFunc.dur, token: token)
                .SuppressCancellationThrow();

            if (!canceled && this != null && !IsInPool)
            {
                this.ReturnToPool();
            }
        }

        private void CancelFadeToken()
        {
            if (fadeToken != null)
            {
                fadeToken.Cancel();
                fadeToken.Dispose();
                fadeToken = null;
            }
        }

        protected override void Dispose()
        {
            CancelFadeToken();
            if (maskImg != null && maskImg.TryGetComponent<CanvasGroup>(out var cg))
            {
                cg.DOKill();
            }
        }

        private void OnDestroy()
        {
            CancelFadeToken();
        }



        public struct MaskUIFunc 
        {
            /// <summary>
            /// 遮罩圖片
            /// </summary>
            public Image img;
            /// <summary>
            /// 持續時間
            /// </summary>
            public float dur;
            /// <summary>
            /// 是否可透過點擊
            /// </summary>
            public bool fadeOut;
            /// <summary>
            /// 是否可透過點擊
            /// </summary>
            public bool switchRaycast;


            public MaskUIFunc(Image _img, float _dur=1,bool _fadeOut=true, bool _switchRaycast=true) 
            {
                img = _img;
                dur = _dur;
                fadeOut = _fadeOut;
                switchRaycast = _switchRaycast;
            }

        }
}
}
