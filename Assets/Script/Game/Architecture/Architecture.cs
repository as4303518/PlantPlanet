using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.Expansion;
using System.Threading;
using UnityEngine.UI;

namespace PlantPlanet.Game
{

    public abstract class Architecture<T> : Architecture,IArchitecture  where T :struct, IArchitectureFunc
    {
        protected T mFunc;

        public virtual async UniTask Init(T t) 
        {
            mFunc = t;
            kind = mFunc.mKind;
            await LoadMainRenderer();
            await OnBuildArchitectureTween();
        }

    }

    public abstract class Architecture : PoolObject, IArchitecture
    {
        //生產或合成所產生的物件(還未放倉庫，留在建築的，後面如果有角色要去拿，會提前先對該建築做判斷，沒材料的角色會原地等待材料)

        /// <summary>
        /// 主視覺
        /// (根據不同等級1,4,7,10有不同的主視覺)
        /// </summary>
        [SerializeField]
        private SpriteRenderer mainSprRender;
        /// <summary>
        /// 建築的主按鈕
        /// </summary>
        [SerializeField]
        protected CustomButton archBtn;
        /// <summary>
        /// 個別建築的種類
        /// </summary>
        protected ArchitectureKind kind = ArchitectureKind.None;
        public ArchitectureKind Kind { get { return kind; } }

        protected uint level = 0;
        public uint Level { get { return level; } }

        #region token 
        /// <summary>
        /// tween動畫紀錄
        /// </summary>
        protected CancellationTokenSource tweenToken;
        #endregion

        /// <summary>
        /// 加載建築主視覺
        /// </summary>
        protected async UniTask LoadMainRenderer()
        {
            Sprite tarSpr = null;
            await kind.GetArchitectureSpr(res => tarSpr = res);
            mainSprRender.sprite=tarSpr;
            var btnImg = archBtn.GetComponent<Image>();
            btnImg.sprite = tarSpr;
            btnImg.SetNativeSize();
        }

        public virtual void OnDestoryArchitecture()
        {
            Debug.Log("Not Destory Function");
        }
        public virtual void OnClickArchitecture()
        {
            Debug.Log("Not On Click Function");
        }
        protected void StopTween()
        {
            tweenToken.Cancel();
        }
        /// <summary>
        /// 建立建築時的tween
        /// </summary>
        /// <param name="_token"></param>
        /// <returns></returns>
        public virtual async UniTask OnBuildArchitectureTween()
        {
            Debug.Log("進入建築tween");
            tweenToken = new CancellationTokenSource();
            transform.tScale(Vector3.one).Forget();
            await mainSprRender.tSpriteForWhiteFade(token:tweenToken);
        }
        /// <summary>
        /// 摧毀建築時的tween
        /// </summary>
        /// <param name="_token"></param>
        /// <returns></returns>
        public virtual async UniTask OnDestoryArchitectureTween()
        {
            Debug.Log("進入建築tween out");
            tweenToken = new CancellationTokenSource();
            transform.tScale(Vector3.zero).Forget();
            await mainSprRender.tSpriteForWhiteFade(token:tweenToken);
        }

    }




}//-------namespace 