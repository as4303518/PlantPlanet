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
using System.Linq;
using PlantPlanet.User;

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
            else
            {
                gameObject.SetActive(true);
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

        protected override void Dispose()
        {
            if (tweenToken != null)
            {
                tweenToken.Cancel();
                tweenToken.Dispose();
                tweenToken = null;
            }
            if (archBtn != null)
                archBtn.onClick.RemoveAllListeners();
        }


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
            tweenToken?.Cancel();
        }
        /// <summary>
        /// 建立建築時的tween
        /// </summary>
        /// <param name="_token"></param>
        /// <returns></returns>
        public virtual async UniTask OnBuildArchitectureTween()
        {
            gameObject.SetActive(true);
            tweenToken?.Cancel();
            tweenToken?.Dispose();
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
            tweenToken?.Cancel();
            tweenToken?.Dispose();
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
        public PieceLandData LandData { get { return landData; } set { landData = value; } }
        /// <summary>
        /// 建築的類型
        /// </summary>
        protected PieceLandData landData;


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
        public PieceLandData LandData { get; set; }

        /// <summary>
        /// 個別建築種類
        /// </summary>
        public ArchitectureKind Kind { get; set; }

        /// <summary>
        /// 個別建築種類
        /// </summary>
        public byte Level { get; set; }

        
    };

    /// <summary>
    /// 倉庫數據
    /// </summary>
    public abstract class InventoryArchitectureData :ArchitectureData
    {
        /// <summary>
        /// 倉庫系統
        /// </summary>
        public abstract Inventory Inventory { get; }

        public virtual Dictionary<IngredientKind, int> InventoryQuantity => Inventory.InventoryQuantity;
        /// <summary>
        /// 普通生產紀錄哪些人在甚麼崗位 ex: {2 4 4 }兩個人在排序4的崗位
        /// 農莊與農場 紀錄正在生產幾號商品 ex: 田地{2 4 4} 假如一個2是小麥，4是番茄，那就是一個小麥跟兩個番茄
        /// </summary>
        public List<WorkerStateData> workerDataList = new List<WorkerStateData>();
        /// <summary>
        ///  倉庫上鎖
        /// </summary>
        public readonly object _lock = new object();

        /// <summary>
        /// 道具狀態
        /// </summary>
        public Dictionary<IngredientKind,StoreCell.StoreCellData> ingredientStateList =new Dictionary<IngredientKind, StoreCell.StoreCellData>();
        /// <summary>
        /// 初始化
        /// </summary>
        public void Init() 
        {
            ingredientStateList=ConvertStoreCellData();
        }
        /// <summary>
        /// 獲得所有的倉庫數據
        /// </summary>
        private void GetIngredientStoreCellDataAtAll()
        {
            //   kind.GetArchitectureProduceList
            ingredientStateList.Clear();


        }
        /// <summary>
        /// 統一設定所有材料儲存在這棟建築物品的bool
        /// </summary>
        /// <param name="_switch"></param>
        public void SetLockIngredientAtAll(bool _switch)
        {
            var ingreds = ingredientStateList.Select(v => v.Key).ToArray();

            for (int i = 0; i < ingredientStateList.Count; i++)
            {
                var kind = ingreds[i];
                var data = ingredientStateList[kind];
                data.isLock = _switch;
                ingredientStateList[kind] = data;
            }
        }

        /// <summary>
        /// 統一設定所有材料是否運輸這棟建築物品的bool
        /// </summary>
        /// <param name="_switch"></param>
        public void SetTransportedIngredientAtAll(bool _switch)
        {
            var ingreds=ingredientStateList.Select(v => v.Key).ToArray();

            for (int i = 0; i < ingredientStateList.Count; i++)
            {
                var kind = ingreds[i];
                var data = ingredientStateList[kind];
                data.canTransport = _switch;
                ingredientStateList[kind] = data;
            }
        }

        /// <summary>
        /// 設置材料狀態(鎖住移出或不鎖住)
        /// </summary>
        public void SetIngredientLockState(IngredientKind kind, bool _switch)
        {
            if (ingredientStateList.ContainsKey(kind))
            {

                var newVal = ingredientStateList[kind];
                newVal.isLock = _switch;
                ingredientStateList[kind] = newVal;
            }
            else
            {
                ingredientStateList.Add(kind,
                    new StoreCell.StoreCellData()
                    {
                        kind = kind,
                        isLock = _switch,
                        canTransport = true
                    });
            }


        }
        /// <summary>
        /// 設置材料狀態(鎖住移出或不鎖住)
        /// </summary>
        public void SetIngredientTransportState(IngredientKind kind, bool _switch)
        {
            //如果index是空的  返回-1
            if (ingredientStateList.ContainsKey(kind))
            {

                var newVal = ingredientStateList[kind];
                newVal.canTransport = _switch;
                ingredientStateList[kind] = newVal;
            }
            else
            {
                ingredientStateList.Add(kind,
                    new StoreCell.StoreCellData()
                {
                    kind = kind,
                    isLock = true,
                    canTransport = _switch
                });
            }
        }

        /// <summary>
        /// 獲得倉庫所有道具顯示狀態
        /// </summary>
        private Dictionary<IngredientKind, StoreCell.StoreCellData> ConvertStoreCellData() 
        {
            Dictionary<IngredientKind, StoreCell.StoreCellData> list =new Dictionary<IngredientKind, StoreCell.StoreCellData>();
            var ingreds = kind.GetInfo().TidyUseIngredientAtAll();
            for (int i = 0; i < ingreds.Count; i++) 
            {
                list.Add(ingreds[i],new StoreCell.StoreCellData() 
                {
                 kind= ingreds[i]
                });
            }
            return list;

        }

        /*  /// <summary>
          /// 生產出成品
          /// </summary>
          public void ProductAndConsume(ProductionAndConsumption pac) 
          {
              CatchIngredient(pac);
              PutIngredientToInventory(pac);
          }

          /// <summary>
          /// 拿出道具
          /// </summary>
          /// <param name="pac"></param>
          public void CatchIngredient(ProductionAndConsumption pac) 
          {
              if (pac.consumeExchange != null)
                  for (int i = 0; i < pac.consumeExchange.Count; i++) 
              {
                  var consumeVac= pac.consumeExchange[i];
                  CatchIngredient(consumeVac);
              }
          }

          /// <summary>
          /// 拿出道具
          /// </summary>
          public void CatchIngredient(VolumeAndCount vac)
          {
              CatchIngredient(vac.kind, vac.count);
          }
          /// <summary>
          /// 拿出道具
          /// </summary>
          public virtual void CatchIngredient(IngredientKind kind, int count) 
          {
              lock (_lock)
              {
                  if (InventoryQuantity.ContainsKey(kind) && InventoryQuantity[kind] >= count)
                  {
                      InventoryQuantity[kind] -= count;
                      if (InventoryQuantity[kind] <= 0) InventoryQuantity.Remove(kind);
                  }
                  else
                  {
                      Debug.LogError("道具" + kind + "不夠=>" + count + "/" + InventoryQuantity[kind]);
                  }
                  OnInventoryUpdate?.Invoke(InventoryQuantity);
              }
          }



          /// <summary>
          /// 放置材料
          /// 材料轉移
          /// </summary>
          /// <param name="vac"></param>
          public void PutIngredientToInventory(ProductionAndConsumption pac)
          {
              for (int i = 0; i < pac.productIngredient.Count; i++)
              {
                  var vac = pac.productIngredient[i];
                  PutIngredientToInventory(vac.kind, vac.count);
              }
          }
          /// <summary>
          /// 放置材料
          /// 材料轉移
          /// </summary>
          /// <param name="vac"></param>
          public void PutIngredientToInventory(VolumeAndCount vac)
          {
              PutIngredientToInventory(vac.kind, vac.count);
          }
          /// <summary>
          /// 被放置道具
          /// </summary>
          /// <param name="kind"></param>
          /// <param name="count"></param>
          public virtual void PutIngredientToInventory(IngredientKind kind ,int count) 
          {
              if(InventoryQuantity.ContainsKey(kind))
                  InventoryQuantity[kind] += count;
              else
                  InventoryQuantity.Add(kind, count);

              OnInventoryUpdate?.Invoke(InventoryQuantity);
          }

          */
        /// <summary>
        /// 判斷是否足夠數量被預約
        /// </summary>
        /// <param name="vac"></param>
        /// <param name="catchCount">獲得數量</param>
        /// <returns></returns>
        public IngredientEnough JudgeIngredientReverseState(IngredientKind kind,int catchCount) 
        {
            var stock = GetRemainInventoryInStock();
            if (stock.ContainsKey(kind))
            {
                var count = stock[kind];
                if (count >= catchCount)
                    return IngredientEnough.Enough;
                else
                    return IngredientEnough.UnEnoughButHaveIngredient;
            }

            return  IngredientEnough.UnEnough;
        }


        /// <summary>
        /// 獲得實際可用庫存
        /// 把被預約的替除掉
        /// </summary>
        /// <returns></returns>
        private Dictionary<IngredientKind, int> GetRemainInventoryInStock()
        {
            Dictionary<IngredientKind, int> remainInventory = new Dictionary<IngredientKind, int>(Inventory.InventoryQuantity);

            var _workerDataList = MainGameManager.workerDataList;

            for (int i = 0; i < _workerDataList.Count; i++)
            {
                var workerData = _workerDataList[i];
                if (workerData.tarLandData==landData)
                {
                    var vac = workerData.curVac;
                    if (remainInventory[vac.kind] >= vac.count)
                        remainInventory[vac.kind]-=vac.count;
                    else
                        Debug.LogWarning
                        (
                        "資料庫與實際數據發生錯誤 " + kind +
                        "剩餘庫存=>" + remainInventory[vac.kind] +
                        "扣除庫存=>" +vac.count
                        );

                }
                else continue;
            }


            return remainInventory;
        }






        /// <summary>
        /// 偵測材料的獲得狀態
        /// </summary>
        public enum IngredientEnough 
        {
            /// <summary>
            /// 足夠
            /// </summary>
             Enough,
             /// <summary>
             /// 不足夠，但有道具
             /// </summary>
             UnEnoughButHaveIngredient,
            /// <summary>
            /// 不足夠
            /// </summary>
            UnEnough,


        }
    }


}//-------namespace 