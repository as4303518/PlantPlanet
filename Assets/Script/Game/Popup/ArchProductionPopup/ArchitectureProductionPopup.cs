using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.Expansion;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static PlantPlanet.Game.ArchitectureProductionPopup;
namespace PlantPlanet.Game
{
    /// <summary>
    /// 普通製造與生產建築
    /// </summary>
    public class ArchitectureProductionPopup : ArchProductionPopup<ArchitectureProductionPopupFunc>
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



        public override async UniTask Init(ArchitectureProductionPopupFunc _func)
        {
            await base.Init(_func);
        }

        protected override void SetButtonSetting()
        {
            ButtonDispose();
            OnCLickReserveProductBtn(mFunc.reserveProductBool);
            reserveProductsBtn.onClick.AddListener(() => OnCLickReserveProductBtn(!mFunc.reserveProductBool));
            closeBtn.onClick.AddListener( OnClickCloseBtn);
            filterBtn.onClick.AddListener( OnClickCloseBtn);
            levelUpBtn.onClick.AddListener( OnClickLevelUpBtn);
            destoryBtn.onClick.AddListener( OnClickDestoryBtn);
        }

        protected override async UniTask UpdateUI()
        {
            List<UniTask> tasks = new List<UniTask>();

            tasks.Add(UICodeName.ArchitectureProductionPopup.eTranslate(str => titleText.text = str));
            tasks.Add(mFunc.kind.ToString().eTranslate(str => archNameText.text = str));
            tasks.Add(UICodeName.ReserveProducts.eTranslate(str => reserveProductsText.text = str));

            tasks.Add(UpdateDispatchPersonnelText());

            tasks.Add(UICodeName.LevelUp.eTranslate(str => levelUpBtn.SetChildBtnText(str)));
            tasks.Add(UICodeName.Destory.eTranslate(str => destoryBtn.SetChildBtnText(str)));
            tasks.Add(UpdateCell());
            levelText.text = "LV: " + mFunc.level;
            //設置中間的cell
            await UniTask.WhenAll(tasks);

        }
        /// <summary>
        /// 更新cell顯示
        /// </summary>
        /// <returns></returns>
        private async UniTask UpdateCell()
        {
            var fixedData = ArchitectureFixedData.GetArchitectureProduceList(mFunc.kind, mFunc.level);
            for (byte i = 0; i < fixedData.Count; i++)
            {
                GameObject sp = null;
                if (workerCellParent.childCount > i)
                    sp = workerCellParent.GetChild(i).gameObject;
                else
                    sp = Instantiate(workerDispatchcellPrefab);
                sp.transform.SetParentAndInit(workerCellParent);
                sp.SetActive(true);

                await sp.GetComponent<ArchProductionCell>().Init(new ArchProductionCell.ArchPorductionCellFunc()
                {
                    curNum = i,
                    taskPosArr = mFunc.workerList,
                    SetWorkerToJobPositions = OnClickCellAddBtn,
                    SetWorkerToIdle = OnClickCellReduceBtn,
                    openInfoPopup = () => OnClickInfoBtn(fixedData[i]),
                    pac = fixedData[i]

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
                    "/" + mFunc.workerList.Count +
                    "(" + MainGameManager.Instance.workerManager.GetWorkerStateCount(Worker.WorkerState.Idle)+ ")");
        }

        /// <summary>
        /// 按下cell的加按鈕
        /// </summary>
        private void OnClickCellAddBtn(ProductionAndConsumption pac)
        {
            //已達到可工作的最大人數或閒置人數少於等於0
            if (WorkerMaxCount() <= mFunc.workerList.Count||
                MainGameManager.Instance.workerManager.GetWorkerStateCount( Worker.WorkerState.Idle)<=0) return;
            mFunc.workerList.Add(mFunc.SetWorkerToJobPositions(pac));
            UpdateDispatchPersonnelText().Forget();
        }
        /// <summary>
        /// 按下cell的減按鈕
        /// </summary>
        private void OnClickCellReduceBtn( ProductionAndConsumption condition)
        {
            if (mFunc.workerList.StatisticsCountToSamePac(condition) <= 0) return;

            var worker = mFunc.workerList.AssignToChara(condition);
            mFunc.SetWorkerToIdle(worker);
            mFunc.workerList.Remove(worker);
            UpdateDispatchPersonnelText().Forget();
        }
        /// <summary>
        /// 按下cell的減按鈕
        /// </summary>
        private void OnClickInfoBtn(ProductionAndConsumption condition)
        {
            mFunc.openInfoPopup(condition).Forget();
        }
        /// <summary>
        /// 點擊保留生產物件的按鈕
        /// </summary>
        private void OnCLickReserveProductBtn(bool reserveBool)
        {
            mFunc.reserveProductBool = reserveBool;
            string reserveBtnPath = mFunc.reserveProductBool ? "OnBtn" : "OffBtn";
            reserveProductsBtn.SetBtnImg(reserveBtnPath);
            mFunc.reserveProductCb(reserveBool);
        }
        /// <summary>
        /// 點擊升級按鈕(開啟升級確認彈窗)
        /// </summary>
        private void OnClickLevelUpBtn()
        {
            mFunc.openLevelUpPopup().Forget();

        }

        /// <summary>
        /// 點擊摧毀按鈕，確認摧毀彈窗
        /// </summary>
        private void OnClickDestoryBtn()
        {
            mFunc.destoryArchitecturePopup();
        }
        /// <summary>
        /// 關閉
        /// </summary>
        protected override void OnClickCloseBtn()
        {
            ButtonDispose();
            workerCellParent.EveryChild(c =>
            {
                c.GetComponent<ArchProductionCell>().CellDispose();
                c.gameObject.SetActive(false);
            });
            mFunc.closeBtnCB();
            gameObject.SetActive(false);
        }

        protected override void ButtonDispose()
        {
            reserveProductsBtn.onClick.RemoveAllListeners();
            closeBtn.onClick.RemoveAllListeners();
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
            return (byte)(1 + Mathf.FloorToInt((mFunc.level - 1) / 3));
        }
        #endregion
        public struct ArchitectureProductionPopupFunc
        {
            /// <summary>
            /// 建築種類
            /// </summary>
            public ArchitectureKind kind;
            /// <summary>
            /// 等級
            /// </summary>
            public byte level;
            /// <summary>
            /// 是否保留產品
            /// </summary>
            public bool reserveProductBool;

            /// <summary>
            /// 普通生產紀錄哪些人在甚麼崗位 ex: {2 4 4 }兩個人在排序4的崗位
            /// </summary>
            public List<Worker> workerList;

            /// <summary>
            /// 回傳工作崗位
            /// 保留產品bool紀錄,第一時間回傳
            /// </summary>
            public Action<bool> reserveProductCb;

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
            /// 設置工作者到對應的工作崗位 
            /// </summary>
            public Func< ProductionAndConsumption,Worker> SetWorkerToJobPositions;

            /// <summary>
            /// 設置工作者休息閒置
            /// </summary>
            public Func<Worker,UniTask> SetWorkerToIdle;

            /// <summary>
            /// 摧毀建築方法
            /// </summary>
            public Action destoryArchitecturePopup;
            /// <summary>
            /// 關閉按鈕
            /// </summary>
            public Action closeBtnCB;
        }

    }


}//------namespace
