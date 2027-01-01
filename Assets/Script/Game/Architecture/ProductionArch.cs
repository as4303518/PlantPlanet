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
            archBtn.onClick.RemoveAllListeners();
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
            base.Dispose();
            aData?.Dispose();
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
            /// 處置
            /// </summary>
            public void Dispose() 
            {
                Inventory?.InventoryQuantity?.Clear();

                if (workerDataList != null)
                {
                    for (int i = 0; i < workerDataList.Count; i++)
                        workerDataList[i].SetIdleToWorker();
                    workerDataList.Clear();
                }

                ingredientStateList?.Clear();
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
