using Common.Support;
using Cysharp.Threading.Tasks;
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
        /// 工人派遣
        /// </summary>
        [SerializeField]
        private GameObject workerDispatchcellPrefab;


        
        public override async UniTask Init(ArchitectureProductionPopupFunc  _func)
        {
            await base.Init(_func);
            await UpdateUI();
            SetButtonSetting();
        }

        protected override void SetButtonSetting()
        {
            ButtonDispose();
            OnCLickReserveProductBtn(mFunc.reserveProductBool);
            reserveProductsBtn.onClick.AddListener(()=>OnCLickReserveProductBtn(!mFunc.reserveProductBool));
            closeBtn.onClick.AddListener(() => OnClickCancel());
            filterBtn.onClick.AddListener(() => OnClickCancel());
            levelUpBtn.onClick.AddListener(() => OnClickLevelUpBtn());
            destoryBtn.onClick.AddListener(() => OnClickDestoryBtn());
        }

        protected override async UniTask UpdateUI()
        {
            List<UniTask> tasks= new List<UniTask>();

            tasks.Add(UICodeName.ArchitectureProductionPopup.eTranslate(str => titleText.text = str));
            tasks.Add(mFunc.kind.ToString().eTranslate(str => archNameText.text = str));
            tasks.Add(UICodeName.ReserveProducts.ToString().eTranslate(str => reserveProductsText.text = str));

            tasks.Add(UpdateDispatchPersonnelText());

            tasks.Add(UICodeName.LevelUp.ToString().eTranslate(str =>levelUpBtn.SetChildBtnText( str)));
            tasks.Add(UICodeName.Destory.ToString().eTranslate(str => destoryBtn.SetChildBtnText(str)));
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
                if (workerCellParent.childCount>i)
                    sp = workerCellParent.GetChild(i).gameObject;
                else
                    sp = Instantiate(workerDispatchcellPrefab);
                sp.SetActive(true);

                await sp.GetComponent<ArchProductionCell>().Init(new ArchProductionCell.ArchPorductionCellFunc()
                {
                    curNum = i,
                    taskPosArr = mFunc.taskPosArr,
                    SetWorkerToJobPositions= OnClickCellAddBtn,
                    SetWorkerToIdle=OnClickCellReduceBtn,
                    openInfoPopup=()=> OnClickInfoBtn(fixedData[i]),
                    condition = fixedData[i]

                });

            }
        }

        private async UniTask UpdateDispatchPersonnelText() 
        {
            await UICodeName.DispatchPersonnel.eTranslate(
                    str => dispatchPersonnelText.text = str + WorkerMaxCount() +
                    "/" + mFunc.taskPosArr.Count +
                    "(" + MainGameManager.Instance.StatePeopleCount() + ")");
        }

        /// <summary>
        /// 按下cell的加按鈕
        /// </summary>
        private void OnClickCellAddBtn(byte order)
        {
            if (WorkerMaxCount() < mFunc.taskPosArr.Count) return;
            mFunc.SetWorkerToJobPositions();
            mFunc.taskPosArr.Add(order);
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
        /// 按下cell的減按鈕
        /// </summary>
        private void OnClickCellReduceBtn(byte order)
        {
            if (mFunc.taskPosArr.Count <= 0 || !mFunc.taskPosArr.Any(v => v == order)) return;
            mFunc.SetWorkerToIdle();
            mFunc.taskPosArr.Remove(order);
            UpdateDispatchPersonnelText().Forget();
        }
        /// <summary>
        /// 點擊保留生產物件的按鈕
        /// </summary>
        private void OnCLickReserveProductBtn(bool reserveBool) 
        {
            mFunc.reserveProductBool = reserveBool;
            string reserveBtnPath = mFunc.reserveProductBool ? "OnBtn" : "OffBtn";
             reserveProductsBtn.SetBtnImg(reserveBtnPath);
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
        private void OnClickCancel()
        {
            ButtonDispose();
            workerCellParent.EveryChild(c => 
            { 
                c.GetComponent<ArchProductionCell>().CellDispose();
                c.gameObject.SetActive(false);
            });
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
            /// 農莊與農場 紀錄正在生產幾號商品 ex: 田地{2 4 4} 假如一個2是小麥，4是番茄，那就是一個小麥跟兩個番茄
            /// </summary>
            public List<byte> taskPosArr;

            /// <summary>
            /// 回傳工作崗位array
            /// 工作崗位紀錄,等級(可能升等了),保留產品bool紀錄
            /// </summary>
            public Action<List<byte>,byte, bool> workerPosCb;

            /// <summary>
            /// 開啟資訊彈窗
            /// </summary>
            public Func<ProductionAndConsumption,UniTask> openInfoPopup;

            /// <summary>
            /// 升級視窗功能方法
            /// 升級要重新載入這個視窗，因為等級，跟顯示欄位都有變化
            /// </summary>
            public Func<UniTask> openLevelUpPopup;

            /// <summary>
            /// 設置工作者到對應的工作崗位 
            /// </summary>
            public Action SetWorkerToJobPositions;

            /// <summary>
            /// 設置工作者休息閒置
            /// </summary>
            public Action SetWorkerToIdle;

            /// <summary>
            /// 摧毀建築方法
            /// </summary>
            public Action destoryArchitecturePopup;

        }



    }



}//------namespace
