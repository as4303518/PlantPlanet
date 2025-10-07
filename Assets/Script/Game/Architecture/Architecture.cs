using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.Expansion;
using System.Threading;
using UnityEngine.UI;
using PlantPlanet.Common;
using System;
using DG.Tweening;
using Unity.VisualScripting;

namespace PlantPlanet.Game
{

    public abstract class Architecture<D,T> : Architecture<D> where D : ArchitectureData where T :IArchitectureFunc 
    {
        public T mFunc;


        public virtual async UniTask Init(D d,T t) 
        {
            mFunc = t;
            aData = d;
            await LoadMainRenderer();
            if (t.TweenIn)
            {
                await OnBuildArchitectureTween();
            }
        }
        /// <summary>
        /// 加載建築主視覺
        /// </summary>
        protected async UniTask LoadMainRenderer()
        {
            Sprite tarSpr = null;
            await aData.Kind.GetArchitectureSpr(res => tarSpr = res);
            mainSprRender.sprite = tarSpr;
            var btnImg = archBtn.GetComponent<Image>();
            btnImg.sprite = tarSpr;
            if(tarSpr!=null)
            btnImg.alphaHitTestMinimumThreshold = 0.2f;
           // btnImg.SetNativeSize();
        }

        public virtual void LevelUp() 
        {
            aData.Level  =(byte)(aData.Level  +1);
            Debug.Log("跑建築升級,升級到=>"+(aData.Level));
            //跳出升級特效
        }

        /// <summary>
        /// 查看升級條件
        /// </summary>
        /// <returns></returns>
        public ConsumeCondition GetLevelUpCondition()
        {
            byte level = aData.Level < (byte)10 ?  (byte)(aData.Level+1): (byte)10 ;

            return aData.Kind.GetArchitectureConsumeInfo(level);
        }
        /// <summary>
        /// 刪除建築
        /// </summary>
        public  void OnClickDestoryArchitecture(IllustrateTableName conditionTitleName = IllustrateTableName.CanYouConfirmDestoryArchitecture,Func<bool>condition=null)
        {
            IllustrateTableName content = IllustrateTableName.CanYouConfirmDestoryArchitecture;

            if (condition != null&&condition())
                    content = IllustrateTableName.CanYouConfirmDestoryArchitectureBeforeStoredIngredient;


            PopupManager.Instance.OpenConfirmPopup(
                new ConfirmPopup.ConfirmPopupFunc()
                {
                    title = UICodeName.DestoryArchitecturePopup,
                    content = content,
                    confirmCb = DestoryArchitecture
                }, true).Forget();

        }
        /// <summary>
        /// 刪除建築
        /// </summary>
        public override void DestoryArchitecture() 
        {
            mFunc.Land.RecycleArchitecture();
            PopupManager.Instance.CloseAllPopup().Forget();
        }


    }

    public abstract class Architecture<T> : Architecture  where T : ArchitectureData
    {

        public override ArchitectureKind Kind =>aData.Kind;

        public override byte Level => aData.Level;


        public  T aData;

    }

    public abstract class Architecture : PoolObject, IArchitecture 
    {
        //生產或合成所產生的物件(還未放倉庫，留在建築的，後面如果有角色要去拿，會提前先對該建築做判斷，沒材料的角色會原地等待材料)

        /// <summary>
        /// 主視覺
        /// (根據不同等級1,4,7,10有不同的主視覺)
        /// </summary>
        [SerializeField]
        protected SpriteRenderer mainSprRender;
        /// <summary>
        /// 建築的主按鈕
        /// </summary>
        [SerializeField]
        protected CustomButton archBtn;

        #region token 
        /// <summary>
        /// tween動畫紀錄
        /// </summary>
        protected CancellationTokenSource tweenToken;
        #endregion
        public abstract ArchitectureKind Kind {  get; }

        public abstract byte Level { get; }

        protected abstract void Dispose();


        /// <summary>
        /// 銷毀建築，需要開啟彈窗詢問
        /// </summary>
        public virtual void DestoryArchitecture()
        {
            //必須把材料搬空才行，有材料的話會連材料一起銷毀
            Debug.Log("Not On Click Destory");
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
            gameObject.SetActive(true);
            tweenToken = new CancellationTokenSource();
            //transform.tScale(Vector3.one).Forget();
            transform.localScale = Vector3.zero;
            transform.DOScale(new Vector3(1f, 1.4f, 1f), 0.5f).OnComplete(() =>
            {
                transform.tScale(Vector3.one, 0.8f, startScale: transform.localScale, token: tweenToken).Forget();
            }
            ).WithCancellation(tweenToken.Token).Forget();
            await mainSprRender.tMaskHighLight(token: tweenToken);
        }
        /// <summary>
        /// 摧毀建築時的tween
        /// </summary>
        /// <param name="_token"></param>
        /// <returns></returns>
        public virtual async UniTask OnDestoryArchitectureTween()
        {
            tweenToken = new CancellationTokenSource();
            var sp = this.Spawn(PoolObjectType.MaskObj);

            await sp.GetComponent<MaskObj>().Init(new MaskObj.MaskObjFunc()
            {
                style = MaskObj.MaskObjStyle.Dissolve,
                render = mainSprRender,
                dur = 0.3f,
                fadeOut = true,
                token = tweenToken
            });

            transform.tScale(Vector3.zero).Forget();
        }

    }


    public abstract class ArchitectureData : IArchitectureData 
    {

        /// <summary>
        /// 個別建築種類
        /// </summary>
        public PieceLand.PieceLandData LandData { get { return landData; } set { landData = value; } }
        /// <summary>
        /// 建築的類型
        /// </summary>
        protected PieceLand.PieceLandData landData;


        /// <summary>
        /// 個別建築種類
        /// </summary>
        public ArchitectureKind Kind { get { return kind; } set { kind = value; } }
        /// <summary>
        /// 建築的類型
        /// </summary>
        protected ArchitectureKind kind;

        /// <summary>
        /// 個別建築種類
        /// </summary>
        public byte Level { get { return level; } set { level = value; } }
        /// <summary>
        /// 等級
        /// </summary>
        protected  byte level=0;

    }


    public interface IArchitectureData 
    {
        public PieceLand.PieceLandData LandData { get; set; }

        /// <summary>
        /// 個別建築種類
        /// </summary>
        public ArchitectureKind Kind { get; set; }

        /// <summary>
        /// 個別建築種類
        /// </summary>
        public byte Level { get; set; }

        
    };

}//-------namespace 