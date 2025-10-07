using Common.StaticExpansion;
using Common.Support;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using TMPro;
using UnityEngine;
using static PlantPlanet.Game.FarmProductionArch;
using static PlantPlanet.Game.FarmProductionPopup;

namespace PlantPlanet.Game
{

    /// <summary>
    /// 農場建築
    /// (偏生產特殊)
    /// </summary>
    public class FarmProductionPopup : ArchProductionPopup<FarmProductionPopupFunc>
    {

        [Header("ToggleGroup")]
        /// <summary>
        /// 開關選擇群組
        /// (是否儲存在本地，材料運回倉庫
        /// </summary>
        [SerializeField]
        private CustomButton toggleGroupBtn;
        /// <summary>
        /// 選擇群組  (背景關閉)
        /// </summary>
        [SerializeField]
        private CustomButton toggleGroupFilterBtn;
        /// <summary>
        /// 切換建築狀態的群組 控制 active
        /// </summary>
        [SerializeField]
        private RectTransform toggleRectGroup;

        /// <summary>
        /// 切換建築狀態的背景圖
        /// </summary>
        [SerializeField]
        private RectTransform toggleRectBackground;


        [Header("Field Change")]
        /// <summary>
        /// 增加剩餘欄位的按鈕
        /// </summary>
        [SerializeField]
        private CustomButton addFieldBtn;

        /// <summary>
        /// 顯示還可增加的剩餘欄位
        /// (玩家還能新增多少個生產欄位)
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI remainFieldText;

        /// <summary>
        /// cell母物件
        /// </summary>
        [SerializeField]
        private RectTransform farmProductionCellParent;

        /// <summary>
        /// 選擇生產的材料類型視窗
        /// </summary>
        [SerializeField]
        private GameObject chooseProductKindWindow;
        [Header("CountGroup")]
        /// <summary>
        /// 加人數按鈕
        /// </summary>
        [SerializeField]
        private CustomButton addBtn;
        /// <summary>
        /// 減人數按鈕
        /// </summary>
        [SerializeField]
        private CustomButton reduceBtn;
        /// <summary>
        /// 顯示工作人數按鈕
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI displayPopulationText;
        [Header("Common")]
        /// <summary>
        /// 重新整理按鈕
        /// </summary>
        [SerializeField]
        private CustomButton RefreshBtn;

        #region prefab and data
        /// <summary>
        /// 生成的cell
        /// </summary>
        [SerializeField]
        private GameObject farmPorductionCellPrefab;

        /// <summary>
        /// 剩餘欄位字體波浪動畫 token
        /// </summary>
        private CancellationTokenSource remainFieldWaveTextToken;



        #endregion

        public override async UniTask Init(FarmProductionPopupFunc _func)
        {
            await base.Init(_func);



        }
        protected override void SetButtonSetting()
        {

            ButtonDispose();
            OnCLickReserveProductBtn(mFunc.reserveProductBool);
            OnCLickTransportedProductBtn(mFunc.transportedProductBool);
            toggleGroupBtn.onClick.AddListener(() => SwitchMenuBtn().Forget());
            toggleGroupFilterBtn.onClick.AddListener(() => SwitchMenuBtn().Forget());
            reserveProductsBtn.onClick.AddListener(() => OnCLickReserveProductBtn(!mFunc.reserveProductBool));
            transportedProductsBtn.onClick.AddListener(() => OnCLickTransportedProductBtn(!mFunc.transportedProductBool));
            filterBtn.onClick.AddListener(() => OnClickCloseBtn().Forget());
            levelUpBtn.onClick.AddListener(OnClickLevelUpBtn);
            destoryBtn.onClick.AddListener(OnClickDestoryBtn);
            addFieldBtn.onClick.AddListener(() => OnClickChooseProductWindow().Forget());
            addBtn.onClick.AddListener(OnClickAddBtn);
            reduceBtn.onClick.AddListener(OnClickReduceBtn);
            RefreshBtn.onClick.AddListener(OnClickRefresh);
            

        }


        protected override async UniTask UpdateUI()
        {
            List<UniTask> list = new List<UniTask>();
            chooseProductKindWindow.SetActive(false);
            list.Add(UICodeName.ArchitectureProductionPopup.eTranslate(str => titleText.text = str));
            list.Add(mFunc.kind.eTranslate(str => archNameText.text = str));
            list.Add(UICodeName.ReserveProducts.eTranslate(str => reserveProductsText.text = str));
            list.Add(UICodeName.TransportedProducts.eTranslate(str => transportedProductsText.text = str));
            list.Add(levelUpBtn.JudgeCondition(new ConditionCustomButton.ConditionCustomButtonFunc
            (
            () => mFunc.level < mFunc.kind.MaxLevel(),
            "BlueSquare",
            UICodeName.LevelUp,
            "DarkGarySquare",
             UICodeName.AchieveMaxLevel
            )));
            list.Add(UICodeName.Destory.eTranslate(str => destoryBtn.SetChildBtnText(str)));
            list.Add(UpdateCell());
            levelText.text = "LV: " + mFunc.level;
            list.Add(UpdateDispatchPersonnelText());
            list.Add(UpdateRemainFieldText());
            //設置中間的cell
            await UniTask.WhenAll(list);
        }

        /// <summary>
        /// 顯示雇傭狀態
        /// </summary>
        /// <returns></returns>
        private async UniTask UpdateDispatchPersonnelText()
        {
            displayPopulationText.text = mFunc.workerList.Count+"";
            await UICodeName.DispatchPersonnel.eTranslate(
                    str => dispatchPersonnelText.text = str + WorkerMaxCount() +
                    "/" + mFunc.workerList.Count +
                    "(" + MainGameManager.Instance.workerManager.GetWorkerStateCount( WorkerState.Idle) + ")");
        }
        /// <summary>
        /// 更新剩餘欄位數量
        /// </summary>
        /// <returns></returns>
        private async UniTask UpdateRemainFieldText()
        {
            //剩餘欄位
            var diffValue = FieldMaxCount() - mFunc.dataList.Count;

            //已達滿員
            if (diffValue<=0)
            {
               // remainFieldText.text = "";
             //   await UniTask.WaitForSeconds(0.1f);
                await UICodeName.RemainingFieldFull.eTranslate(
                     str =>
                     {
                         remainFieldText.text = str.SetColorGradientLabel(ColorGradient.LToDGreenVer);
                         remainFieldWaveTextToken?.Cancel();
                         remainFieldWaveTextToken = new CancellationTokenSource();
                       //  remainFieldText.TextWaveCountEffect(1, 25, 10, remainFieldWaveTextToken).Forget();
                         //需要跳一次波浪就好
                     });
            }
            else
            {
                
                remainFieldWaveTextToken?.Cancel();
                await UICodeName.RemainingAvailableField.eTranslate(
                str =>
              {
                  remainFieldText.text = str+ diffValue;
                  //需要跳一次波浪就好
              });

            }


            SetAddFieldBtnState();
        }


        /// <summary>
        /// 生成現有的cell
        /// </summary>
        /// <returns></returns>
        private async UniTask UpdateCell()
        {
            List<UniTask> list = new List<UniTask>();
            var childs = farmProductionCellParent.GetComponentsInChildren<FarmProductionCell>(true);
            for (int i = 0; i < mFunc.dataList.Count; i++)
            {
                var data = mFunc.dataList[i];
                
                GameObject sp = null;

                if (childs.Length > i)
                    sp = childs[i].gameObject;
                else
                    sp = Instantiate(farmPorductionCellPrefab);

                list.Add(CreateCell(data, sp));


            }
            await UniTask.WhenAll(list);

        }

        /// <summary>
        /// 新增farmCell 的數據
        /// </summary>
        /// <param name="_pac"></param>
        /// <returns></returns>
        private async UniTask AddCell(ProductionAndConsumption _pac)
        {
            var data = new FarmProductionArchCellData(_pac);
            GameObject sp = null;
            mFunc.dataList.Add(data);
            sp = farmProductionCellParent.GetComponentsInChildren<FarmProductionCell>(true)?.FirstOrDefault(v=>!v.gameObject.activeInHierarchy)?.gameObject??null;
            
            sp = sp != null ? sp : Instantiate(farmPorductionCellPrefab);
            sp.name = "FarmProductionCell";
            await CreateCell(data, sp);
            UpdateRemainFieldText().Forget() ;
        }
        /// <summary>
        /// 生成cell
        /// </summary>
        /// <param name="data"></param>
        /// <param name="cell"></param>
        /// <returns></returns>
        private async UniTask CreateCell(FarmProductionArchCellData data, GameObject cell)
        {
            cell.SetActive(true);
            cell.transform.SetParentAndInit(farmProductionCellParent);
            cell.transform.SetAsLastSibling();
            await cell.GetComponent<FarmProductionCell>().Init(
                     new FarmProductionCell.FarmPorductionCellfunc()
                     {
                         data = data,
                         byProductCb = _bool =>
                         {
                             data.IsProductionByProductBool = _bool; 
                         },
                         infoCb = () => mFunc.openInfoPopup(data.pac).Forget(),
                         removeCb = () =>
                         {
                             mFunc.removeFarmDataCb(data);
                             UpdateRemainFieldText().Forget();
                         }
                     });
        }
        /// <summary>
        /// 設置新增欄位按鈕的狀態
        /// </summary>
        private void SetAddFieldBtnState()
        {
            addFieldBtn.transform.SetAsLastSibling();
            if (mFunc.workerList.Count * 2 <= mFunc.dataList.Count)
                addFieldBtn.gameObject.SetActive(false);
            else
                addFieldBtn.gameObject.SetActive(true);
        }

        /// <summary>
        /// 開啟建築設定菜單按鈕
        /// </summary>
        /// <returns></returns>
        private async UniTask SwitchMenuBtn()
        {
            if (toggleRectGroup.gameObject.activeSelf)
            {
               // toggleGroupFilterBtn.gameObject.SetActive(false);
                toggleRectGroup.gameObject.SetActive(false);
            }
            else
            {
                toggleRectGroup.gameObject.SetActive(true);
                await ToggleGroupTweenIn();
            }

        }
        /// <summary>
        /// 按下加按鈕
        /// </summary>
        private void OnClickAddBtn() 
        {
            if (WorkerMaxCount() <= mFunc.workerList.Count ||
             !MainGameManager.Instance.workerManager.CanDispatchWorker) return;

            mFunc.workerList.Add( mFunc.SetWorkerToJobPositions(WorkerState.GoToDestination));
            UpdateDispatchPersonnelText().Forget();
            UpdateRemainFieldText().Forget();
        }
        /// <summary>
        /// 按下減按鈕
        /// </summary>
        private void OnClickReduceBtn()
        {
            if (mFunc.workerList.Count <= 0) 
            {
                Debug.Log("並無人員在該建築崗位上工作");
                return;
            }
            if (mFunc.dataList.Count>=mFunc.workerList.Count*2-1)
            {
                Debug.Log("需要先將工作項目消除到想對應工作人員的數量");
                return;
            }

            var worker = mFunc.workerList[0];
            mFunc.SetWorkerToIdle(worker);
            mFunc.workerList.Remove(worker);
            UpdateDispatchPersonnelText().Forget();
            UpdateRemainFieldText().Forget();
        }


        /// <summary>
        /// 選擇生產產品視窗
        /// 選擇要生哪一種材料
        /// </summary>
        /// <returns></returns>
        private async UniTask OnClickChooseProductWindow()
        {
            var pacList = mFunc.kind.GetArchitectureProduceList(mFunc.level);
            chooseProductKindWindow.SetActive(true);
            await chooseProductKindWindow.GetComponent<ChooseProductKindWindow>().Init(
                new ChooseProductKindWindow.ChooseProductKindWindowFunc()
                {
                    pacList = pacList,
                    onClickCell = AddCell
                });
        }

        /// <summary>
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
        /// <summary>
        /// 按下重新整理按鈕
        /// </summary>
        private void OnClickRefresh() 
        {
            /// 將農場的cell同個生產的排一起
            /// 再來按照有沒有生產副產品去排
            var cellArr=farmProductionCellParent.GetComponentsInChildren<FarmProductionCell>();
            cellArr = cellArr.OrderBy(v => !v.GetData.IsProductionByProductBool).OrderBy(v => v.GetData.pac).ToArray();
            //mFunc.dataList=mFunc.dataList.OrderBy(v => v.pac).ToList();
            mFunc.dataList.Clear();
            for (int i=0;i<cellArr.Length;i++)
            {
                var cell=cellArr[i];
                mFunc.dataList.Add(cell.GetData);
                cell.transform.SetSiblingIndex(i);
            }

          //  mFunc.dataList
            Debug.Log("重新整理");
        }

        #region Mathf
        /// <summary>
        /// 工作最大人數
        /// </summary>
        /// <returns></returns>
        protected byte WorkerMaxCount()
        {
            return (byte)(1 + Mathf.FloorToInt((mFunc.level - 1) / 2));
        }

        /// <summary>
        /// 欄位最大人數
        /// </summary>
        /// <returns></returns>
        protected byte FieldMaxCount()
        {
            return (byte)(mFunc.workerList.Count * 2);
        }
        #endregion

        #region

        protected override void ButtonDispose()
        {
            toggleGroupFilterBtn.onClick.RemoveAllListeners();
            toggleGroupBtn.onClick.RemoveAllListeners();
            reserveProductsBtn.onClick.RemoveAllListeners();
            transportedProductsBtn.onClick.RemoveAllListeners();
            filterBtn.onClick.RemoveAllListeners();
            levelUpBtn.onClick.RemoveAllListeners();
            destoryBtn.onClick.RemoveAllListeners();
            addBtn.onClick.RemoveAllListeners();
            reduceBtn.onClick.RemoveAllListeners();
            addFieldBtn.onClick.RemoveAllListeners();
        }

        protected override void Dispose()
        {
            farmProductionCellParent.EveryChild<FarmProductionCell>(c =>c.Dispose());
        }

        private async UniTask ToggleGroupTweenIn()
        {
            toggleRectBackground.localScale = new Vector3(0.7f, 0.7f, 0.7f);
            await toggleRectBackground.DOScale(1, 0.3f);
            //toggleGroupFilterBtn.gameObject.SetActive(true);
        }


        #endregion


        /// <summary>
        /// data
        /// </summary>
        public struct FarmProductionPopupFunc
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
            /// 產品運回倉庫
            /// </summary>
            public bool transportedProductBool;

            /// <summary>
            /// 普通生產紀錄哪些人在甚麼崗位 
            /// </summary>
            public List<WorkerStateData> workerList;
            /// <summary>
            /// 生產序列數據
            /// </summary>
            public List<FarmProductionArchCellData> dataList;

            /// <summary>
            /// 回傳工作崗位
            /// 保留產品bool紀錄,第一時間回傳
            /// </summary>
            public Action<bool> reserveProductCb;

            /// <summary>
            /// 產品運回倉庫 回調
            /// </summary>
            public Action<bool> transportedProductCb;
            /// <summary>
            /// 產品運回倉庫 回調
            /// </summary>
            public Action<FarmProductionArchCellData> removeFarmDataCb;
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
            public Func<WorkerState, WorkerStateData> SetWorkerToJobPositions;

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
}//-----namespace
