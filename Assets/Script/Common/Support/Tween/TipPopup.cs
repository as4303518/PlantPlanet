using Common.Support;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


namespace PlantPlanet.Common
{

    /// <summary>
    /// 提示視窗
    /// </summary>
    public class TipPopup :BasePopup
    {
        /// <summary>
        /// 整個物件的群組
        /// </summary>
        [SerializeField]
        private RectTransform root;

        /// <summary>
        /// 顯示文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI displayText;
        /// <summary>
        /// 右箭頭
        /// </summary>
        [SerializeField]
        private RectTransform rightArrowRect;
        /// <summary>
        /// 左箭頭
        /// </summary>
        [SerializeField]
        private RectTransform leftArrowRect;
        /// <summary>
        /// 背景
        /// </summary>
        [SerializeField]
        private RectTransform backgroundRect;
        /// <summary>
        /// 邊框的圖片遮罩
        /// </summary>
        [SerializeField]
        private Image frameFill;

        private TipPopupFunc mFunc;
        public async UniTask Init(TipPopupFunc _func)
        {
            Dispose();
            mFunc = _func;
             await UpdateUI();
        }

        private async UniTask UpdateUI()
        {

            displayText.text = mFunc.displayStr;
            SettingInitPosition();
            gameObject.SetActive(true);
            await UniTask.Yield();

        }
        /// <summary>
        /// 設定初始化位置
        /// </summary>
        private void SettingInitPosition()
        {
            switch (mFunc.direction)
            {
                case Direction.Top:
                    root.anchoredPosition = new Vector2(0f, 700f);
                    break;
                case Direction.Mid:
                    root.anchoredPosition = new Vector2(0f, 0f);
                    break;
            }


            rightArrowRect.anchoredPosition = new Vector2(-1300, -90);
            leftArrowRect.anchoredPosition = new Vector2(1300, 75);
            backgroundRect.anchoredPosition = new Vector2(0, -200);
            frameFill.fillAmount = 0;
            displayText.gameObject.SetUICanvasGroup(0);
            backgroundRect.gameObject.SetUICanvasGroup(0);
            root.gameObject.SetUICanvasGroup(1);
            gameObject.SetUICanvasGroup(1);

        }

        /// <summary>
        /// 提示tween動畫執行
        /// </summary>
        private CancellationTokenSource aniToken = null;

        public async override UniTask TweenIn(Action cb = null)
        {
            aniToken = new CancellationTokenSource();
            List<UniTask> list = new List<UniTask>();
            list.Add(DOTween.Sequence()
                .Append(rightArrowRect.DOAnchorPosX(0, 0.3f))
                .Append(rightArrowRect.DOAnchorPosX(360, mFunc.duration))
                .Append(rightArrowRect.DOAnchorPosX(1000, 0.3f))
                .WithCancellation(aniToken.Token));
            list.Add(DOTween.Sequence()
                .Append(leftArrowRect.DOAnchorPosX(0, 0.3f))
                .Append(leftArrowRect.DOAnchorPosX(-360, mFunc.duration))
                .Append(leftArrowRect.DOAnchorPosX(-1000, 0.3f))
                .WithCancellation(aniToken.Token));

            list.Add(backgroundRect.DOAnchorPosY(0, 0.3f).WithCancellation(aniToken.Token));
            list.Add(backgroundRect.gameObject.eSetUICanvasGroup(1,token:aniToken.Token));
            list.Add(displayText.gameObject.eSetUICanvasGroup(1, delay: 0.3f, token: aniToken.Token));

            list.Add(frameFill.DOFillAmount(1, 0.3f).WithCancellation(aniToken.Token));

            list.Add(root.gameObject.eSetUICanvasGroup(0, delay: mFunc.duration + 0.3f, duration: 0.4f, token: aniToken.Token));

            await UniTask.WhenAll(list);
            await OnClickCloseBtn();
        }
        public async override UniTask TweenOut(Action cb = null) 
        {
            await UniTask.Yield();
        }



        /// <summary>
        /// 格式化
        /// </summary>
        protected override void Dispose()
        {
            aniToken?.Cancel();
            aniToken = null;
            displayText.transform.localScale = Vector3.one;
            displayText.transform.localPosition = Vector3.zero;
            gameObject.SetActive(false);
        }

        public void OnDestroy()
        {
            Dispose();
        }

        public struct TipPopupFunc
        {
            /// <summary>
            ///  顯示文字
            /// </summary>
            public string displayStr;
            /// <summary>
            ///  顯示方向
            /// </summary>
            public Direction direction;
            /// <summary>
            /// 持續時間
            /// </summary>
            public float duration;
            /// <summary>
            /// doTween風格
            /// </summary>
            public Ease ease;


            public TipPopupFunc(
                string _displayStr, float _duration = 0.25f, Direction _direction = Direction.None,
                Ease _ease = Ease.Linear)
            {
                displayStr = _displayStr;
                direction = _direction;
                duration = _duration;
                ease = _ease;
            }

        }
        /// <summary>
        ///  顯示方向
        /// </summary>
        public enum Direction
        {
            None,
            /// <summary>
            ///  root y700
            /// </summary>
            Top,
            /// <summary>
            /// root y 0
            /// </summary>
            Mid,
            Bottom
        }



    }//-------------class
}//-----------namespace