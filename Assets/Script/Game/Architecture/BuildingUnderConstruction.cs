using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.Expansion;
using static PlantPlanet.Game.BuildingUnderConstruction;

namespace PlantPlanet.Game
{

    public class BuildingUnderConstruction : Architecture<BuildingUnderConstructionData>
    {
        /// <summary>
        /// 圓形進度bar背景
        /// 建造用
        /// </summary>
        [SerializeField]
        private Image circleLoadingBarBackground;
        /// <summary>
        /// 圓形進度bar
        /// 建造用
        /// </summary>
        [SerializeField]
        private Image circleLoadingBarImg;

        /// <summary>
        /// 橫向進度bar背景
        /// 升級用
        /// </summary>
        [SerializeField]
        private Image horLoadingBarBackground;
        /// <summary>
        /// 橫向進度bar
        /// 升級用
        /// </summary>
        [SerializeField]
        private Image horLoadingBarImg;



        /// <summary>
        /// 顯示時間文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI displayTime;

        /// <summary>
        /// 建造的工人們
        /// </summary>
        public List<WorkerStateData> workerList = new List<WorkerStateData>();


        /// <summary>
        /// 建設人數
        /// </summary>
        private uint buildingPopulate;

        #region prefab data

        /// <summary>
        /// 要求的數量
        /// (先以般材料為主，如果材料缺少，就根據需求量來判定能蓋幾趴)
        /// 會直接從總倉庫拿
        /// </summary>
        public List<VolumeAndCount> RequestIngredient=> mFunc.requestIngredient;

        /// <summary>
        /// 時間計算
        /// </summary>
        public CalculateTime calcTime=>mFunc.calcDateTime;
        /// <summary>
        /// 最大同時建造人口數
        /// </summary>
        public int maxPopulationCount => MainGameManager.Instance.MaxPopulation;

        /// <summary>
        /// 準備要蓋的建築
        /// </summary>
        public ArchitectureKind preKind => mFunc.preBuildArch;

    /*    /// <summary>
        /// 建築類型為無
        /// </summary>
        public override ArchitectureKind Kind => ArchitectureKind.BuildingConstruction;

        public override byte Level => mFunc.level;*/


        /// <summary>
        /// Data
        /// </summary>
        private BuildingUnderConstructionFunc mFunc = new BuildingUnderConstructionFunc();
        #endregion
        /// <summary>
        /// 
        /// </summary>
        /// <param name="_func"></param>
        public async UniTask Init(BuildingUnderConstructionData data,BuildingUnderConstructionFunc _func)
        {
            mFunc = _func;
            aData = data;
            //calcDateTime = mfunc.calcDateTime;
            await UpdateUI();
            SetButtonSetting();
            StartCountDown().Forget();
        }

        

        private async UniTask UpdateUI() 
        {
            if (!mFunc.isLevelUp)
            {
                mainSprRender.gameObject.SetActive(true);
                archBtn.gameObject.SetActive(true);
                await mFunc.preBuildArch.GetArchitectureSpr(spr => 
                {
                    var btnImg = archBtn.GetComponent<Image>();
                    mainSprRender.sprite = spr;
                    btnImg.sprite = spr;
                    if(spr!=null)
                    btnImg.alphaHitTestMinimumThreshold = 0.2f;
                });
                horLoadingBarBackground.gameObject.SetActive(false);
                circleLoadingBarBackground.gameObject.SetActive(true);
            }
            else
            {
                horLoadingBarBackground.gameObject.SetActive(true);
                archBtn.gameObject.SetActive(false);
                circleLoadingBarBackground.gameObject.SetActive(false);
                mainSprRender.gameObject.SetActive(false);
            }
            //此腳本尚未加載mainSpriteRenderer 
        }

        private void SetButtonSetting() 
        {
            ButtonDispose();
            archBtn.onClick.AddListener(OnClickArchitecture);
        }

        public async UniTask StartCountDown()
        {
            // calcDateTime.SetRecudeValue = MainGameManager.Instance.aData.morale;
            await mFunc.calcDateTime.StartCalc((timeStr, bar) =>
            {
                displayTime.text = timeStr;

                if (!mFunc.isLevelUp)
                    circleLoadingBarImg.fillAmount = bar;
                else
                    horLoadingBarImg.fillAmount = bar;

                mFunc.calcDateTime.SetRecudeValue =
                MainGameManager.Instance.aData.morale * Mathf.Clamp(1 + (workerList.Count * 0.25f), 1, maxPopulationCount);
            },
            ()=> {
                mainSprRender.gameObject.SetActive(false);
                DisChargeAllWorker();
                mFunc.buildingComplete(); 
            }
            );
        }
        /// <summary>
        /// 增加建造人數
        /// </summary>
        /// <param name="_land"></param>
        public void AddWorker(PieceLand.PieceLandData _land) 
        {
           var work=MainGameManager.Instance.workerManager.SetWorkerToWork(_land);
            if(work!=null)workerList.Add(work);
        }

        /// <summary>
        /// 減少建造人數
        /// </summary>
        public void DisChargeWorker() 
        {
            if (workerList.Count <= 0) return ;
            var worker = workerList[workerList.Count-1];
            workerList.Remove(worker);
            worker.SetIdleToWorker();
        }
        /// <summary>
        /// 將所有建築工人恢復至閒置狀態
        /// </summary>
        private void DisChargeAllWorker()
        {
            if (workerList.Count <= 0) return;
            for (int i = 0; i < workerList.Count; i++) workerList[i].SetIdleToWorker();
            workerList.Clear();
        }
        public override void OnClickArchitecture()
        {
            mFunc.openPieceLandFunctionBtnPopup?.Invoke();
            //#### to do 開啟建築資訊彈窗
        }

        public override void DestoryArchitecture()
        {
            Dispose();
        }
        protected override void Dispose()
        {
            mFunc.calcDateTime?.StopCalc();
            this.ReturnToPool();
        }
        private void ButtonDispose() 
        {
            archBtn.onClick.RemoveAllListeners();
        }


        public class BuildingUnderConstructionData :IArchitectureData
        {
            /// <summary>
            /// 個別建築種類
            /// </summary>
            public PieceLand.PieceLandData LandData { get { return landData; } set { landData = value; } }
            /// <summary>
            /// 建築的類型
            /// </summary>
            private PieceLand.PieceLandData landData;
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
        }

        public struct BuildingUnderConstructionFunc
        {
            /// <summary>
            /// 是否為升等，或者是創建?
            /// </summary>
            public bool isLevelUp;

            /// <summary>
            /// 要準備蓋的建築
            /// </summary>
            public ArchitectureKind preBuildArch;
            /// <summary>
            /// 提升的等級
            /// </summary>
            public byte level;
            /// <summary>
            /// 建造完成後的回調
            /// </summary>
            public Action buildingComplete;

            /// <summary>
            /// 最大建造時間
            /// </summary>
            public CalculateTime calcDateTime;
            /// <summary>
            /// 開啟土地的多功能UI按鈕
            /// </summary>
            public Action openPieceLandFunctionBtnPopup;
            /// <summary>
            /// 建造的所需材料
            /// </summary>
            public List<VolumeAndCount> requestIngredient;

        }

        public void OnDestroy()
        {
            //建造失敗後的人口與材料返回
            mFunc.calcDateTime?.StopCalc();
        }

    }
}//----------namespace