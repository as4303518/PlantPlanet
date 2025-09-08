using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.Game;
using System;
using System.Collections;
using System.Collections.Generic;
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
        /// 控制顯示與否，控制大小
        /// </summary>
        [SerializeField]
        private RectTransform toggleRectBackground;

        /// <summary>
        /// 增加剩餘欄位的按鈕
        /// </summary>
        [SerializeField]
        private CustomButton remainFieldBtn;

        /// <summary>
        /// 顯示還可增加的剩餘欄位
        /// (玩家還能新增多少個生產欄位)
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI remainFieldText;

        [SerializeField]
        private RectTransform farmPorductionCellParent;

        /// <summary>
        /// 重新整理按鈕
        /// 將農場的cell同個生產的排一起
        /// 再來按照有沒有生產副產品去排
        /// </summary>
        [SerializeField]
        private CustomButton RefreshBtn;


        /// <summary>
        /// 生成的cell
        /// </summary>
        [SerializeField]
        private GameObject farmPorductionCellPrefab;



        public override async UniTask Init(FarmProductionPopupFunc _func)
        {
            await base.Init(_func);
            


        }
        protected override void SetButtonSetting()
        {




        }


        protected override async UniTask UpdateUI()
        {
            await UniTask.Yield();
        }

        private async UniTask CreateAllCells() 
        { 
            List<UniTask> list = new List<UniTask>();
            for (int i=0;i<mFunc.aDatas.Count;i++) 
            {
                var data=mFunc.aDatas[i];
                GameObject sp = null;

                if(farmPorductionCellParent.childCount>i)
                 sp= farmPorductionCellParent.GetChild(i).gameObject;
                else
                 sp=Instantiate(farmPorductionCellPrefab);

                sp.SetActive(true);
                sp.transform.SetParentAndInit(farmPorductionCellParent);
                list.Add(CreateCell(data,sp));
            
            
            }
            await UniTask.WhenAll(list);
        
        }

        private async UniTask CreateCell(FarmProductionArchData data, GameObject cell)
        {
           await cell.GetComponent<FarmProductionCell>().Init(
                    new FarmProductionCell.FarmPorductionCellfunc()
                    {
                        data = data,
                        byProductCb = () => { data.IsProductionByProductBool = !data.IsProductionByProductBool; },
                        infoCb = () => mFunc.openInfoPopup(data.pac).Forget(),
                        removeCb = () =>
                        {
                            mFunc.removeFarmDataCb(data);
                            cell.SetActive(false);
                        }
                    });
        }

        private async UniTask AddCell(ProductionAndConsumption _pac) 
        {
            var data = new FarmProductionArchData(_pac);
        
        
        
        }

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
            public List<Worker> workerList;
            /// <summary>
            /// 生產序列數據
            /// </summary>
            public List<FarmProductionArchData> aDatas;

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
            public Action<FarmProductionArchData> removeFarmDataCb;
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
            public Func<ProductionAndConsumption, Worker> SetWorkerToJobPositions;

            /// <summary>
            /// 設置工作者休息閒置
            /// </summary>
            public Func<Worker, UniTask> SetWorkerToIdle;

            /// <summary>
            /// 摧毀建築方法
            /// </summary>
            public Action destoryArchitecturePopup;



        }

    }
}//-----namespace
