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
    public class IngredientCell : MonoBehaviour
    {
        /// <summary>
        /// 材料圖像
        /// </summary>
        [SerializeField]
        private Image ingredientImg = null;
        /// <summary>
        /// 材料狀態圖像
        /// </summary>
        [SerializeField]
        private Image functionIconImg = null;
        /// <summary>
        /// 材料按鈕
        /// </summary>
        [SerializeField]
        private CustomButton introduceInfoBtn = null;
        /// <summary>
        /// 
        /// </summary>
        private IngredientCellFunc mFunc;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="_func"></param>
        public async UniTask Init(IngredientCellFunc _func)
        {
            mFunc = _func;
            await UpdateUI();
            SetButtonSetting();

        }

        private async UniTask UpdateUI()
        {
            if(mFunc.IngredKind== IngredientKind.None)
            {
                functionIconImg.gameObject.SetActive(false);
                //                                                                                       因為材料是主視覺
                await mFunc.archType.GetArchTypeSpr(res => { ingredientImg.sprite = res; },false);
            }
            else
            {
                functionIconImg.gameObject.SetActive(true);
                await mFunc.archType.GetArchTypeSpr(res => { functionIconImg.sprite = res; });
                await mFunc.IngredKind.GetIngredientSpr(res => { ingredientImg.sprite = res; });
            }
        }
        /// <summary>
        /// 設定按鈕
        /// </summary>
        private void SetButtonSetting()
        {
            introduceInfoBtn.againClickTime = mFunc.againClickTime;
            introduceInfoBtn.onClick.AddListener(OnClickIntroduceBtn);
        }
        /// <summary>
        /// 點擊素材
        /// </summary>
        private void OnClickIntroduceBtn() 
        {
            /* if (mFunc.introduceInfoCb!=null) 
             {
                 mFunc.introduceInfoCb();
             }*/
            switch (mFunc.cbKind) 
            {
                case IngredientCellFunc.IngredientCellCbKind.TipPopup:
                    DisplayTipPopup();
                    break;
            }

        }

        private void DisplayTipPopup()
        {
            var mDisplayStr = "";

            if(mFunc.IngredKind== IngredientKind.None)
                mFunc.archType.ToString().Translate(str => mDisplayStr = str);
            else
                mFunc.IngredKind.ToString().Translate(str => mDisplayStr = str);

            gameObject.CreateTipPopup(new TipPopup.TipPopupFunc()
            {
                displayStr=mDisplayStr,
                tipStyle = TipPopup.TipStyle.StyleClass
            });

        }


        public struct IngredientCellFunc
        {
            /// <summary>
            /// 材料圖像
            /// </summary>
            public IngredientKind IngredKind;
            /// <summary>
            /// 材料狀態介紹圖像
            /// </summary>
            public ArchitectureType archType;
            /// <summary>
            /// 點擊按鈕後反應的種類
            /// </summary>
            public IngredientCellCbKind cbKind;
            /// <summary>
            /// 等待回傳時間
            /// </summary>
            public float againClickTime;

            public IngredientCellFunc(IngredientKind _IngredKind, ArchitectureType _archType, IngredientCellCbKind _cbKind= IngredientCellCbKind.None, float _againClickTime=1)
            {
                IngredKind = _IngredKind;
                archType = _archType;
                cbKind = _cbKind;
                againClickTime = _againClickTime;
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
                //顯示數量?


            }

        }



    }
}
