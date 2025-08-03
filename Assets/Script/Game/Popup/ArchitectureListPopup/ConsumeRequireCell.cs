using Cysharp.Threading.Tasks;
using Support.Expansion;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


namespace PlantPlanet.Game
{

    public class ConsumeRequireCell : MonoBehaviour
    {
        /// <summary>
        /// 所需素材圖示
        /// </summary>
        [SerializeField]
        private Image ingredientImage;
        /// <summary>
        /// 計算數量文字
        /// </summary>
        [SerializeField]
        private TextMeshProUGUI countCalcText;

        private ConsumeRequireCellFunc mFunc;

        public async UniTask Init(ConsumeRequireCellFunc _func)
        {
            mFunc = _func;
            await UpdateUI();
        }
        private async UniTask UpdateUI()
        {

            await mFunc.kind.GetIngredientSpr(res => { ingredientImage.sprite = res; });
            countCalcText.text = mFunc.countCalc;
            countCalcText.color = mFunc.textColor;
            //字體根據完成數量不同而變色
        }


        public struct ConsumeRequireCellFunc 
        {
            /// <summary>
            /// 素材圖
            /// </summary>
            public IngredientKind kind;
            /// <summary>
            /// 數量文字
            /// </summary>
            public string countCalc;
            /// <summary>
            /// 字體顏色
            /// </summary>
            public Color textColor;
        
        }



    }
}
