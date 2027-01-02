using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.Expansion;
using System;
using System.Collections.Generic;
using UnityEngine;
using static PlantPlanet.Game.ArchitectureProductionPopup;
namespace PlantPlanet.Game
{
    /// <summary>
    /// 普通製造與生產建築
    /// </summary>
    public class ArchitectureProductionPopup : ArchProductionPopup<ProductionArchData, ArchitectureProductionPopupFunc>
    {
        /// <summary>
        /// 工人派遣cell 母物件
        /// </summary>
        [SerializeField]
        private Transform workerCellParent;

        /// <summary>
        /// 工人派遣Cell
        /// </summary>
        [SerializeField]
        private GameObject workerDispatchcellPrefab;

        /// <summary>
        /// 倉庫材料按鈕
        /// </summary>
        [SerializeField]
        private CustomButton InventoryWindowBtn;

        /// <summary>
        /// 倉庫材料視窗
        /// </summary>
        [SerializeField]
        private InventoryWindow inventoryWindow;


        /// <summary>
        /// 建築數據
        /// </summary>
        public ProductionArchData archData;

        public override async UniTask Init(ProductionArchData _data,ArchitectureProductionPopupFunc _func)
        {
            await base.Init(_data,_func);
        }

        protected override void SetButtonSetting()
        {
            ButtonDispose();
            //OnCLickReserveProductBtn(mFunc.reserveProductBool);
           // OnCLickTransportedProductBtn(mFunc.transportedProductBool);
            toggleGroupBtn.onClick.AddListener(() => SwitchMenuBtn().Forget());
            toggleGroupFilterBtn.onClick.AddListener(() => SwitchMenuBtn().Forget());
           // reserveProductsBtn.onClick.AddListener(() => OnCLickReserveProductBtn(!mFunc.reserveProductBool));
         //   transportedProductsBtn.onClick.AddListener(() => OnCLickTransportedProductBtn(!mFunc.transportedProductBool));
            filterBtn.onClick.AddListener(() => OnClickCloseBtn().Forget());
            levelUpBtn.onClick.AddListener( OnClickLevelUpBtn);
            destoryBtn.onClick.AddListener( OnClickDestoryBtn);
            InventoryWindowBtn?.onClick.AddListener(OnClickInventoryWindow);
        }

        protected override async UniTask UpdateUI()
        {
            List<UniTask> list = new List<UniTask>();

            list.Add(UICodeName.ArchitectureProductionPopup.eTranslate(str => titleText.text = str));
            list.Add(aData.Kind.eTranslate(str => archNameText.text = str));
            list.Add(UICodeName.ReserveProducts.eTranslate(str => reserveProductsText.text = str));
            list.Add(UICodeName.TransportedProducts.eTranslate(str => transportedProductsText.text = str));
            list.Add(UpdateDispatchPersonnelText());

           // list.Add(UICodeName.LevelUp.eTranslate(str => levelUpBtn.SetChildBtnText(str)));
            list.Add(levelUpBtn.JudgeCondition(new ConditionCustomButton.ConditionCustomButtonFunc
            (
            () => aData.Level < PlantPlanet.StaticData.StaticDataStageQuery.GetMaxLevel(aData.Kind),
            "BlueSquare",
            UICodeName.LevelUp,
            "DarkGarySquare",
             UICodeName.AchieveMaxLevel
            )));
            list.Add(UICodeName.Destory.eTranslate(str => destoryBtn.SetChildBtnText(str)));
            list.Add(UpdateCell());
            levelText.text = "LV: " + aData.Level;
            //設置中間的cell
            await UniTask.WhenAll(list);

        }
        private ComponentPool<ArchProductionCell> workerCellPool;

        private ComponentPool<ArchProductionCell> GetWorkerCellPool()
        {
            if (workerCellPool == null || workerCellPool.IsDisposed)
            {
                workerCellPool = ComponentPool<ArchProductionCell>.CreateLocal(
                    workerDispatchcellPrefab,
                    transform,
                    "ArchProductionCell",
                    defaultCapacity: 4,
                    maxSize: 16,
                    onReturn: cell => cell.CellDispose());
            }
            return workerCellPool;
        }

        /// <summary>
        /// 更新cell顯示
        /// </summary>
        /// <returns></returns>
        private async UniTask UpdateCell()
        {
            var pool = GetWorkerCellPool();
            if (pool == null) return;
            pool.ReturnAllActive();

            var fixedData = PlantPlanet.StaticData.StaticDataStageQuery.GetCumulativeProductionList(aData.Kind, aData.Level);
            for (byte i = 0; i < fixedData.Count; i++)
            {
                var data = fixedData[i];
                var cell = pool.Rent(workerCellParent, active: true, resetLocalTransform: true);
                if (cell == null) continue;

                await cell.Init(new ArchProductionCell.ArchPorductionCellFunc()
                {
                    curNum = i,
                    taskPosArr = aData.workerDataList,
                    SetWorkerToJobPositions = OnClickCellAddBtn,
                    SetWorkerToIdle = OnClickCellReduceBtn,
                    openInfoPopup = () => OnClickInfoBtn(data),
                    pac = data

                });

            }
        }
        /// <summary>
        /// 顯示雇傭狀態
        /// </summary>
        /// <returns></returns>
        private async UniTask UpdateDispatchPersonnelText()
        {
            await UICodeName.DispatchPersonnel.eTranslate(
                    str => dispatchPersonnelText.text = str + WorkerMaxCount() +
                    "/" + aData.workerDataList.Count +
                    "(" + MainGameManager.Instance.workerManager.GetWorkerStateCount(WorkerState.Idle)+ ")");
        }

        /// <summary>
        /// 按下cell的加按鈕
        /// </summary>
        private void OnClickCellAddBtn(ProductionAndConsumption pac)
        {
            //已達到可工作的最大人數或閒置人數少於等於0
            if (WorkerMaxCount() <= aData.workerDataList.Count||
                !MainGameManager.Instance.workerManager.CanDispatchWorker) return;
            aData.workerDataList.Add(mFunc.SetWorkerToJobPositions(pac));
            UpdateDispatchPersonnelText().Forget();
        }
        /// <summary>
        /// 按下cell的減按鈕
        /// </summary>
        private void OnClickCellReduceBtn( ProductionAndConsumption condition)
        {
            if (aData.workerDataList.StatisticsCountToSamePac(condition) <= 0) return;

            var worker = aData.workerDataList.AssignToChara(condition);
            mFunc.SetWorkerToIdle(worker);
            aData.workerDataList.Remove(worker);
            UpdateDispatchPersonnelText().Forget();
        }
        /// <summary>
        /// 按下cell的減按鈕
        /// </summary>
        private void OnClickInfoBtn(ProductionAndConsumption condition)
        {
            mFunc.openInfoPopup(condition).Forget();
        }
     /*   /// <summary>
        /// 點擊保留生產物件的按鈕
        /// </summary>
        private void OnCLickReserveProductBtn(bool reserveBool)
        {
            mFunc.reserveProductBool = reserveBool;
            string reserveBtnPath = mFunc.reserveProductBool ? "OnBtn" : "OffBtn";
            reserveProductsBtn.SetBtnImg(reserveBtnPath).Forget();
            mFunc.reserveProductCb(reserveBool);
        }
        /// <summary>
        /// 點擊保留生產物件的按鈕
        /// </summary>
        private void OnCLickTransportedProductBtn(bool transportedBool)
        {
            mFunc.transportedProductBool = transportedBool;
            string reserveBtnPath = mFunc.transportedProductBool ? "OnBtn" : "OffBtn";
            transportedProductsBtn.SetBtnImg(reserveBtnPath).Forget();
            mFunc.transportedProductCb(transportedBool);
        }*/
        /// <summary>
        /// 開啟倉庫視窗
        /// </summary>
        private void OnClickInventoryWindow() 
        {
            inventoryWindow.Init(aData).Forget();
            inventoryWindow.gameObject.SetActive(true);
        }


        /// <summary>
        /// 點擊升級按鈕(開啟升級確認彈窗)
        /// </summary>
        private void OnClickLevelUpBtn()
        {
            mFunc.openLevelUpPopup().Forget();

        }

        /// <summary>
        /// 點擊摧毀按鈕，彈出確認摧毀建築的彈窗
        /// </summary>
        private void OnClickDestoryBtn()
        {
            mFunc.destoryArchitecturePopup();
        }


        protected override void Dispose()
        {
            workerCellPool?.ReturnAllActive();
        }

        private void OnDestroy()
        {
            workerCellPool?.Dispose();
            workerCellPool = null;
        }

        protected override void ButtonDispose()
        {
            toggleGroupFilterBtn.onClick.RemoveAllListeners();
            toggleGroupBtn.onClick.RemoveAllListeners();
            reserveProductsBtn.onClick.RemoveAllListeners();
            transportedProductsBtn.onClick.RemoveAllListeners();
            filterBtn.onClick.RemoveAllListeners();
            levelUpBtn.onClick.RemoveAllListeners();
            destoryBtn.onClick.RemoveAllListeners();

        }
        #region Mathf
        /// <summary>
        /// 工作最大人數
        /// </summary>
        /// <returns></returns>
        protected byte WorkerMaxCount()
        {
            return PlantPlanet.StaticData.StaticDataStageQuery.GetMaxWorkers(aData.Kind, aData.Level);
        }




        #endregion
        public struct ArchitectureProductionPopupFunc
        {


            /// <summary>
            /// 開啟資訊彈窗
            /// </summary>
            public Func<ProductionAndConsumption, UniTask> openInfoPopup;

            /// <summary>
            /// 升級視窗功能方法
            /// 升級要重新載入這個視窗，因為等級，跟顯示欄位都有變化
            /// </summary>
            public Func<UniTask> openLevelUpPopup;
            /// <summary>
            /// 設定工作
            /// </summary>
            public Func<ProductionAndConsumption, WorkerStateData> SetWorkerToJobPositions;

            /// <summary>
            /// 設置工作者休息閒置
            /// </summary>
            public Action<WorkerStateData> SetWorkerToIdle;

            /// <summary>
            /// 摧毀建築方法
            /// </summary>
            public Action destoryArchitecturePopup;
        }

    }


}//------namespace
