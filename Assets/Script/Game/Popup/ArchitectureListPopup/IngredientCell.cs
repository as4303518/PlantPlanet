using Cysharp.Threading.Tasks;
using Support.Expansion;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static Test;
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
        private Button introduceInfoBtn = null;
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
            SetUISetting();

        }

        private async UniTask UpdateUI()
        {
            if(mFunc.IngredKind== IngredientKind.None)
            {
                functionIconImg.gameObject.SetActive(false);
                //                                                                                       因為材料是主視覺
                await mFunc.archType.GetFunctionIcon(res => { ingredientImg.sprite = res; },false);
            }
            else
            {
                functionIconImg.gameObject.SetActive(true);
                await mFunc.archType.GetFunctionIcon(res => { functionIconImg.sprite = res; });
                await mFunc.IngredKind.GetIngredientSpr(res => { ingredientImg.sprite = res; });
            }
        }
        private void SetUISetting()
        {
            introduceInfoBtn.onClick.AddListener(OnClickIntroduceBtn);

        }
        private void OnClickIntroduceBtn() 
        {
            ///會跳出材料名稱的提示彈窗
            if (mFunc.introduceInfoCb != null) mFunc.introduceInfoCb(); 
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
            ///介紹材料名稱
            /// </summary>
            public Action introduceInfoCb;

            public IngredientCellFunc(IngredientKind _IngredKind, ArchitectureType _archType, Action _introduceCb)
            {
                IngredKind = _IngredKind;
                archType = _archType;
                introduceInfoCb = _introduceCb;
            }


        }



    }
}
