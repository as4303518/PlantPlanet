using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.Common;
using PlantPlanet.User;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PlantPlanet.Game
{
    public class ProductionArch : Architecture<ProductionArch.ProductionArchData, ProductionArch.ProductionArchFunc>
    {
        /// <summary>
        /// 當前存貨數量
        /// (留存的資源，合成用，否則材料成功採集或合成的話，一定得放回倉庫，所有生產，
        /// 除了自己生產自己放以外,都必須放回倉庫)
        /// </summary>
        private List<VolumeAndCount> InventoryQuantity=new List<VolumeAndCount>();

        /// <summary>
        /// 普通生產紀錄哪些人在甚麼崗位 ex: {2 4 4 }兩個人在排序4的崗位
        /// 農莊與農場 紀錄正在生產幾號商品 ex: 田地{2 4 4} 假如一個2是小麥，4是番茄，那就是一個小麥跟兩個番茄
        /// </summary>
        public List<Worker> workerList=new List<Worker>();

        /// <summary>
        /// 儲存材料到本地
        /// </summary>
        public bool saveIngredientBool = false;
        /// <summary>
        /// 撤回物品
        /// 所有設置清理的工作者會撤回這棟建築的物品
        /// 去火箭上做設置
        /// </summary>
        public bool transportedIngredientBool = false;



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
            saveIngredientBool = _switch;
        }

        /// <summary>
        /// 設定是否運輸這棟建築物品的bool
        /// </summary>
        /// <param name="_switch"></param>
        public void SetTransportedIngredient(bool _switch)
        {
            
            transportedIngredientBool = _switch;
        }

        /// <summary>
        /// 刪除建築
        /// </summary>
        public void OnClickDestoryArchitecture()
        {
            Debug.Log("是這個?");
               OnClickDestoryArchitecture
                    (
                    IllustrateTableName.CanYouConfirmDestoryArchitectureBeforeStoredIngredient,
                    ()=>InventoryQuantity != null && InventoryQuantity.Any(v => v.count > 0)
                    );
        }

        protected override void Dispose()
        {
            InventoryQuantity.Clear();

            if(workerList!=null)
                for (int i = 0; i < workerList.Count; i++) 
                    workerList[i].SetIdleToWorker();

            workerList.Clear();
            saveIngredientBool = false;
            transportedIngredientBool= false;
            //workerList. MainGameManager.Instance.workerManager.SetWorkerToIdleState

        }

        /// <summary>
        /// 生產建築數據加載
        /// </summary>
        public struct ProductionArchData :ArchitectureData
        {

            /// <summary>
            /// 個別建築種類
            /// </summary>
            public ArchitectureKind Kind { get { return kind; } set { kind = value; } }
            /// <summary>
            /// 建築的類型
            /// </summary>
            private ArchitectureKind kind;

            /// <summary>
            /// 個別建築種類
            /// </summary>
            public byte Level { get { return level; } set { level = value; } }
            /// <summary>
            /// 等級
            /// </summary>
            private byte level;

            /// <summary>
            /// 當前存貨數量
            /// (留存的資源，合成用，否則材料成功採集或合成的話，一定得放回倉庫，所有生產，
            /// 除了自己生產自己放以外,都必須放回倉庫)
            /// </summary>
            private List<VolumeAndCount> InventoryQuantity;

            /// <summary>
            /// 普通生產紀錄哪些人在甚麼崗位 ex: {2 4 4 }兩個人在排序4的崗位
            /// 農莊與農場 紀錄正在生產幾號商品 ex: 田地{2 4 4} 假如一個2是小麥，4是番茄，那就是一個小麥跟兩個番茄
            /// </summary>
            public List<WorkerStateData> workerDataList;

            /// <summary>
            /// 儲存材料到本地
            /// </summary>
            public bool saveIngredientBool;
            /// <summary>
            /// 撤回物品
            /// 所有設置清理的工作者會撤回這棟建築的物品
            /// 去火箭上做設置
            /// </summary>
            public bool transportedIngredientBool ;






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

           /* /// <summary>
            /// 開啟生產建築彈窗
            /// </summary>
            public Func<ProductionArch,UniTask> OpenArchProductionPopup;*/


            public ProductionArchFunc(PieceLand _land, Action _openArchFunctionBtnList) 
            { 
                pieceLand = _land;
                openArchFunctionBtnList = _openArchFunctionBtnList;
                //OpenArchProductionPopup = _OpenArchProductionPopup;
            }


        }



    }

}
