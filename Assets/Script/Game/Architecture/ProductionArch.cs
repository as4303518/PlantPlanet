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
        /// 設定是否將製作完成的材料儲存在這棟建築物品的bool
        /// </summary>
        /// <param name="_switch"></param>
        public void SetSaveIngredient(bool _switch) 
        { 
            aData.saveIngredientBool = _switch;
        }

        /// <summary>
        /// 設定是否運輸這棟建築物品的bool
        /// </summary>
        /// <param name="_switch"></param>
        public void SetTransportedIngredient(bool _switch)
        {
            
            aData.transportedIngredientBool = _switch;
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
            aData.InventoryQuantity.Clear();

            if(aData.workerDataList != null)
                for (int i = 0; i < aData.workerDataList.Count; i++)
                    aData.workerDataList[i].SetIdleToWorker();

            aData.workerDataList.Clear();
            aData.saveIngredientBool = false;
            aData.transportedIngredientBool= false;
            //workerList. MainGameManager.Instance.workerManager.SetWorkerToIdleState

        }

        /// <summary>
        /// 生產建築數據加載
        /// </summary>
        public class ProductionArchData : InventoryArchitectureData
        {

            /// <summary>
            /// 儲存材料到本地
            /// </summary>
            public bool saveIngredientBool=false;
            /// <summary>
            /// 撤回物品
            /// 所有設置清理的工作者會撤回這棟建築的物品
            /// 去火箭上做設置
            /// </summary>
            public bool transportedIngredientBool =false;

            /// <summary>
            /// 倉庫系統
            /// </summary>
            private Inventory inventory;
            /// <summary>
            /// 倉庫系統拾取
            /// </summary>
            public override Inventory Inventory { get { return inventory; } }

            /// <summary>
            /// 道具狀態
            /// </summary>
            public List<StoreCell.StoreCellData> ingredientStateList = new List<StoreCell.StoreCellData>();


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
