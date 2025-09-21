using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


namespace PlantPlanet.Game
{

    public class ArchitectureInfoPopup : BasePopup
    {
        /// <summary>
        /// 標題文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI titleText;
        /// <summary>
        /// 等級文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI levelText;
        /// <summary>
        /// 建築名稱
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI archNameText;
        /// <summary>
        /// 縮寫文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI abbreviationText;
        /// <summary>
        /// 縮寫按鈕
        /// </summary>
        [SerializeField]
        private CustomButton abbreviationBtn;
        /// <summary>
        /// 詳細介紹母物件
        /// </summary>
        [SerializeField]
        private Transform introductionParent;
        /// <summary>
        /// 詳細介紹文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI introductionText;

        /// <summary>
        /// 建築資訊母物件
        /// </summary>
        [SerializeField]
        private Transform archInfoContent;
        /// <summary>
        /// 普遍的母物件 銷毀 升級
        /// </summary>
        [Header("BottomGroup")]
        
        [SerializeField]
        private Transform universalParent;

        [SerializeField]
        private CustomButton destoryBtn;

        [SerializeField]
        private CustomButton levelBtn;

        /// <summary>
        /// 加仔母物件 取消建造 調整工人數等
        /// </summary>
        [SerializeField]
        private Transform loadBarParent;

        [SerializeField]
        private Image loadBar;

        /// <summary>
        /// 剩餘可用欄位
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI remainFieldText;

        /// <summary>
        /// 時間顯示文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI timeText;
        /// <summary>
        /// 詳派遣工人數量
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI countText;

        [SerializeField]
        private CustomButton addBtn;
        [SerializeField]
        private CustomButton reduceBtn;


        /// <summary>
        /// 能力介紹cell
        /// </summary>
        [SerializeField]
        private GameObject archInfoCellPrefab;

        private ArchitectureInfoPopupFunc mFunc;

        public async UniTask Init(ArchitectureInfoPopupFunc _func) 
        {
            mFunc = _func;
            await UpdateUI();
        }
        private async UniTask UpdateUI() 
        {
            List<UniTask> list=new List<UniTask>();
            mFunc.calc.OnDisplayProgress += DisplayTime;

            await UniTask.WhenAll(list);
        }

        private void DisplayTime(string time,float percent) 
        {
            timeText.text = time;
            loadBar.fillAmount = percent;
        
        }

        protected override void Dispose()
        {
            mFunc.calc.OnDisplayProgress -= DisplayTime;
        }

        public struct ArchitectureInfoPopupFunc 
        {
            /// <summary>
            /// 點選的土地
            ///  含建築 種類 等級 土地種類  跟土地的判斷等
            /// </summary>
            public PieceLand land;

            /// <summary>
            /// 進度條
            /// </summary>
            public CalculateTime calc;
            /// <summary>
            /// 升級建築
            /// </summary>
            public Action levelUpCb;
            /// <summary>
            /// 銷毀建築
            /// </summary>
            public Action destoryCb;
            /// <summary>
            /// 增加建築工人
            /// </summary>
            public Action addBuildWorkerCb;
            /// <summary>
            /// 減少建築工人
            /// </summary>
            public Action reduceBuildWorkerCb;
            /// <summary>
            /// 確認工人數量的回調
            /// </summary>
            public Func<int> confirmWorkerCountCb;
        }


    }//--------class
}//-----------namespace
