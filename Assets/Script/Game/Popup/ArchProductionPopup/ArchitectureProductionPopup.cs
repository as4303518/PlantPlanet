using Common.Support;
using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static PlantPlanet.Game.ArchitectureProductionPopup;
namespace PlantPlanet.Game
{
    /// <summary>
    /// 普通製造與生產建築
    /// </summary>
    public class ArchitectureProductionPopup : ArchProductionPopup<ArchitectureProductionPopupFunc>
    {

        public override async UniTask Init(ArchitectureProductionPopupFunc  _func)
        {
            await base.Init(_func);
            await UpdateUI();
            SetButtonSetting();
        }

        protected override void SetButtonSetting()
        {
            OnCLickReserveProductBtn(mFunc.reserveProductBool);
            reserveProductsBtn.onClick.AddListener(()=>OnCLickReserveProductBtn(!mFunc.reserveProductBool));
            closeBtn.onClick.AddListener(() => OnClickCancel());
            filterBtn.onClick.AddListener(() => OnClickCancel());
            LevelUpBtn.onClick.AddListener(() => OnClickLevelUpBtn());
            DestoryBtn.onClick.AddListener(() => OnClickDestoryBtn());
        }

        protected override async UniTask UpdateUI()
        {
            List<UniTask> tasks= new List<UniTask>();

            tasks.Add(UICodeName.ArchitectureProductionPopup.eTranslate(str => titleText.text = str));
            tasks.Add(mFunc.kind.ToString().eTranslate(str => archNameText.text = str));
            tasks.Add(UICodeName.ReserveProducts.ToString().eTranslate(str => reserveProductsText.text = str));
            tasks.Add(UICodeName.DispatchPersonnel .eTranslate(
                str => dispatchPersonnelText.text  = str + WorkerMaxCount() +
                "/" + mFunc.taskPosArr.Length +
                "(" + MainGameManager.Instance.StatePeopleCount() + ")"));
            tasks.Add(UICodeName.LevelUp.ToString().eTranslate(str =>LevelUpBtn.SetChildBtnText( str)));
            tasks.Add(UICodeName.Destory.ToString().eTranslate(str => DestoryBtn.SetChildBtnText(str)));

            levelText.text = "LV: " + mFunc.level;
            //設置中間的cell
           //  reserveProductsText.text=TranslateOfCsv.LoadAllAssestText;
           await UniTask.WhenAll(tasks);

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
        
        }

        /// <summary>
        /// 點擊摧毀按鈕，確認摧毀彈窗
        /// </summary>
        private void OnClickDestoryBtn()
        {

        }
        /// <summary>
        /// 關閉
        /// </summary>
        private void OnClickCancel()
        {
            ButtonDispose();
            gameObject.SetActive(false);
        }

        /// <summary>
        /// 工作最大人數
        /// </summary>
        /// <returns></returns>
        protected int WorkerMaxCount()
        {
            return 1 +Mathf.FloorToInt((mFunc.level-1) / 3);
        }
        protected override void ClearParent()
        {
        }
        protected override void ButtonDispose()
        { 
        
        
        
        }

        public struct ArchitectureProductionPopupFunc 
        {
            /// <summary>
            /// 建築種類
            /// </summary>
            public ArchitectureKind kind;
            /// <summary>
            /// 等級
            /// </summary>
            public int level;
            /// <summary>
            /// 是否保留產品
            /// </summary>
            public bool reserveProductBool;

            /// <summary>
            /// 普通生產紀錄哪些人在甚麼崗位 ex: {2 4 4 }兩個人在排序4的崗位
            /// 農莊與農場 紀錄正在生產幾號商品 ex: 田地{2 4 4} 假如一個2是小麥，4是番茄，那就是一個小麥跟兩個番茄
            /// </summary>
            public int[] taskPosArr;
            /// <summary>
            /// 回傳工作崗位array
            /// </summary>
            public Action<ArchitectureProductionPopupFunc> workerPosCb;

        }



    }



}//------namespace
