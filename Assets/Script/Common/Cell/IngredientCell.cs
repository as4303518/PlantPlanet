using Cysharp.Threading.Tasks;
using System;
using PlantPlanet.Expansion;
using UnityEngine;
using UnityEngine.UI;
using PlantPlanet.Common;
using Common.Support;
using System.IO;


namespace PlantPlanet.Game
{
    public abstract class IngredientCell : PoolObject
    {

        /// <summary>
        /// 材料圖像
        /// </summary>
        [SerializeField]
        protected Image ingredientImg = null;
        /// <summary>
        /// 材料狀態圖像
        /// </summary>
        [SerializeField]
        protected Image functionIconImg = null;
        /// <summary>
        /// 材料按鈕
        /// </summary>
        [SerializeField]
        protected CustomButton introduceInfoBtn = null;

        /// <summary>
        ///  方法與數據
        /// </summary>
        protected IngredientCellFunc mFunc;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="_func"></param>
        public virtual async UniTask Init(IngredientCellFunc _func)
        {
            mFunc = _func;
            await UpdateUI();
            SetButtonSetting();
        }

        protected abstract  UniTask UpdateUI();
        /// <summary>
        /// 設定按鈕
        /// </summary>
        protected void SetButtonSetting()
        {
            introduceInfoBtn.againClickTime = mFunc.againClickTime;
            introduceInfoBtn.onClick.RemoveAllListeners();
            //introduceBtn.againClickTime = mFunc.againClickTime;
            introduceInfoBtn.onClick.AddListener(OnClickIntroduceBtn);
        }

        protected override void Dispose()
        {
            if (introduceInfoBtn != null)
                introduceInfoBtn.onClick.RemoveAllListeners();
        }

        /// <summary>
        /// 點擊素材
        /// </summary>
        protected  void OnClickIntroduceBtn() 
        {
            switch (mFunc.cbKind) 
            {
                case IngredientCellFunc.IngredientCellCbKind.TipPopup:
                    DisplayTipPopup();
                    break;
                case IngredientCellFunc.IngredientCellCbKind.Custom:
                    mFunc.onClickCb?.Invoke();
                    break;
            }

        }

        private void DisplayTipPopup()
        {
            var mDisplayStr = "";

            if (string.IsNullOrEmpty(mFunc.IngredKind))
                mFunc.archType.Translate(str => mDisplayStr = str);
            else
                mFunc.IngredKind.Translate(str => mDisplayStr = str);

            gameObject.CreateTipPopup(new TipText.TipTextFunc()
            {
                displayStr=mDisplayStr,
                tipStyle = TipText.TipStyle.StyleClass
            });

        }


        public struct IngredientCellFunc
        {
            /// <summary>
            /// 物品字串 ID（空字串表示不顯示特定物品）
            /// </summary>
            public string IngredKind;
            /// <summary>
            /// 材料狀態介紹圖像
            /// </summary>
            public ArchitectureType archType;
            /// <summary>
            /// 點擊按鈕後反應的種類
            /// </summary>
            public IngredientCellCbKind cbKind;
            /// <summary>
            /// 道具數量
            /// </summary>
            public int count;
            /// <summary>
            /// 等待回傳時間
            /// </summary>
            public float againClickTime;
            /// <summary>
            /// 指定顯示的圖片
            /// 少數特例會用到
            /// </summary>
            public Sprite specifyDisplayImg;
            /// <summary>
            /// 自訂點擊後的回調
            /// </summary>
            public Action onClickCb;

            public IngredientCellFunc(string _IngredKind, ArchitectureType _archType= ArchitectureType.None,
                int _count=0, IngredientCellCbKind _cbKind= IngredientCellCbKind.None, float _againClickTime=1,
                Sprite _specifyDisplayImg = null,Action _onClickCb=null
                )
            {
                IngredKind = _IngredKind;
                archType = _archType;
                cbKind = _cbKind;
                againClickTime = _againClickTime;
                count = _count;
                specifyDisplayImg = _specifyDisplayImg;
                onClickCb = _onClickCb;
            }
            /// <summary>
            /// 點擊按鈕後反應的種類
            /// </summary>
            public enum IngredientCellCbKind
            {
                None,
                /// <summary>
                /// 開啟提示彈窗
                /// </summary>
                TipPopup,
                /// <summary>
                /// 開啟字典
                /// </summary>
                CallDictionary,
                /// <summary>
                /// 自訂點擊後反應
                /// </summary>
                Custom,
                //顯示數量?
            }

        }



    }
}
