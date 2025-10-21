using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.Common;
using PlantPlanet.Expansion;
using PlantPlanet.User;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace PlantPlanet.Game
{
    public class ProductionArch : Architecture<ProductionArch.ProductionArchData, ProductionArch.ProductionArchFunc>
    {
        /// <summary>
        /// 設定是否將製作完成的材料儲存在這棟建築物品的bool
        /// </summary>
        /// <param name="_switch"></param>
        public Action<bool> SetSaveIngredient=> aData.SetSaveIngredientAtAll;

        /// <summary>
        /// 設定是否將製作完成的材料儲存在這棟建築物品的bool
        /// </summary>
        /// <param name="_switch"></param>
        public Action<bool> SetTransportedIngredient => aData.SetTransportedIngredientAtAll;

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="_func"></param>
        /// <returns></returns>
        public override async UniTask Init(ProductionArchData data,ProductionArchFunc _func)
        {
            await base.Init(data,_func);
            SetButtonSetting();
        }
        /// <summary>
        /// 設定按鈕
        /// </summary>
        private void SetButtonSetting() 
        {
            archBtn.onClick.AddListener(()=>mFunc.openArchFunctionBtnList());
        }

        /// <summary>
        /// 刪除建築
        /// </summary>
        public void OnClickDestoryArchitecture()
        {
            //刪除前，會確認是否還有庫存
               OnClickDestoryArchitecture
                    (
                    IllustrateTableName.CanYouConfirmDestoryArchitectureBeforeStoredIngredient,
                    ()=>aData.InventoryQuantity != null && aData.InventoryQuantity.Any(v => v.Value> 0)
                    );
        }

        protected override void Dispose()
        {
            //workerList. MainGameManager.Instance.workerManager.SetWorkerToIdleState
            aData.Dispose();
        }

        /// <summary>
        /// 生產建築數據加載
        /// </summary>
        public class ProductionArchData : InventoryArchitectureData
        {

            /// <summary>
            /// 倉庫系統
            /// </summary>
            private Inventory inventory;
            /// <summary>
            /// 倉庫系統拾取
            /// </summary>
            public override Inventory Inventory { get { return inventory; } }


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
            public void SetSaveIngredientAtAll(bool _switch)
            {
                for (int i = 0; i < ingredientStateList.Count; i++)
                {
                    var data= ingredientStateList[i];
                    data.isLock = _switch;
                    ingredientStateList[i] = data;
                }
            }

            /// <summary>
            /// 統一設定所有材料是否運輸這棟建築物品的bool
            /// </summary>
            /// <param name="_switch"></param>
            public void SetTransportedIngredientAtAll(bool _switch)
            {
                for (int i = 0; i < ingredientStateList.Count; i++)
                {
                    var data = ingredientStateList[i];
                    data.canTransport= _switch;
                    ingredientStateList[i] = data;
                }
            }

            /// <summary>
            /// 設置材料狀態(鎖住移出或不鎖住)
            /// </summary>
            private void SetIngredientLockState(IngredientKind kind, bool _switch)
            {
                var index = ingredientStateList.FindIndex(v => v.kind == kind);
                //如果index是空的  返回-1
                if (index >= 0)
                {
                    var newVal = ingredientStateList[index];
                    newVal.isLock = _switch;
                    ingredientStateList[index] = newVal;
                }
                else
                {
                    ingredientStateList.Add(new StoreCell.StoreCellData()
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
            private void SetIngredientTransportState(IngredientKind kind, bool _switch)
            {
                var index = ingredientStateList.FindIndex(v => v.kind == kind);
                //如果index是空的  返回-1
                if (index >= 0)
                {
                    var newVal = ingredientStateList[index];
                    newVal.canTransport = _switch;
                    ingredientStateList[index] = newVal;
                }
                else
                {
                    ingredientStateList.Add(new StoreCell.StoreCellData()
                    {
                        kind = kind,
                        isLock = true,
                        canTransport = _switch
                    });
                }
            }
            /// <summary>
            /// 處置
            /// </summary>
            public void Dispose() 
            {

                InventoryQuantity.Clear();

                if (workerDataList != null)
                    for (int i = 0; i < workerDataList.Count; i++)
                        workerDataList[i].SetIdleToWorker();

                workerDataList.Clear();
                ingredientStateList.Clear();
            }

        }

        public struct ProductionArchFunc:IArchitectureFunc
        {


            /// <summary>
            /// 對應的土地
            /// </summary>
            private PieceLand pieceLand;
            /// <summary>
            /// 顯示土地
            /// </summary>
            public PieceLand Land{ get { return pieceLand; } }
            /// <summary>
            /// 開啟建築的方法陣列
            /// </summary>
            public Action openArchFunctionBtnList;

            /// <summary>
            /// 對應的土地
            /// </summary>
            private bool tweenIn;
            /// <summary>
            /// 顯示土地
            /// </summary>
            public bool TweenIn { get { return tweenIn; } }

            /* /// <summary>
             /// 開啟生產建築彈窗
             /// </summary>
             public Func<ProductionArch,UniTask> OpenArchProductionPopup;*/


            public ProductionArchFunc(PieceLand _land, Action _openArchFunctionBtnList,bool _tweenIn=true) 
            { 
                pieceLand = _land;
                openArchFunctionBtnList = _openArchFunctionBtnList;
                tweenIn = _tweenIn;
                //OpenArchProductionPopup = _OpenArchProductionPopup;
            }


        }



    }

}
