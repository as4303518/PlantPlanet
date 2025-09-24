using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.Expansion;

namespace PlantPlanet.Game
{

    public class BuildingUnderConstruction : Architecture
    {

        /// <summary>
        /// 進度bar
        /// </summary>
        [SerializeField]
        private Image loadingBarImg;
        /// <summary>
        /// 顯示時間文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI displayTime;

        /// <summary>
        /// 取消建造
        /// </summary>
        [SerializeField]
        private CustomButton cancelBuildBtn;

        /// <summary>
        /// 建造的工人們
        /// </summary>
        public List<Worker> workerList = new List<Worker>();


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
        public List<VolumeAndCount> RequestIngredient=> mfunc.requestIngredient;

        /// <summary>
        /// 時間計算
        /// </summary>
        public CalculateTime calcTime=>mfunc.calcDateTime;
        /// <summary>
        /// 最大同時建造人口數
        /// </summary>
        public int maxPopulationCount = 32;


        public override ArchitectureKind Kind => ArchitectureKind.None;

        public override byte Level => mfunc.level;

        /// <summary>
        /// Data
        /// </summary>
        private BuildingUnderConstructionFunc mfunc = new BuildingUnderConstructionFunc();
        #endregion
        /// <summary>
        /// 
        /// </summary>
        /// <param name="_func"></param>
        public async UniTask Init(BuildingUnderConstructionFunc _func)
        {
            mfunc = _func;
            //calcDateTime = mfunc.calcDateTime;
            await UpdateUI();
            SetButtonSetting();
            StartCountDown().Forget();
        }

        private async UniTask UpdateUI() 
        {
            await mfunc.preBuildArch.GetArchitectureSpr(spr => mainSprRender.sprite = spr);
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
            await mfunc.calcDateTime.StartCalc((timeStr, bar) =>
            {
                displayTime.text = timeStr;
                loadingBarImg.fillAmount = bar;
                mfunc.calcDateTime.SetRecudeValue =
                MainGameManager.Instance.aData.morale * Mathf.Clamp(1 + (workerList.Count * 0.25f), 1, maxPopulationCount);
            },
            ()=> {
                DisChargeAllWorker();
                mfunc.buildingComplete(); 
            }
            );
        }


        /// <summary>
        /// 減少建造人數
        /// </summary>
        public void DisChargeWorker() 
        {
            if (workerList.Count <= 0) return ;
            var worker = workerList[workerList.Count];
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
            mfunc.openPieceLandFunctionBtnPopup?.Invoke();
            //#### to do 開啟建築資訊彈窗
        }

        public override void OnClickDestoryArchitecture()
        {
            Dispose();
        }

        private void ButtonDispose() 
        {
            archBtn.onClick.RemoveAllListeners();
        }

        protected override void Dispose()
        {
            mfunc.calcDateTime?.StopCalc();
            this.ReturnToPool();
        }



        public struct BuildingUnderConstructionFunc
        {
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
            mfunc.calcDateTime?.StopCalc();
        }

    }
}//----------namespace