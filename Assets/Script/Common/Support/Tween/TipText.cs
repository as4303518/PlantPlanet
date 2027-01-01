using Common.Support;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Threading;
using TMPro;
using UnityEngine;


namespace PlantPlanet.Common
{

    /// <summary>
    /// 提示視窗
    /// </summary>
    public class TipText : PoolObject
    {
        /// <summary>
        /// 顯示文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI displayText;

        private TipTextFunc mFunc;
        private CancellationTokenSource lifeToken;
        public  void  Init(TipTextFunc _func) 
        {
            Format();
             mFunc = _func;
              UpdateUI();
             gameObject.SetActive(true);
        }

        private void  UpdateUI() 
        {
            displayText.text = mFunc.displayStr;
            //if(mFunc.tipStyle!= TipStyle.None)Invoke(mFunc.tipStyle.ToString(),0);
            if (mFunc.tipStyle != TipStyle.None) SetStyle();
            if(mFunc.distance>0) TweenMoveUI().Forget();
            if(mFunc.whetherToScale)  TweenScaleUI().Forget();
            lifeToken = new CancellationTokenSource();
            WaitAndReturnAsync(mFunc.duration > 1 ? mFunc.duration : 1, lifeToken.Token).Forget();
        }

        private async UniTaskVoid WaitAndReturnAsync(float duration, CancellationToken token)
        {
            bool canceled = await UniTask.WaitForSeconds(duration, cancellationToken: token).SuppressCancellationThrow();
            if (!canceled && this != null && !IsInPool)
            {
                this.ReturnToPool();
            }
        }
        /// <summary>
        /// 設定設定style
        /// </summary>
        private void SetStyle()
        {
            switch (mFunc.tipStyle) 
            {
                case TipStyle.StyleClass:
                    StyleClass();
                    break;
            }
        }
        /// <summary>
        /// 動畫執行關鍵
        /// </summary>
        private Tween moveToken = null;
        private async UniTask TweenMoveUI()
        {
            Debug.Log("有執行位移?");
            Vector3 vec3 = new Vector3(0,0,0);
            switch (mFunc.direction)
            {
                case Direction.Left:
                    vec3.x = -mFunc.distance;
                    break;
                case Direction.Right:
                    vec3.x = mFunc.distance;
                    break;
                case Direction.Up:
                    vec3.y = mFunc.distance;
                    break;
                case Direction.Down:
                    vec3.y = -mFunc.distance;
                    break;
            }
            moveToken?.Kill();
            moveToken = displayText.GetComponent<RectTransform>()
            .DOLocalMove(vec3, mFunc.duration).SetEase(mFunc.ease);
            await moveToken.AsyncWaitForCompletion();

           // await displayText.GetComponent<RectTransform>().DOMove(vec3, mFunc.duration).AsyncWaitForCompletion();
        }
        /// <summary>
        /// 動畫執行關鍵
        /// </summary>
        private Tween scaleToken = null;
        /// <summary>
        /// 執行縮放
        /// </summary>
        /// <returns></returns>
        private async UniTask TweenScaleUI()
        {
            displayText.transform.localScale = Vector3.zero;
            scaleToken?.Kill();
            scaleToken = displayText.transform.DOScale(Vector3.one, 0.5f).SetEase(mFunc.ease);
            await scaleToken.AsyncWaitForCompletion();
        }

        /// <summary>
        /// 經典的特效效果 原地縮放
        /// </summary>
        private void StyleClass()
        {
            mFunc.whetherToScale = true;
            mFunc.ease = Ease.OutElastic;
            mFunc.duration = 1;
        }

        /// <summary>
        /// 歸還物件池時清理計時器與動畫
        /// </summary>
        protected override void Dispose()
        {
            Format();
        }
        /// <summary>
        /// 格式化
        /// </summary>
        public void Format()
        {
            if (lifeToken != null)
            {
                lifeToken.Cancel();
                lifeToken.Dispose();
                lifeToken = null;
            }
            moveToken?.Kill();
            moveToken = null;
            scaleToken?.Kill();
            scaleToken = null;
            displayText.transform.localScale = Vector3.one;
            displayText.transform.localPosition = Vector3.zero;
        }

        /// <summary>
        /// 釋放
        /// </summary>
        /// <returns></returns>
        public override async UniTask Release()
        {
            Destroy(gameObject);
            await UniTask.Yield();
        }

        public void OnDestroy()
        {
            Format();
        }

        public struct TipTextFunc 
        {
            /// <summary>
            ///  顯示文字
            /// </summary>
            public string displayStr ;
            /// <summary>
            ///  顯示方向
            /// </summary>
            public Direction direction ;
            /// <summary>
            /// 持續時間
            /// </summary>
            public float duration;
            /// <summary>
            /// 持續距離
            /// </summary>
            public float distance;
            /// <summary>
            /// 是否縮放
            /// </summary>
            public bool whetherToScale;
            /// <summary>
            /// doTween風格
            /// </summary>
            public Ease ease;
            /// <summary>
            /// 預設樣式
            /// </summary>
            public TipStyle tipStyle;

            public TipTextFunc(
                string _displayStr, float _duration=0.25f, float _distance=0, 
                bool _whetherToScale=false, Direction _direction= Direction.Center, 
                Ease _ease= Ease.Linear,TipStyle _tipStyle= TipStyle.None)
            {
                displayStr = _displayStr;
                direction = _direction;
                duration = _duration;
                distance = _distance;
                whetherToScale = _whetherToScale;
                ease = _ease;
                tipStyle = _tipStyle;
            }

        }
        /// <summary>
        ///  顯示方向
        /// </summary>
        public enum Direction
        {
            Up, 
            Down, 
            Left, 
            Right,
            Center
        }

        public enum TipStyle 
        {
            /// <summary>
            /// 無 
            /// </summary>
            None,
            /// <summary>
            /// 無位移只有原地縮放
            /// </summary>
            StyleClass,
            
        }



    }//-------------class
}//-----------namespace